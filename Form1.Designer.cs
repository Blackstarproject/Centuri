namespace Centuri
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                if (components != null) { components.Dispose(); }
                waveIn?.StopRecording();
                waveOut?.Stop();
                visualizerTimer?.Dispose();
                visualizerGraphics?.Dispose();
                visualizerBitmap?.Dispose();
                waveIn?.Dispose();
                writer?.Dispose();
                waveOut?.Dispose();
                audioFileReader?.Dispose();
                if (!string.IsNullOrEmpty(outputFilePath) && System.IO.File.Exists(outputFilePath))
                {
                    try { System.IO.File.Delete(outputFilePath); } catch (System.IO.IOException) { }
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlVisualizer = new System.Windows.Forms.PictureBox();
            this.pnlControls = new Centuri.GlassPanel();
            this.btnPlay = new Centuri.FuturisticButton();
            this.btnStop = new Centuri.FuturisticButton();
            this.btnRecord = new Centuri.FuturisticButton();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlSynth = new Centuri.GlassPanel();
            this.rbChild = new Centuri.FuturisticRadioButton();
            this.rbWoman = new Centuri.FuturisticRadioButton();
            this.rbMan = new Centuri.FuturisticRadioButton();
            this.rbNormal = new Centuri.FuturisticRadioButton();
            this.label1 = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.visualizerTimer = new System.Windows.Forms.Timer(this.components);
            this.pnlTitleBar = new System.Windows.Forms.Panel();
            this.btnClose = new Centuri.FuturisticButton();
            this.pnlMain = new Centuri.NexusBackgroundPanel();
            ((System.ComponentModel.ISupportInitialize)(this.pnlVisualizer)).BeginInit();
            this.pnlControls.SuspendLayout();
            this.pnlSynth.SuspendLayout();
            this.pnlTitleBar.SuspendLayout();
            this.pnlMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlVisualizer
            // 
            this.pnlVisualizer.BackColor = System.Drawing.Color.Transparent;
            this.pnlVisualizer.Location = new System.Drawing.Point(34, 69);
            this.pnlVisualizer.Name = "pnlVisualizer";
            this.pnlVisualizer.Size = new System.Drawing.Size(597, 100);
            this.pnlVisualizer.TabIndex = 1;
            this.pnlVisualizer.TabStop = false;
            // 
            // pnlControls
            // 
            this.pnlControls.BackColor = System.Drawing.Color.Transparent;
            this.pnlControls.Controls.Add(this.btnPlay);
            this.pnlControls.Controls.Add(this.btnStop);
            this.pnlControls.Controls.Add(this.btnRecord);
            this.pnlControls.Controls.Add(this.lblStatus);
            this.pnlControls.Location = new System.Drawing.Point(34, 187);
            this.pnlControls.Name = "pnlControls";
            this.pnlControls.Size = new System.Drawing.Size(290, 222);
            this.pnlControls.TabIndex = 2;
            // 
            // btnPlay
            // 
            this.btnPlay.Enabled = false;
            this.btnPlay.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnPlay.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(180)))), ((int)(((byte)(255)))));
            this.btnPlay.Location = new System.Drawing.Point(35, 126);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(220, 40);
            this.btnPlay.TabIndex = 2;
            this.btnPlay.Text = "PLAY";
            this.btnPlay.Click += new System.EventHandler(this.BtnPlay_Click);
            // 
            // btnStop
            // 
            this.btnStop.Enabled = false;
            this.btnStop.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(180)))), ((int)(((byte)(255)))));
            this.btnStop.Location = new System.Drawing.Point(35, 80);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(220, 40);
            this.btnStop.TabIndex = 1;
            this.btnStop.Text = "STOP";
            this.btnStop.Click += new System.EventHandler(this.BtnStop_Click);
            // 
            // btnRecord
            // 
            this.btnRecord.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnRecord.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(180)))), ((int)(((byte)(255)))));
            this.btnRecord.Location = new System.Drawing.Point(35, 34);
            this.btnRecord.Name = "btnRecord";
            this.btnRecord.Size = new System.Drawing.Size(220, 40);
            this.btnRecord.TabIndex = 0;
            this.btnRecord.Text = "RECORD";
            this.btnRecord.Click += new System.EventHandler(this.BtnRecord_Click);
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Consolas", 9.75F);
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(3, 185);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(284, 23);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.Text = "Status: Ready";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlSynth
            // 
            this.pnlSynth.BackColor = System.Drawing.Color.Transparent;
            this.pnlSynth.Controls.Add(this.rbChild);
            this.pnlSynth.Controls.Add(this.rbWoman);
            this.pnlSynth.Controls.Add(this.rbMan);
            this.pnlSynth.Controls.Add(this.rbNormal);
            this.pnlSynth.Controls.Add(this.label1);
            this.pnlSynth.Location = new System.Drawing.Point(341, 187);
            this.pnlSynth.Name = "pnlSynth";
            this.pnlSynth.Size = new System.Drawing.Size(290, 222);
            this.pnlSynth.TabIndex = 3;
            // 
            // rbChild
            // 
            this.rbChild.Font = new System.Drawing.Font("Consolas", 11.25F);
            this.rbChild.ForeColor = System.Drawing.Color.White;
            this.rbChild.Location = new System.Drawing.Point(40, 169);
            this.rbChild.Name = "rbChild";
            this.rbChild.Size = new System.Drawing.Size(100, 26);
            this.rbChild.TabIndex = 4;
            this.rbChild.Text = "Child";
            // 
            // rbWoman
            // 
            this.rbWoman.Font = new System.Drawing.Font("Consolas", 11.25F);
            this.rbWoman.ForeColor = System.Drawing.Color.White;
            this.rbWoman.Location = new System.Drawing.Point(40, 139);
            this.rbWoman.Name = "rbWoman";
            this.rbWoman.Size = new System.Drawing.Size(100, 26);
            this.rbWoman.TabIndex = 3;
            this.rbWoman.Text = "Woman";
            // 
            // rbMan
            // 
            this.rbMan.Font = new System.Drawing.Font("Consolas", 11.25F);
            this.rbMan.ForeColor = System.Drawing.Color.White;
            this.rbMan.Location = new System.Drawing.Point(40, 109);
            this.rbMan.Name = "rbMan";
            this.rbMan.Size = new System.Drawing.Size(100, 26);
            this.rbMan.TabIndex = 2;
            this.rbMan.Text = "Man";
            // 
            // rbNormal
            // 
            this.rbNormal.Checked = true;
            this.rbNormal.Font = new System.Drawing.Font("Consolas", 11.25F);
            this.rbNormal.ForeColor = System.Drawing.Color.White;
            this.rbNormal.Location = new System.Drawing.Point(40, 79);
            this.rbNormal.Name = "rbNormal";
            this.rbNormal.Size = new System.Drawing.Size(100, 26);
            this.rbNormal.TabIndex = 1;
            this.rbNormal.TabStop = true;
            this.rbNormal.Text = "Normal";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Consolas", 14.25F, System.Drawing.FontStyle.Bold);
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(35, 34);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(140, 22);
            this.label1.TabIndex = 0;
            this.label1.Text = "Voice Profile";
            // 
            // lblTitle
            // 
            this.lblTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Consolas", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(180)))), ((int)(((byte)(255)))));
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(664, 52);
            this.lblTitle.TabIndex = 5;
            this.lblTitle.Text = "C E N T U R I";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // visualizerTimer
            // 
            this.visualizerTimer.Interval = 25;
            this.visualizerTimer.Tick += new System.EventHandler(this.VisualizerTimer_Tick);
            // 
            // pnlTitleBar
            // 
            this.pnlTitleBar.BackColor = System.Drawing.Color.Transparent;
            this.pnlTitleBar.Controls.Add(this.btnClose);
            this.pnlTitleBar.Controls.Add(this.lblTitle);
            this.pnlTitleBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTitleBar.Location = new System.Drawing.Point(0, 0);
            this.pnlTitleBar.Name = "pnlTitleBar";
            this.pnlTitleBar.Size = new System.Drawing.Size(664, 52);
            this.pnlTitleBar.TabIndex = 6;
            // 
            // btnClose
            // 
            this.btnClose.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClose.Font = new System.Drawing.Font("Consolas", 12F, System.Drawing.FontStyle.Bold);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(180)))), ((int)(((byte)(255)))));
            this.btnClose.Location = new System.Drawing.Point(623, 11);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(29, 29);
            this.btnClose.TabIndex = 6;
            this.btnClose.Text = "X";
            this.btnClose.Click += new System.EventHandler(this.BtnClose_Click);
            // 
            // pnlMain
            // 
            this.pnlMain.Controls.Add(this.pnlVisualizer);
            this.pnlMain.Controls.Add(this.pnlControls);
            this.pnlMain.Controls.Add(this.pnlSynth);
            this.pnlMain.Controls.Add(this.pnlTitleBar);
            this.pnlMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlMain.Location = new System.Drawing.Point(0, 0);
            this.pnlMain.Name = "pnlMain";
            this.pnlMain.Size = new System.Drawing.Size(664, 441);
            this.pnlMain.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(664, 441);
            this.Controls.Add(this.pnlMain);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Centuri Voice Synthesizer";
            this.Load += new System.EventHandler(this.Form1_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pnlVisualizer)).EndInit();
            this.pnlControls.ResumeLayout(false);
            this.pnlSynth.ResumeLayout(false);
            this.pnlSynth.PerformLayout();
            this.pnlTitleBar.ResumeLayout(false);
            this.pnlMain.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private NexusBackgroundPanel pnlMain;
        private System.Windows.Forms.PictureBox pnlVisualizer;
        private GlassPanel pnlControls;
        private FuturisticButton btnPlay;
        private FuturisticButton btnStop;
        private FuturisticButton btnRecord;
        private GlassPanel pnlSynth;
        private System.Windows.Forms.Label lblStatus;
        private FuturisticRadioButton rbChild;
        private FuturisticRadioButton rbWoman;
        private FuturisticRadioButton rbMan;
        private FuturisticRadioButton rbNormal;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Timer visualizerTimer;
        private System.Windows.Forms.Panel pnlTitleBar;
        private FuturisticButton btnClose;
    }
}