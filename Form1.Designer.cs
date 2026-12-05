namespace BetweenConCon_ver_0_8_0_Alpha
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            BetweenConCon = new Button();
            pictureBox1 = new PictureBox();
            btnLoad = new Button();
            btnPlay = new Button();
            btnStop = new Button();
            timer1 = new System.Windows.Forms.Timer(components);
            lblFrame = new Label();
            lblFPS = new Label();
            cmbFPS = new ComboBox();
            trkFrame = new TrackBar();
            btnOpenDiff = new Button();
            OpenCVTest = new Button();
            OpticalFlowTest = new Button();
            GenerateInbetween = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)trkFrame).BeginInit();
            SuspendLayout();
            // 
            // BetweenConCon
            // 
            BetweenConCon.Location = new Point(71, 35);
            BetweenConCon.Name = "BetweenConCon";
            BetweenConCon.Size = new Size(234, 63);
            BetweenConCon.TabIndex = 0;
            BetweenConCon.Text = "GenerateConCon";
            BetweenConCon.UseVisualStyleBackColor = true;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(411, 365);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(113, 104);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(144, 40);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(71, 150);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(144, 43);
            btnPlay.TabIndex = 3;
            btnPlay.Text = "▷ Play";
            btnPlay.UseVisualStyleBackColor = true;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(221, 150);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(84, 43);
            btnStop.TabIndex = 4;
            btnStop.Text = "□ Stop";
            btnStop.UseVisualStyleBackColor = true;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // lblFrame
            // 
            lblFrame.Location = new Point(0, 0);
            lblFrame.Name = "lblFrame";
            lblFrame.Size = new Size(100, 23);
            lblFrame.TabIndex = 0;
            // 
            // lblFPS
            // 
            lblFPS.Location = new Point(0, 0);
            lblFPS.Name = "lblFPS";
            lblFPS.Size = new Size(100, 23);
            lblFPS.TabIndex = 0;
            // 
            // cmbFPS
            // 
            cmbFPS.Location = new Point(0, 0);
            cmbFPS.Name = "cmbFPS";
            cmbFPS.Size = new Size(121, 23);
            cmbFPS.TabIndex = 0;
            // 
            // trkFrame
            // 
            trkFrame.Location = new Point(0, 0);
            trkFrame.Name = "trkFrame";
            trkFrame.Size = new Size(104, 45);
            trkFrame.TabIndex = 0;
            // 
            // btnOpenDiff
            // 
            btnOpenDiff.Location = new Point(203, 334);
            btnOpenDiff.Name = "btnOpenDiff";
            btnOpenDiff.Size = new Size(75, 23);
            btnOpenDiff.TabIndex = 11;
            btnOpenDiff.Text = "Open Diff";
            btnOpenDiff.UseVisualStyleBackColor = true;
            // 
            // OpenCVTest
            // 
            OpenCVTest.Location = new Point(0, 0);
            OpenCVTest.Name = "OpenCVTest";
            OpenCVTest.Size = new Size(114, 39);
            OpenCVTest.TabIndex = 2;
            OpenCVTest.Text = "OpenCV Test";
            OpenCVTest.UseVisualStyleBackColor = true;
            OpenCVTest.Click += btnOpenCVTest_Click;
            // 
            // OpticalFlowTest
            // 
            OpticalFlowTest.Location = new Point(120, 0);
            OpticalFlowTest.Name = "OpticalFlowTest";
            OpticalFlowTest.Size = new Size(103, 39);
            OpticalFlowTest.TabIndex = 3;
            OpticalFlowTest.Text = "Optical Flow Test";
            OpticalFlowTest.UseVisualStyleBackColor = true;
            OpticalFlowTest.Click += btnOpticalFlowTest_Click;
            // 
            // GenerateInbetween
            // 
            GenerateInbetween.Location = new Point(0, 45);
            GenerateInbetween.Name = "GenerateInbetween";
            GenerateInbetween.Size = new Size(114, 41);
            GenerateInbetween.TabIndex = 5;
            GenerateInbetween.Text = "Generate Inbetween";
            GenerateInbetween.UseVisualStyleBackColor = true;
            GenerateInbetween.Click += btnGenerateInbetween_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(411, 365);
            Controls.Add(GenerateInbetween);
            Controls.Add(OpticalFlowTest);
            Controls.Add(OpenCVTest);
            Controls.Add(pictureBox1);
            Name = "Form1";
            StartPosition = FormStartPosition.Manual;
            Text = "BetweenConCon_v0.8.0 Alpha";
            Resize += Form1_Resize;
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ((System.ComponentModel.ISupportInitialize)trkFrame).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Button BetweenConCon;
        private PictureBox pictureBox1;
        private Button btnLoad;
        private Button btnPlay;
        private Button btnStop;
        private System.Windows.Forms.Timer timer1;
        private Label lblFrame;
        private Label lblFPS;
        private ComboBox cmbFPS;
        private TrackBar trkFrame;
        private Button btnOpenDiff;
        private Button OpenCVTest;
        private Button OpticalFlowTest;
        private Button GenerateInbetween;
    }

}
