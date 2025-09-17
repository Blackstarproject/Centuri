// Centuri: (Voice Synthesizer)
// Copyright © 2025 Justin Linwood Ross. All rights reserved.
using NAudio.Dsp;
using NAudio.Wave;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Windows.Forms;

namespace Centuri
{
    public partial class Form1 : Form
    {
        #region Fields and Properties

        // NAudio Core Audio Objects
        internal IWaveIn waveIn;
        internal WaveFileWriter writer;
        internal WaveOutEvent waveOut;
        internal AudioFileReader audioFileReader;

        // File Path for Recording
        private readonly string outputFilePath;

        // Visualization variables
        internal Bitmap visualizerBitmap;
        internal Graphics visualizerGraphics;
        private const int fftLength = 1024;
        private readonly Complex[] fftBuffer = new Complex[fftLength];
        private float[] lastMagnitudes;

        // Track recording state
        private bool hasValidRecording = false;

        // For custom borderless form dragging
        private Point mouseLocation;

        #endregion

        #region Constructor and Form Events

        public Form1()
        {
            InitializeComponent();
            outputFilePath = Path.Combine(Path.GetTempPath(), "centuri_recording.wav");
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                visualizerBitmap = new Bitmap(pnlVisualizer.Width, pnlVisualizer.Height);
                visualizerGraphics = Graphics.FromImage(visualizerBitmap);
                lastMagnitudes = new float[pnlVisualizer.Width];
                DrawInitialVisualizer();

                // Attach mouse handlers for dragging the borderless window
                pnlTitleBar.MouseDown += TitleBar_MouseDown;
                pnlTitleBar.MouseMove += TitleBar_MouseMove;
                lblTitle.MouseDown += TitleBar_MouseDown;
                lblTitle.MouseMove += TitleBar_MouseMove;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred during initialization:" +
                    $" {ex.Message}", "Initialization Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
            }
        }

        #endregion

        #region UI Control Event Handlers

        private void BtnRecord_Click(object sender, EventArgs e)
        {
            try
            {
                CleanupPreviousRecording();
                waveIn = new WaveInEvent
                {
                    WaveFormat = new WaveFormat(44100, 1)
                };
                writer = new WaveFileWriter(outputFilePath, waveIn.WaveFormat);

                waveIn.DataAvailable += OnDataAvailable;
                waveIn.RecordingStopped += OnRecordingStopped;

                waveIn.StartRecording();
                visualizerTimer.Start();
                UpdateUI(isRecording: true);
                lblStatus.Text = "Status: Recording...";
            }
            catch (NAudio.MmException mmEx)
            {
                MessageBox.Show($"Could not start recording. "
                    + $"Please ensure a microphone is connected and not in use by another application.\n\nDetails:"
                    + $" {mmEx.Message}", "Recording Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CleanupAfterError();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred while trying to record: "
                    + $"{ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CleanupAfterError();
            }
        }

        private void BtnStop_Click(object sender, EventArgs e)
        {
            try
            {
                waveIn?.StopRecording();
                visualizerTimer.Stop();
                StopPlayback();
                DrawInitialVisualizer();
                UpdateUI(isRecording: false, hasRecording: hasValidRecording);
                lblStatus.Text = "Status: Stopped";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while stopping: " + $"{ex.Message}",
                                "Error",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
            }
        }

        private void BtnPlay_Click(object sender, EventArgs e)
        {
            if (!hasValidRecording || !File.Exists(outputFilePath))
            {
                MessageBox.Show("No valid recording found to play.", 
                    "Playback Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                StopPlayback(); // Ensure any previous playback is stopped

                audioFileReader = new AudioFileReader(outputFilePath);
                var providerToPlay = new PitchShiftingSampleProvider(audioFileReader)
                {
                    PitchFactor = GetSelectedPitch()
                };
                waveOut = new WaveOutEvent();
                waveOut.Init(providerToPlay);
                waveOut.PlaybackStopped += OnPlaybackStopped;
                waveOut.Play();
                UpdateUI(isPlaying: true);
                lblStatus.Text = $"Status: Playing with {GetPitchName()} pitch...";
            }
            catch (System.Runtime.InteropServices.COMException comEx)
            {
                MessageBox.Show($"Could not play audio. " +
                    $"Please ensure your audio drivers are working correctly.\n\nDetails:" +
                    $" {comEx.Message}", "Playback Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CleanupAfterError();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred during playback:" +
                    $" {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                CleanupAfterError();
            }
        }

        private void VisualizerTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                visualizerGraphics.Clear(Color.Transparent);

                using (GraphicsPath path = new GraphicsPath())
                {
                    List<PointF> points = new List<PointF>();
                    for (int i = 0;
                        i < pnlVisualizer.Width;
                        i++)
                    {
                        int fftIndex = (int)(Math.Pow(i / (double)pnlVisualizer.Width, 2) * (fftLength / 2.0));
                        if (fftIndex >= fftBuffer.Length / 2) continue;

                        float magnitude = (float)Math.Sqrt((fftBuffer[fftIndex].X * fftBuffer[fftIndex].X) + fftBuffer[fftIndex].Y * fftBuffer[fftIndex].Y);
                        lastMagnitudes[i] += (magnitude - lastMagnitudes[i]) * 0.5f;
                        float yPos = (pnlVisualizer.Height / 2f) - (lastMagnitudes[i] * pnlVisualizer.Height * 1.5f);
                        points.Add(new PointF(i, Math.Max(0, Math.Min(pnlVisualizer.Height, yPos))));
                    }

                    if (points.Count > 1)
                    {
                        path.AddCurve(points.ToArray());

                        using (Matrix reflectionMatrix = new Matrix(1, 0, 0, -1, 0, pnlVisualizer.Height))
                        using (GraphicsPath reflectedPath = (GraphicsPath)path.Clone())
                        {
                            reflectedPath.Transform(reflectionMatrix);
                            path.AddPath(reflectedPath, true);
                        }

                        path.Flatten(new Matrix(), 0.3f);

                        if (path.PointCount > 0)
                        {
                            using (PathGradientBrush brush = new PathGradientBrush(path))
                            {
                                brush.CenterColor = Color.FromArgb(200, 100, 255, 255);
                                brush.SurroundColors = new Color[]
                                {
                                    Color.FromArgb(0, 0, 50, 100)
                                };
                                brush.FocusScales = new PointF(0.3f, 0.3f);
                                visualizerGraphics.FillPath(brush, path);
                            }
                        }

                        using (var pen = new Pen(Color.FromArgb(255, 200, 255, 255), 1.5f))
                        {
                            visualizerGraphics.DrawPath(pen, path);
                        }
                    }
                }
                pnlVisualizer.Image = visualizerBitmap;
            }
            catch (Exception)
            {
                // Silently fail on drawing errors to prevent UI crashes during visualization.
                // The visualizer might freeze, but the app will remain responsive.
            }
        }

        #endregion

        #region Audio Logic Callbacks

        void OnDataAvailable(object sender, WaveInEventArgs args)
        {
            try
            {
                writer?.Write(args.Buffer, 0, args.BytesRecorded);
                int samples = args.BytesRecorded / 2;
                for (int i = 0;
                    i < samples && i < fftLength;
                    i++)
                {
                    short sample = (short)((args.Buffer[(2 * i) + 1] << 8) | args.Buffer[2 * i]);
                    fftBuffer[i].X = (float)(sample / 32768.0) * (float)FastFourierTransform.HammingWindow(i, fftLength);
                    fftBuffer[i].Y = 0;
                }
                if (samples > 0)
                {
                    for (int i = samples;
                        i < fftLength;
                        i++)
                    {
                        fftBuffer[i].X = 0;
                        fftBuffer[i].Y = 0;
                    }
                    FastFourierTransform.FFT(true, (int)Math.Log(fftLength, 2.0), fftBuffer);
                }
            }
            catch (Exception)
            {
                // Stop recording if data cannot be processed
                waveIn?.StopRecording();
            }
        }

        void OnRecordingStopped(object sender, StoppedEventArgs args)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnRecordingStopped(sender, args)));
                return;
            }

            writer?.Dispose(); writer = null;
            waveIn?.Dispose(); waveIn = null;
            hasValidRecording = File.Exists(outputFilePath) && new FileInfo(outputFilePath).Length > 44; // Basic validation
            UpdateUI(isRecording: false, hasRecording: hasValidRecording);

            if (args.Exception != null)
            {
                MessageBox.Show($"Recording stopped unexpectedly: " +
                    $"{args.Exception.Message}", "Recording Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CleanupAfterError();
            }
        }

        void OnPlaybackStopped(object sender, StoppedEventArgs args)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() => OnPlaybackStopped(sender, args)));
                return;
            }

            StopPlayback();
            UpdateUI(isRecording: false, hasRecording: hasValidRecording);
            lblStatus.Text = "Status: Ready";

            if (args.Exception != null)
            {
                MessageBox.Show($"Playback stopped unexpectedly:" +
                    $" " + $"{args.Exception.Message}", "Playback Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                CleanupAfterError();
            }
        }

        #endregion

        #region Helper Methods

        private void DrawInitialVisualizer()
        {
            try
            {
                visualizerGraphics.Clear(Color.Transparent);
                pnlVisualizer.Image = visualizerBitmap;
            }
            catch (Exception)
            { /* Fail silently */ }
        }

        private void CleanupPreviousRecording()
        {
            StopPlayback(); // Ensure no files are in use
            writer?.Dispose(); writer = null;
            waveIn?.Dispose(); waveIn = null;

            if (File.Exists(outputFilePath))
            {
                try
                {
                    File.Delete(outputFilePath);
                }
                catch (IOException ex)
                {
                    // If the file is locked, we can't proceed with a new recording.
                    MessageBox.Show($"Could not delete temporary recording file. Please try again.\n\nDetails:"
                        + $" "
                        + $"{ex.Message}", "File Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    throw; // Re-throw to prevent starting a new recording
                }
            }
            hasValidRecording = false;
        }

        private void StopPlayback()
        {
            waveOut?.Stop();
            if (waveOut != null)
            {
                waveOut.Dispose();
                waveOut = null;
            }
            if (audioFileReader != null)
            {
                audioFileReader.Dispose();
                audioFileReader = null;
            }
        }

        private void CleanupAfterError()
        {
            // Resets the UI to a safe, initial state after an error occurs.
            waveIn?.Dispose(); waveIn = null;
            writer?.Dispose(); writer = null;
            StopPlayback();
            visualizerTimer.Stop();
            DrawInitialVisualizer();
            UpdateUI(isRecording: false, isPlaying: false, hasRecording: false);
            lblStatus.Text = "Status: Error";
        }

        private float GetSelectedPitch()
        {
            if (rbMan.Checked)
            {
                return 0.8f;
            }

            if (rbWoman.Checked)
            {
                return 1.2f;
            }

            if (rbChild.Checked)
            {
                return 1.5f;
            }

            return 1.0f;
        }

        private string GetPitchName()
        {
            if (rbMan.Checked)
            {
                return "Man";
            }

            if (rbWoman.Checked)
            {
                return "Woman";
            }

            if (rbChild.Checked)
            {
                return "Child";
            }

            return "Normal";
        }

        private void UpdateUI(bool isRecording = false, bool isPlaying = false, bool hasRecording = false)
        {
            btnRecord.Enabled = !isRecording && !isPlaying;
            btnStop.Enabled = isRecording || isPlaying;
            btnPlay.Enabled = !isRecording && !isPlaying && hasRecording;
            pnlSynth.Enabled = !isRecording && !isPlaying;
        }

        #endregion

        #region Borderless Form Logic

        private void TitleBar_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseLocation = e.Location;
            }
        }

        private void TitleBar_MouseMove(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Left += e.X - mouseLocation.X;
                Top += e.Y - mouseLocation.Y;
            }
        }

        private void BtnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        #endregion
    }

    #region Audio Processing Classes

    public class PitchShiftingSampleProvider : ISampleProvider
    {
        private readonly ISampleProvider sourceProvider;
        private readonly int channels;
        private float[] sourceBuffer;
        public float PitchFactor { get; set; } = 1.0f;
        public WaveFormat WaveFormat => sourceProvider.WaveFormat;

        public PitchShiftingSampleProvider(ISampleProvider source)
        {
            sourceProvider = source;
            channels = source.WaveFormat.Channels;
        }

        public int Read(float[] buffer, int offset, int count)
        {
            if (Math.Abs(PitchFactor - 1.0f) < 0.001f)
            {
                return sourceProvider.Read(buffer, offset, count);
            }
            int sourceSamplesRequired = (int)Math.Ceiling(count * PitchFactor);
            if (sourceBuffer == null || sourceBuffer.Length < sourceSamplesRequired)
            {
                sourceBuffer = new float[sourceSamplesRequired];
            }
            int sourceSamplesRead = sourceProvider.Read(sourceBuffer, 0, sourceSamplesRequired);
            int samplesWritten = 0;
            for (int n = 0; n < count / channels; n++)
            {
                double sourcePosition = n * PitchFactor;
                int sourceIndex = (int)sourcePosition;
                double fraction = sourcePosition - sourceIndex;
                if (sourceIndex + 1 >= sourceSamplesRead / channels)
                {
                    break;
                }
                for (int c = 0; c < channels; c++)
                {
                    float sample1 = sourceBuffer[(sourceIndex * channels) + c];
                    float sample2 = sourceBuffer[((sourceIndex + 1) * channels) + c];
                    buffer[offset + samplesWritten++] = (float)(sample1 + fraction * (sample2 - sample1));
                }
            }
            for (int i = samplesWritten;
                i < count;
                i++)
            {
                buffer[offset + i] = 0;
            }
            return samplesWritten;
        }
    }

    #endregion

    #region Advanced Custom UI Controls

    public class NexusBackgroundPanel : Panel
    {
        #region Fields
        private struct DataMote
        {
            public PointF Position;
            public float Velocity;
            public int Brightness;
        }
        private struct DataLink
        {
            public int MoteA_Index;
            public int MoteB_Index;
            public int Alpha;
        }

        private List<DataMote> _motes;
        private List<DataLink> _links;
        private readonly Random _rand = new Random();
        private readonly Timer _animationTimer;
        private float _gridOffset = 0;
        private PointF _mousePos;
        private bool _mouseInside = false;
        private float _hexGridAlpha = 0;
        private int _hexGridDirection = 1;
        #endregion

        #region Constructor
        public NexusBackgroundPanel()
        {
            DoubleBuffered = true;
            InitializeNexus();
            _animationTimer = new Timer
            {
                Interval = 16
            };
            _animationTimer.Tick += AnimationTimer_Tick;
            _animationTimer.Start();
        }
        #endregion

        #region Private Methods
        private void InitializeNexus()
        {
            _motes = new List<DataMote>();
            for (int i = 0;
                i < 100;
                i++)
            {
                _motes.Add(new DataMote
                {
                    Position = new PointF(_rand.Next(Width), _rand.Next(Height)),
                    Velocity = (float)(_rand.NextDouble() * 1.2 + 0.3),
                    Brightness = _rand.Next(50, 150)
                });
            }

            _links = new List<DataLink>();
        }

        private float GetDistance(PointF p1, PointF p2)
        {
            float dx = p1.X - p2.X;
            float dy = p1.Y - p2.Y;
            return (float)Math.Sqrt((dx * dx) + (dy * dy));
        }

        private void DrawHexGrid(Graphics g, Pen pen, int size)
        {
            float width = size;
            float height = (float)(Math.Sqrt(3) / 2 * width);
            for (float y = 0; y < Height + height; y += height)
            {
                for (float x = 0, col = 0;
                    x < Width + width;
                    x += width * 1.5f, col++)
                {
                    float xOffset = (col % 2 == 0) ? 0 : width * 0.75f;
                    float yOffset = (col % 2 == 0) ? 0 : height / 2;
                    DrawHexagon(g, pen, x + xOffset, y - yOffset, size / 2);
                }
            }
        }

        private void DrawHexagon(Graphics g, Pen pen, float x, float y, float radius)
        {
            PointF[] points = new PointF[6];
            for (int i = 0;
                i < 6;
                i++)
            {
                float angle = (float)(i * 60 * Math.PI / 180);
                points[i] = new PointF(x + radius * (float)Math.Cos(angle), y + radius * (float)Math.Sin(angle));
            }
            g.DrawPolygon(pen, points);
        }
        #endregion

        #region Event Handlers
        private void AnimationTimer_Tick(object sender, EventArgs e)
        {
            try
            {
                for (int i = 0;
                    i < _motes.Count;
                    i++)
                {
                    DataMote mote = _motes[i];
                    mote.Position.X -= mote.Velocity;
                    if (mote.Position.X < 0)
                    {
                        mote.Position.X = Width;
                        mote.Position.Y = _rand.Next(Height);
                    }
                    _motes[i] = mote;
                }

                _links.Clear();
                for (int i = 0;
                    i < _motes.Count;
                    i++)
                {
                    for (int j = i + 1;
                        j < _motes.Count;
                        j++)
                    {
                        float dist = GetDistance(_motes[i].Position, _motes[j].Position);
                        if (dist < 120)
                        {
                            _links.Add(new DataLink
                            {
                                MoteA_Index = i,
                                MoteB_Index = j,
                                Alpha = (int)(100 * (1 - (dist / 120)))
                            });
                        }
                    }
                }

                _hexGridAlpha += _hexGridDirection * 0.5f;
                if (_hexGridAlpha > 50 || _hexGridAlpha < 0) _hexGridDirection *= -1;

                _gridOffset = (_gridOffset - 0.2f) % 40;
                Invalidate();
            }
            catch (Exception) { /* Fail silently */ }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                base.OnPaint(e);
                e.Graphics.Clear(Color.FromArgb(10, 2, 22));
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                using (Pen gridPen = new Pen(Color.FromArgb(40, 0, 100, 150), 1))
                {
                    for (float i = _gridOffset;
                        i < Width;
                        i += 40)
                    {
                        e.Graphics.DrawLine(gridPen, i, 0, i, Height);
                    }

                    for (float i = 0;
                        i < Height;
                        i += 40)
                    {
                        e.Graphics.DrawLine(gridPen, 0, i, Width, i);
                    }
                }

                using (Pen hexPen = new Pen(Color.FromArgb((int)_hexGridAlpha, 70, 180, 255), 1))
                {
                    DrawHexGrid(e.Graphics, hexPen, 60);
                }

                if (_mouseInside)
                {
                    using (var path = new GraphicsPath())
                    {
                        path.AddEllipse(_mousePos.X - 150, _mousePos.Y - 150, 300, 300);
                        using (PathGradientBrush brush = new PathGradientBrush(path))
                        {
                            brush.CenterColor = Color.FromArgb(70, 70, 180, 255);
                            brush.SurroundColors = new[] { Color.Transparent };
                            e.Graphics.FillPath(brush, path);
                        }
                    }
                }

                foreach (var link in _links)
                {
                    using (var linkPen = new Pen(Color.FromArgb(link.Alpha, 100, 200, 255), 1))
                    {
                        e.Graphics.DrawLine(linkPen, _motes[link.MoteA_Index].Position, _motes[link.MoteB_Index].Position);
                    }
                }

                foreach (DataMote mote in _motes)
                {
                    using (var brush = new SolidBrush(Color.FromArgb(mote.Brightness, 150, 200, 255)))
                    {
                        e.Graphics.FillRectangle(brush, mote.Position.X, mote.Position.Y, mote.Velocity * 1.5f, 1.5f);
                    }
                }
            }
            catch (Exception)
            { /* Fail silently */ }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            _mousePos = e.Location;
            if (!_mouseInside) _mouseInside = true;
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _mouseInside = false;
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animationTimer?.Stop();
                _animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
        #endregion
    }

    public class GlassPanel : Panel
    {
        public GlassPanel()
        {
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.Opaque, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                base.OnPaint(e);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(35, 10, 40, 60)))
                using (Pen pen = new Pen(Color.FromArgb(180, 70, 180, 255), 1.5f))
                {
                    e.Graphics.FillRectangle(brush, ClientRectangle);
                    e.Graphics.DrawRectangle(pen, 0, 0, Width - 1, Height - 1);
                    int cornerSize = 15;
                    e.Graphics.DrawLine(pen, 0, cornerSize, 0, 0);
                    e.Graphics.DrawLine(pen, 0, 0, cornerSize, 0);
                    e.Graphics.DrawLine(pen, Width - 1, cornerSize, Width - 1, 0);
                    e.Graphics.DrawLine(pen, Width - 1, 0, Width - 1 - cornerSize, 0);
                    e.Graphics.DrawLine(pen, 0, Height - 1 - cornerSize, 0, Height - 1);
                    e.Graphics.DrawLine(pen, 0, Height - 1, cornerSize, Height - 1);
                    e.Graphics.DrawLine(pen, Width - 1, Height - 1 - cornerSize, Width - 1, Height - 1);
                    e.Graphics.DrawLine(pen, Width - 1, Height - 1, Width - 1 - cornerSize, Height - 1);
                }
            }
            catch (Exception)
            { /* Fail silently */ }
        }
    }

    public class FuturisticButton : Button
    {
        private readonly Color _borderColor = Color.FromArgb(70, 180, 255);
        private readonly Timer _animationTimer;
        private float _hoverGlow = 0f;
        private float _scanLinePos = -1f;
        private bool _isHovering = false;

        public FuturisticButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = Color.FromArgb(20, 30, 50);
            ForeColor = _borderColor;
            Font = new Font("Consolas", 12F, FontStyle.Bold);
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);

            _animationTimer = new Timer
            {
                Interval = 16
            };
            _animationTimer.Tick += (s, a) =>
            {
                if (_isHovering)
                {
                    if (_hoverGlow < 1f)
                    {
                        _hoverGlow += 0.1f;
                    }

                    _scanLinePos = (_scanLinePos + 0.05f) % 1.0f;
                }
                else
                {
                    if (_hoverGlow > 0f)
                    {
                        _hoverGlow -= 0.1f;
                    }

                    _scanLinePos = -1f;
                }
                Invalidate();
                if (Math.Abs(_hoverGlow) < 0.01 && !_isHovering)
                {
                    _animationTimer.Stop();
                }
            };
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                base.OnPaint(e);
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                Rectangle rect = new Rectangle(0, 0, Width - 1, Height - 1);
                Color fillColor = Enabled ? BackColor : Color.FromArgb(40, 40, 40);
                Color textColor = Enabled ? ForeColor : Color.Gray;

                using (SolidBrush b = new SolidBrush(fillColor))
                {
                    g.FillRectangle(b, ClientRectangle);
                }

                using (Pen p = new Pen(Enabled ? _borderColor : Color.Gray, 2f))
                {
                    g.DrawRectangle(p, rect);
                }

                if (_hoverGlow > 0)
                {
                    using (SolidBrush glowBrush = new SolidBrush(Color.FromArgb((int)(70 * _hoverGlow), _borderColor)))
                    {
                        g.FillRectangle(glowBrush, ClientRectangle);
                    }

                    if (_scanLinePos >= 0)
                    {
                        float y = Height * _scanLinePos;
                        using (Pen scanPen = new Pen(Color.FromArgb(150, 255, 255, 255), 2))
                        {
                            g.DrawLine(scanPen, 0, y, Width, y);
                        }
                    }
                }

                TextRenderer.DrawText(g, Text, Font,
                    ClientRectangle, textColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            catch (Exception)
            { /* Fail silently */ }
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _isHovering = true;
            _animationTimer.Start();
        }
        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _isHovering = false;
        }
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _animationTimer?.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    public class FuturisticRadioButton : RadioButton
    {
        private readonly Color _activeColor = Color.FromArgb(70, 180, 255);
        private readonly Color _glowColor = Color.FromArgb(150, 70, 180, 255);
        private readonly Color _inactiveColor = Color.Gray;

        public FuturisticRadioButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            Appearance = Appearance.Normal;
            AutoSize = false;
            Size = new Size(100, 26);
            Font = new Font("Consolas", 11.25F);
            ForeColor = Color.White;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            try
            {
                base.OnPaint(e);
                e.Graphics.Clear(Parent.BackColor);
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

                int d = 18;
                Rectangle circleRect = new Rectangle(0, (Height - d) / 2, d, d);
                Color borderColor = Checked ? _activeColor : _inactiveColor;

                using (Pen p = new Pen(borderColor, 2))
                {
                    e.Graphics.DrawEllipse(p, circleRect);
                }

                if (Checked)
                {
                    using (GraphicsPath gp = new GraphicsPath())
                    {
                        gp.AddEllipse(circleRect);
                        using (PathGradientBrush b = new PathGradientBrush(gp)
                        { 
                            CenterColor = _glowColor, SurroundColors = new[]
                            {
                                _activeColor
                            } 
                        })
                        {
                            e.Graphics.FillEllipse(b, circleRect.X + 3, circleRect.Y + 3, d - 6, d - 6);
                        }
                    }
                }

                Rectangle textRect = new Rectangle(d + 6, 0, Width - d - 6, Height);
                TextRenderer.DrawText(e.Graphics, Text, Font, textRect,
                    ForeColor, TextFormatFlags.Left | TextFormatFlags.VerticalCenter);
            }
            catch (Exception) 
            { /* Fail silently */ }
        }
    }
    #endregion
}