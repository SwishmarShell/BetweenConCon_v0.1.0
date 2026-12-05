using BetweenConCon_ver_0_1_0;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BetweenConCon_ver_0_8_0_Alpha
{

    public partial class ControlForm : Form
    {
        private Form1? normalViewer;
        private DiffForm? diffViewer;
        private LogForm? logForm;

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

        private void UpdateLogButtonState()
        {
            if (logForm != null &&
                !logForm.IsDisposed &&
                logForm.Visible)
            {
                btnOpenLog.Text =
                    "Close Log";
            }
            else
            {
                btnOpenLog.Text =
                    "Open Log";
            }
        }

        private void btnOpenLog_Click(object sender,EventArgs e)
        {
            if (logForm != null &&
                !logForm.IsDisposed &&
                logForm.Visible)
            {
                logForm.Close();
                UpdateLogButtonState();

                return;
            }

            if (normalViewer == null)
                return;

            if (normalViewer.DiffLogLines.Count == 0)
            {
                MessageBox.Show(
                    "There are no logs.\n" +
                    "Please execute 'GenerateConCon' or 'Load CSV'.\n" +
                    "ログがありません。Load CSV を実行してください。");

                return;
            }                       

            if (logForm == null ||
                logForm.IsDisposed)
            {
                logForm =
                    new LogForm();

                logForm.FormClosed +=
                    (s, args) =>
                    {
                        UpdateLogButtonState();
                    };
            }

            logForm.ClearLog();

            foreach (var line in normalViewer.DiffLogLines)
                {
                    logForm.AddLog(line);
                }

            logForm.Show();
            UpdateLogButtonState();
        }

        private void btnLoadCSV_Click(object sender,EventArgs e)
        {
            string csvPath =
                @"C:\Anime\TestImages\Diff_Output\DiffLog.csv";

            if (!File.Exists(csvPath))
            {
                MessageBox.Show(
                    "DiffLog.csv cannot be found.\n" +
                    "DiffLog.csv が見つかりません");
                return;
            }

            if (logForm == null ||
                logForm.IsDisposed)
            {
                logForm =
                    new LogForm();

                logForm.Show();
                UpdateLogButtonState();

                MessageBox.Show(
                    "DiffLog.CVS file Loaded.\n" +
                    "DiffLog.CVS ファイルを読み込みました。");
            }

            logForm.ClearLog();

            string[] lines =
                File.ReadAllLines(csvPath);

                normalViewer.DiffLogLines.Clear();

            foreach (string line in lines)
            {
                normalViewer.DiffLogLines.Add(line);

                logForm.AddLog(line);
            }

        }

        
        private void btnExportCSV_Click(object sender,EventArgs e)
        {
            if (normalViewer == null)
                return;

            string path =
                @"C:\Anime\TestImages\Diff_Output\DiffLog.csv";

            if (File.Exists(path))
            {
                DialogResult result =
                    MessageBox.Show(
                        "Do you want to overwrite the existing CSV?\n" +
                        "CSVファイルを上書きしますか？",
                        "CSV Export",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                if (result == DialogResult.No)
                {
                    return;
                }
            }

            File.WriteAllLines(
                path,
                normalViewer.DiffLogLines);

            MessageBox.Show(
                "DiffLog.csv を保存しました");
        }

        private void btnExportMotionCSV_Click(object sender,EventArgs e)
        {
            if (normalViewer == null)
                return;

            string path =
                @"C:\Anime\TestImages\Motion_Output\MotionVector.csv";

            Directory.CreateDirectory(
                @"C:\Anime\TestImages\Motion_Output");

            File.WriteAllLines(
                path,
                normalViewer.MotionVectorLines);

            MessageBox.Show(
                "MotionVector.csv Export Complete.");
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
