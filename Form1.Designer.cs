namespace BetweenConCon_ver_0_1_0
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
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // BetweenConCon
            // 
            BetweenConCon.Location = new Point(418, 3);
            BetweenConCon.Name = "BetweenConCon";
            BetweenConCon.Size = new Size(234, 63);
            BetweenConCon.TabIndex = 0;
            BetweenConCon.Text = "GenerateConCon";
            BetweenConCon.UseVisualStyleBackColor = true;
            BetweenConCon.Click += button1_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.White;
            pictureBox1.Location = new Point(12, 12);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(400, 400);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 1;
            pictureBox1.TabStop = false;
            // 
            // btnLoad
            // 
            btnLoad.Location = new Point(460, 72);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(144, 40);
            btnLoad.TabIndex = 2;
            btnLoad.Text = "Load";
            btnLoad.UseVisualStyleBackColor = true;
            btnLoad.Click += btnLoad_Click;
            // 
            // btnPlay
            // 
            btnPlay.Location = new Point(418, 118);
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new Size(144, 43);
            btnPlay.TabIndex = 3;
            btnPlay.Text = "▷ Play";
            btnPlay.UseVisualStyleBackColor = true;
            btnPlay.Click += btnPlay_Click;
            // 
            // btnStop
            // 
            btnStop.Location = new Point(568, 118);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(84, 43);
            btnStop.TabIndex = 4;
            btnStop.Text = "□ Stop";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // timer1
            // 
            timer1.Tick += timer1_Tick;
            // 
            // lblFrame
            // 
            lblFrame.AutoSize = true;
            lblFrame.Location = new Point(418, 164);
            lblFrame.Name = "lblFrame";
            lblFrame.Size = new Size(52, 15);
            lblFrame.TabIndex = 5;
            lblFrame.Text = "Frame : -";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(707, 450);
            Controls.Add(lblFrame);
            Controls.Add(btnStop);
            Controls.Add(btnPlay);
            Controls.Add(btnLoad);
            Controls.Add(pictureBox1);
            Controls.Add(BetweenConCon);
            Name = "Form1";
            Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BetweenConCon;
        private PictureBox pictureBox1;
        private Button btnLoad;
        private Button btnPlay;
        private Button btnStop;
        private System.Windows.Forms.Timer timer1;
        private Label lblFrame;
    }

}
