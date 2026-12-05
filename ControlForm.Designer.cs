namespace BetweenConCon_ver_0_8_0_Alpha
{
    partial class ControlForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            Control1 = new GroupBox();
            btnLoadCSV = new Button();
            btnExportCSV = new Button();
            btnOpenLog = new Button();
            BetweenConCon = new Button();
            btnOpenDiff = new Button();
            btnLoad = new Button();
            btnPlay = new Button();
            trkFrame = new TrackBar();
            btnStop = new Button();
            cmbFPS = new ComboBox();
            lblFrame = new Label();
            lblFPS = new Label();
            timerStatus = new System.Windows.Forms.Timer(components);
            ExportMotionCSV = new Button();
            Control1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)trkFrame).BeginInit();
            SuspendLayout();
            // 
            // Control1
            // 
            Control1.Controls.Add(ExportMotionCSV);
            Control1.Controls.Add(btnLoadCSV);
            Control1.Controls.Add(btnExportCSV);
            Control1.Controls.Add(btnOpenLog);
            Control1.Controls.Add(BetweenConCon);
            Control1.Controls.Add(btnOpenDiff);
            Control1.Controls.Add(btnLoad);
            Control1.Controls.Add(btnPlay);
            Control1.Controls.Add(trkFrame);
            Control1.Controls.Add(btnStop);
            Control1.Controls.Add(cmbFPS);
            Control1.Controls.Add(lblFrame);
            Control1.Controls.Add(lblFPS);
            Control1.Location = new Point(12, 12);
            Control1.Name = "Control1";
            Control1.Size = new Size(382, 255);
            Control1.TabIndex = 13;
            Control1.TabStop = false;
            Control1.Text = "BetweenConCon [ Controls Panel ]";
            // 
            // btnLoadCSV
            // 
            btnLoadCSV.BackColor = SystemColors.ControlDark;
            btnLoadCSV.ForeColor = SystemColors.ButtonHighlight;
            btnLoadCSV.Location = new Point(301, 109);
            btnLoadCSV.Name = "btnLoadCSV";
            btnLoadCSV.Size = new Size(72, 23);
            btnLoadCSV.TabIndex = 14;
            btnLoadCSV.Text = "Load CSV";
            btnLoadCSV.UseVisualStyleBackColor = false;
            btnLoadCSV.Click += btnLoadCSV_Click;
            // 
            // btnExportCSV
            // 
            btnExportCSV.BackColor = SystemColors.ControlDarkDark;
            btnExportCSV.ForeColor = SystemColors.ButtonHighlight;
            btnExportCSV.Location = new Point(301, 138);
            btnExportCSV.Name = "btnExportCSV";
            btnExportCSV.Size = new Size(72, 23);
            btnExportCSV.TabIndex = 13;
            btnExportCSV.Text = "Export CSV";
            btnExportCSV.UseVisualStyleBackColor = false;
            btnExportCSV.Click += btnExportCSV_Click;
            // 
            // btnOpenLog
            // 
            btnOpenLog.BackColor = SystemColors.ControlDark;
            btnOpenLog.ForeColor = SystemColors.ButtonHighlight;
            btnOpenLog.Location = new Point(301, 80);
            btnOpenLog.Name = "btnOpenLog";
            btnOpenLog.Size = new Size(72, 23);
            btnOpenLog.TabIndex = 12;
            btnOpenLog.Text = "Open Log";
            btnOpenLog.UseVisualStyleBackColor = false;
            btnOpenLog.Click += btnOpenLog_Click;
            // 
            // BetweenConCon
            // 
            BetweenConCon.BackColor = SystemColors.ControlLight;
            BetweenConCon.Font = new Font("Yu Gothic UI", 15F);
            BetweenConCon.Location = new Point(0, 22);
            BetweenConCon.Name = "BetweenConCon";
            BetweenConCon.Size = new Size(196, 63);
            BetweenConCon.TabIndex = 0;
            BetweenConCon.Text = "GenerateConCon";
            BetweenConCon.UseVisualStyleBackColor = false;
            BetweenConCon.Click += btnGenerate_Click;
            // 
            // btnOpenDiff
            // 
            btnOpenDiff.BackColor = SystemColors.ControlDark;
            btnOpenDiff.ForeColor = Color.Cornsilk;
            btnOpenDiff.Location = new Point(301, 34);
            btnOpenDiff.Name = "btnOpenDiff";
            btnOpenDiff.Size = new Size(72, 40);
            btnOpenDiff.TabIndex = 11;
            btnOpenDiff.Text = "Open Diff";
            btnOpenDiff.UseVisualStyleBackColor = false;
            btnOpenDiff.Click += btnOpenDiff_Click;
            // 
            // btnLoad
            // 
            btnLoad.BackColor = SystemColors.InactiveCaption;
            btnLoad.Font = new Font("Yu Gothic UI", 12F);
            btnLoad.Location = new Point(202, 22);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(93, 61);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnPlay
            // 
            btnPlay.BackColor = SystemColors.ControlLightLight;
            btnPlay.Font = new Font("Yu Gothic UI", 13F, FontStyle.Bold);
            btnPlay.ForeColor = Color.CornflowerBlue;
            btnPlay.Location = new Point(0, 91);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(144, 43);
            btnPlay.TabIndex = 3;
            btnPlay.Text = "▷ Play";
            btnPlay.UseVisualStyleBackColor = false;
            btnPlay.Click += btnPlay_Click;
            // 
            // trkFrame
            // 
            trkFrame.BackColor = SystemColors.GrayText;
            trkFrame.Location = new Point(0, 176);
            trkFrame.Maximum = 16;
            trkFrame.Name = "trkFrame";
            trkFrame.Size = new Size(373, 45);
            trkFrame.TabIndex = 8;
            trkFrame.Scroll += trkFrame_Scroll;
            // 
            // btnStop
            // 
            btnStop.Font = new Font("Microsoft Sans Serif", 12F);
            btnStop.ForeColor = Color.DarkGoldenrod;
            btnStop.Location = new Point(150, 91);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(84, 43);
            btnStop.TabIndex = 4;
            btnStop.Text = "□ Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // cmbFPS
            // 
            cmbFPS.BackColor = SystemColors.ScrollBar;
            cmbFPS.FormattingEnabled = true;
            cmbFPS.Location = new Point(0, 140);
            cmbFPS.Name = "cmbFPS";
            cmbFPS.Size = new Size(121, 23);
            cmbFPS.TabIndex = 7;
            cmbFPS.Text = "Select  << FPS >";
            cmbFPS.SelectedIndexChanged += cmbFPS_SelectedIndexChanged;
            // 
            // lblFrame
            // 
            lblFrame.AutoSize = true;
            lblFrame.Location = new Point(0, 224);
            lblFrame.Name = "lblFrame";
            lblFrame.Size = new Size(52, 15);
            lblFrame.TabIndex = 5;
            lblFrame.Text = "Frame : -";
            // 
            // lblFPS
            // 
            lblFPS.AutoSize = true;
            lblFPS.Location = new Point(127, 148);
            lblFPS.Name = "lblFPS";
            lblFPS.Size = new Size(40, 15);
            lblFPS.TabIndex = 6;
            lblFPS.Text = "FPS : -";
            // 
            // timerStatus
            // 
            timerStatus.Tick += timerStatus_Tick;
            // 
            // ExportMotionCSV
            // 
            ExportMotionCSV.BackColor = SystemColors.ActiveCaption;
            ExportMotionCSV.ForeColor = SystemColors.ButtonHighlight;
            ExportMotionCSV.Location = new Point(240, 91);
            ExportMotionCSV.Name = "ExportMotionCSV";
            ExportMotionCSV.Size = new Size(55, 70);
            ExportMotionCSV.TabIndex = 15;
            ExportMotionCSV.Text = "Export Motion CSV";
            ExportMotionCSV.UseVisualStyleBackColor = false;
            ExportMotionCSV.Click += btnExportMotionCSV_Click;
            // 
            // ControlForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveCaption;
            ClientSize = new Size(406, 279);
            Controls.Add(Control1);
            Name = "ControlForm";
            Text = "ControlForm";
            Load += ControlForm_Load;
            Control1.ResumeLayout(false);
            Control1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)trkFrame).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox Control1;
        private Button BetweenConCon;
        private Button btnOpenDiff;
        private Button btnLoad;
        private Button btnPlay;
        private TrackBar trkFrame;
        private Button btnStop;
        private ComboBox cmbFPS;
        private Label lblFrame;
        private Label lblFPS;
        private System.Windows.Forms.Timer timerStatus;
        private Button btnOpenLog;
        private Button btnExportCSV;
        private Button btnLoadCSV;
        private Button ExportMotionCSV;
    }
}