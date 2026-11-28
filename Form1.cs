using System.Drawing;
using System.IO;
namespace BetweenConCon_ver_0_1_0
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string sourceFolder =
                @"C:\Anime\TestImages\Source";

            string outputFolder =
                @"C:\Anime\TestImages\Output";

            Directory.CreateDirectory(
                outputFolder);

            string[] files =
                Directory.GetFiles(
                    sourceFolder,
                    "*_001.png");

            Array.Sort(files);

            int generatedCount = 0;

            for (int i = 0; i < files.Length - 1; i++)
            {
                string file1 = files[i];
                string file2 = files[i + 1];

                using Bitmap bmp1 =
                    new Bitmap(file1);

                using Bitmap bmp2 =
                    new Bitmap(file2);

                Bitmap img25 =
                    CreateBlendImage(
                        bmp1,
                        bmp2,
                        0.25);

                Bitmap img50 =
                    CreateBlendImage(
                        bmp1,
                        bmp2,
                        0.50);

                Bitmap img75 =
                    CreateBlendImage(
                        bmp1,
                        bmp2,
                        0.75);

                string baseName =
                    Path.GetFileNameWithoutExtension(
                        file1);

                string output25 =
                    Path.Combine(
                        outputFolder,
                        baseName.Replace(
                            "_001",
                            "_025")
                        + ".png");

                string output50 =
                    Path.Combine(
                        outputFolder,
                        baseName.Replace(
                            "_001",
                            "_050")
                        + ".png");

                string output75 =
                    Path.Combine(
                        outputFolder,
                        baseName.Replace(
                            "_001",
                            "_075")
                        + ".png");

                if (File.Exists(output25))
                    File.Delete(output25);

                if (File.Exists(output50))
                    File.Delete(output50);

                if (File.Exists(output75))
                    File.Delete(output75);

                img25.Save(output25);
                img50.Save(output50);
                img75.Save(output75);

                img25.Dispose();
                img50.Dispose();
                img75.Dispose();

                generatedCount += 3;
            }

            CreatePlaybackFolder();

            MessageBox.Show(
                $"{generatedCount} –‡¶¬‚µ‚Ü‚µ‚½");
        }

        private Bitmap CreateBlendImage(Bitmap bmp1,Bitmap bmp2,double ratio)
        {
            Bitmap result =
                new Bitmap(
                    bmp1.Width,
                    bmp1.Height);

            for (int y = 0; y < bmp1.Height; y++)
            {
                for (int x = 0; x < bmp1.Width; x++)
                {
                    Color c1 =
                        bmp1.GetPixel(x, y);

                    Color c2 =
                        bmp2.GetPixel(x, y);

                    byte a =
                        (byte)(c1.A * (1 - ratio)
                             + c2.A * ratio);

                    byte r =
                        (byte)(c1.R * (1 - ratio)
                             + c2.R * ratio);

                    byte g =
                        (byte)(c1.G * (1 - ratio)
                             + c2.G * ratio);

                    byte b =
                        (byte)(c1.B * (1 - ratio)
                             + c2.B * ratio);

                    result.SetPixel(
                        x,
                        y,
                        Color.FromArgb(
                            a,
                            r,
                            g,
                            b));
                }
            }

            return result;
        }


        private List<string> imageFiles =
            new List<string>();

        private int currentFrame = 0;


        private void btnLoad_Click(object sender,EventArgs e)
        {
            string playbackFolder =
                @"C:\Anime\TestImages\Playback";

            imageFiles =
                Directory.GetFiles(
                    playbackFolder,
                    "*.png")
                .OrderBy(f => f)
                .ToList();

            currentFrame = 0;

            if (imageFiles.Count > 0)
            {
                pictureBox1.Image =
                    new Bitmap(imageFiles[0]);

                MessageBox.Show(
                    "Å‰‚Ì‰æ‘œ‚ð•\Ž¦‚µ‚Ü‚µ‚½");
            }

            lblFrame.Text =
                $"Frame : 1 / {imageFiles.Count}";

            MessageBox.Show(
                $"{imageFiles.Count}–‡ƒ[ƒh");
        }

        private void btnPlay_Click(object sender, EventArgs e)
        {
            timer1.Interval = 100;

            timer1.Start();

            //if (imageFiles.Count > 1)
            //{
            //    pictureBox1.Image =
            //        new Bitmap(
            //            imageFiles[1]);
            //}
        }

        private void btnStop_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }
        
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (imageFiles.Count == 0)
                return;

            currentFrame++;

            if (currentFrame >= imageFiles.Count)
            {
                currentFrame = 0;
            }

            if (pictureBox1.Image != null)
            {
                Image oldImage =
                    pictureBox1.Image;

                pictureBox1.Image = null;

                oldImage.Dispose();
            }

            pictureBox1.Image =
                Image.FromFile(
                    imageFiles[currentFrame]);

            lblFrame.Text =
                $"Frame : {currentFrame + 1}/{imageFiles.Count}" +
                $"  [{Path.GetFileName(imageFiles[currentFrame])}]";
        }


        private void CreatePlaybackFolder()
        {
            string sourceFolder =
                @"C:\Anime\TestImages\Source";

            string outputFolder =
                @"C:\Anime\TestImages\Output";

            string playbackFolder =
                @"C:\Anime\TestImages\Playback";

            Directory.CreateDirectory(
                playbackFolder);

            foreach (string file in
                Directory.GetFiles(
                    playbackFolder,
                    "*.png"))
            {
                File.Delete(file);
            }

            int frameNo = 1;

            string[] sourceFiles =
                Directory.GetFiles(
                    sourceFolder,
                    "*_001.png");

            Array.Sort(sourceFiles);

            for (int i = 0; i < sourceFiles.Length - 1; i++)
            {
                string sourceName =
                    Path.GetFileNameWithoutExtension(
                        sourceFiles[i]);

                string frameName =
                    frameNo.ToString("D4")
                    + ".png";

                File.Copy(
                    sourceFiles[i],
                    Path.Combine(
                        playbackFolder,
                        frameName),
                    true);

                frameNo++;

                string file025 =
                    Path.Combine(
                        outputFolder,
                        sourceName.Replace(
                            "_001",
                            "_025")
                        + ".png");

                string file050 =
                    Path.Combine(
                        outputFolder,
                        sourceName.Replace(
                            "_001",
                            "_050")
                        + ".png");

                string file075 =
                    Path.Combine(
                        outputFolder,
                        sourceName.Replace(
                            "_001",
                            "_075")
                        + ".png");

                File.Copy(
                    file025,
                    Path.Combine(
                        playbackFolder,
                        frameNo.ToString("D4")
                        + ".png"),
                    true);

                frameNo++;

                File.Copy(
                    file050,
                    Path.Combine(
                        playbackFolder,
                        frameNo.ToString("D4")
                        + ".png"),
                    true);

                frameNo++;

                File.Copy(
                    file075,
                    Path.Combine(
                        playbackFolder,
                        frameNo.ToString("D4")
                        + ".png"),
                    true);

                frameNo++;
            }

            File.Copy(
                sourceFiles[sourceFiles.Length - 1],
                Path.Combine(
                    playbackFolder,
                    frameNo.ToString("D4")
                    + ".png"),
                true);
        }

    }


}
