using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BetweenConCon_ver_0_1_0
{

    public partial class ControlForm : Form
    {
        private Form1? normalViewer;
        private DiffForm? diffViewer;

        public ControlForm()
        {
            InitializeComponent();

            this.Text =
                "BetweenConCon < Controls Panel >";
            
            this.TopMost = true;

            cmbFPS.Items.Add("5");
            cmbFPS.Items.Add("10");
            cmbFPS.Items.Add("15");
            cmbFPS.Items.Add("20");
            cmbFPS.Items.Add("25");
            cmbFPS.Items.Add("30");

            cmbFPS.SelectedIndex = 1;

            this.Load += ControlForm_Load;

            timerStatus.Tick += timerStatus_Tick;
        }


        private void btnGenerate_Click(object sender,EventArgs e)
        {
            normalViewer?.GenerateSequence();
        }

        public void ConnectViewers(Form1 normal,DiffForm diff)
        {
            normalViewer = normal;
            diffViewer = diff;
        }

        private void btnLoad_Click(object sender,EventArgs e)
        {
            normalViewer?.LoadSequence();

            if (normalViewer != null)
            {
                trkFrame.Minimum = 0;
                trkFrame.Maximum =
                    normalViewer.TotalFrames - 1;

                trkFrame.Value = 0;
            }

            UpdateStatus();
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            normalViewer?.StartPlayback();
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            if (normalViewer != null)
            {
                normalViewer?.StopPlayback();
            }
        }

        private void btnOpenDiff_Click(object sender,EventArgs e)
        {
            if (diffViewer == null)
                return;

            if (!diffViewer.Visible)
            {
                diffViewer.Show();

                btnOpenDiff.Text =
                    "Hide Diff";
            }
            else
            {
                diffViewer.Hide();

                btnOpenDiff.Text =
                    "Show Diff";
            }
        }

        private void UpdateStatus()
        {
            if (normalViewer == null)
                return;

            Form1 viewer =
                normalViewer;

            lblFrame.Text =
                $"Frame : "
                + $"{viewer.CurrentFrame + 1}"
                + $"/{viewer.TotalFrames}"
                + $" [{viewer.CurrentFileName}]";

            lblFPS.Text =
                $"FPS : {viewer.CurrentFPS}";
        }

        private void ControlForm_Load(object sender,EventArgs e)
        {
            timerStatus.Start();
        }

        private void timerStatus_Tick(object sender,EventArgs e)
        {
            UpdateStatus();

            if (normalViewer == null)
                return;

            if (normalViewer.TotalFrames == 0)
                return;

            if (normalViewer.CurrentFrame <= trkFrame.Maximum)
            {
                trkFrame.Value =
                    normalViewer.CurrentFrame;
            }
        }

        private void cmbFPS_SelectedIndexChanged(object sender,EventArgs e)
        {

            if (normalViewer == null)
                return;

            int fps =
                int.Parse(
                    cmbFPS.Text);

            normalViewer.SetFPS(fps);

            UpdateStatus();
        }

        private void trkFrame_Scroll(object sender,EventArgs e)
        {
            if (normalViewer == null)
                return;

            normalViewer.SetFrame(
                trkFrame.Value);
        }

        public void UpdateFrameSlider()
        {
            if (normalViewer == null)
                return;

            trkFrame.Value =
                normalViewer.CurrentFrame;
        }


    }
}
