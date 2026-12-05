using OpenCvSharp;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.IO;
using System.Reflection;

namespace BetweenConCon_ver_0_8_0_Alpha
{
    public partial class Form1 : Form
    {
        private DiffForm? diffForm;

        private List<string> diffFiles =
            new List<string>();

        private int currentFPS = 10;

        private string currentViewFolder = "";
        private DiffForm? diffViewer;

        private int prevUpperX = 0;
        private int prevUpperY = 0;

        private int prevMiddleX = 0;
        private int prevMiddleY = 0;

        private int prevLowerX = 0;
        private int prevLowerY = 0;
        private bool firstFrame = true;

        private int currentMotionFrame = 1;

        // Tests
        private void btnOpenCVTest_Click(object sender,EventArgs e)
        {
            Mat img1 =
                Cv2.ImRead(
                @"C:\Anime\TestImages\Source\W01_001.png");

            Mat img2 =
                Cv2.ImRead(
                @"C:\Anime\TestImages\Source\W02_001.png");

            Mat gray1 =
                new Mat();

            Mat gray2 =
                new Mat();

            Cv2.CvtColor(
                img1,
                gray1,
                ColorConversionCodes.BGR2GRAY);

            Cv2.CvtColor(
                img2,
                gray2,
                ColorConversionCodes.BGR2GRAY);

            Mat diff =
                new Mat();

            Cv2.Absdiff(
                gray1,
                gray2,
                diff);

            Mat amplified =
                new Mat();

            diff.ConvertTo(
                amplified,
                MatType.CV_8U,
                10.0);

            string openCvFolder =
                @"C:\Anime\TestImages\OpenCV_Output";
            string outputFile =
                Path.Combine(openCvFolder, "OpenCV_Diff.png");

            Cv2.ImWrite(
                outputFile,
                amplified);

                MessageBox.Show(
                "OpenCV_Diff.png generated.");
        }
        // Tests2
        private void btnOpticalFlowTest_Click(object sender, EventArgs e)
        {
            Mat img1 =
                Cv2.ImRead(
                @"C:\Anime\TestImages\Source\W02_001.png",
                ImreadModes.Grayscale);

            Mat img2 =
                Cv2.ImRead(
                @"C:\Anime\TestImages\Source\W03_001.png",
                ImreadModes.Grayscale);

            Mat flow =
                new Mat();

            Cv2.CalcOpticalFlowFarneback(
                img1,
                img2,
                flow,
                0.5,
                3,
                15,
                3,
                5,
                1.2,
                0);

            Mat flowView =
                new Mat();

            Cv2.CvtColor(
                img1,
                flowView,
                ColorConversionCodes.GRAY2BGR);

            for (int y = 0;
                y < flow.Rows;
                y += 20)
            {
                for (int x = 0;
                     x < flow.Cols;
                     x += 20)
                {
                    Vec2f vec =
                        flow.At<Vec2f>(
                            y,
                            x);

                    OpenCvSharp.Point p1 =
                        new OpenCvSharp.Point(
                                x,
                                y);

                    OpenCvSharp.Point p2 =
                        new OpenCvSharp.Point(
                            (int)(x + vec.Item0 * 10),
                            (int)(y + vec.Item1 * 10));
                    Cv2.ArrowedLine(
                        flowView,
                        p1,
                        p2,
                        Scalar.Red,
                        1);
                }
            }

            string openCvFolder =
                @"C:\Anime\TestImages\OpenCV_Output";

            Directory.CreateDirectory(openCvFolder);

            string outputPath =
                Path.Combine(openCvFolder,"FlowField.png");
                        

            Cv2.ImWrite(
                outputPath,
                flowView);

            MessageBox.Show(
                "FlowField.png generated.");


            var upper =
                GetAverageFlowAroundPoint(
                    flow,
                    211,
                    253,
                    30);

            var middle =
                GetAverageFlowAroundPoint(
                    flow,
                    239,
                    581,
                    30);

            var lower =
                GetAverageFlowAroundPoint(
                    flow,
                    228,
                    880,
                    30);

            double upperLength =
                Math.Sqrt(
                    upper.dx * upper.dx +
                    upper.dy * upper.dy);

            double middleLength =
                Math.Sqrt(
                    middle.dx * middle.dx +
                    middle.dy * middle.dy);

            double lowerLength =
                Math.Sqrt(
                    lower.dx * lower.dx +
                    lower.dy * lower.dy);

            

            MessageBox.Show(

                $"Upper\n" +
                $"dx={upper.dx:F2}\n" +
                $"dy={upper.dy:F2}\n\n" +

                $"Middle\n" +
                $"dx={middle.dx:F2}\n" +
                $"dy={middle.dy:F2}\n\n" +

                $"Lower\n" +
                $"dx={lower.dx:F2}\n" +
                $"dy={lower.dy:F2}");




            // OpenCVFlow.csv Output Initialize
            double upperAngle =
                 Math.Atan2(
                    upper.dy,
                    upper.dx)
                * 180.0
                / Math.PI;

            double middleAngle =
                Math.Atan2(
                    middle.dy,
                    middle.dx)
                * 180.0
                / Math.PI;

            double lowerAngle =
                Math.Atan2(
                    lower.dy,
                    lower.dx)
                * 180.0
                / Math.PI;

            string upperDirection =
                GetFlowDirection(
                    upper.dx,
                    upper.dy);

            string middleDirection =
                GetFlowDirection(
                    middle.dx,
                    middle.dy);

            string lowerDirection =
                GetFlowDirection(
                    lower.dx,
                    lower.dy);

            List<string> openCvFlowLines =
                new List<string>();

            openCvFlowLines.Add(
                "Frame,Part,FlowDx,FlowDy,Direction,Angle,Length");

            openCvFlowLines.Add(
                $"5,Upper," +
                $"{upper.dx:F2}," +
                $"{upper.dy:F2}," +
                $"{upperDirection}," +
                $"{upperAngle:F1}," +
                $"{upperLength:F1}");

            openCvFlowLines.Add(
                $"5,Middle," +
                $"{middle.dx:F2}," +
                $"{middle.dy:F2}," +
                $"{middleDirection}," +
                $"{middleAngle:F1}," +
                $"{middleLength:F1}");

            openCvFlowLines.Add(
                $"5,Lower," +
                $"{lower.dx:F2}," +
                $"{lower.dy:F2}," +
                $"{lowerDirection}," +
                $"{lowerAngle:F1}," +
                $"{lowerLength:F1}");

            File.WriteAllLines(
                Path.Combine(
                    openCvFolder,
                    "OpenCVFlow.csv"),
                openCvFlowLines);

            MessageBox.Show(
                "OpenCVFlow.csv generated.");


        }


        // Function 2
        private (float dx, float dy)
            GetAverageFlowAroundPoint(
            Mat flow,
            int centerX,
            int centerY,
            int radius)
        {
            float sumDx = 0;
            float sumDy = 0;

            int count = 0;

            int startX =
                Math.Max(0,
                    centerX - radius);

            int endX =
                Math.Min(
                    flow.Cols - 1,
                    centerX + radius);

            int startY =
                Math.Max(0,
                    centerY - radius);

            int endY =
                Math.Min(
                    flow.Rows - 1,
                    centerY + radius);
            for (int y = startY;
                     y <= endY;
                     y++)
            {
                for (int x = startX;
                     x <= endX;
                     x++)
                {
                    Vec2f vec =
                        flow.At<Vec2f>(
                            y,
                            x);

                    double length =
                        Math.Sqrt(
                            vec.Item0 * vec.Item0 +
                            vec.Item1 * vec.Item1);

                    if (length < 1.0)
                        continue;

                    sumDx += vec.Item0;
                    sumDy += vec.Item1;

                    count++;
                }
            }
            if (count == 0)
            {
                return (0, 0);
            }

            return (
                sumDx / count,
                sumDy / count);
        }

        // OpenCV float
        private string GetFlowDirection(float dx, float dy)
        {
            if (Math.Abs(dx) < 0.01 &&
                Math.Abs(dy) < 0.01)
                return "Stop";

            if (dx > 0 && dy < 0)
                return "UR";

            if (dx > 0 && dy > 0)
                return "DR";

            if (dx < 0 && dy < 0)
                return "UL";

            if (dx < 0 && dy > 0)
                return "DL";

            if (dx > 0)
                return "R";

            if (dx < 0)
                return "L";

            if (dy > 0)
                return "D";

            return "U";
        }


        private void btnCompareMotionCSV_Click(object reader, EventArgs e)
        {
            string motionFile =
                @"C:\Anime\TestImages\Motion_Output\MotionVector.csv";

            string openCvFile =
                @"C:\Anime\TestImages\OpenCV_Output\OpenCVFlow.csv";

            if (!File.Exists(motionFile))
            {
                MessageBox.Show(
                    "MotionVector.csv not found.");

                return;
            }

            if (!File.Exists(openCvFile))
            {
                MessageBox.Show(
                    "OpenCVFlow.csv not found.");

                return;
            }

            string[] motionLines =
                File.ReadAllLines(
                    motionFile);

            string[] openCvLines =
                File.ReadAllLines(
                    openCvFile);

            List<string> compareLines =
                new List<string>();

            compareLines.Add(
                "Frame,Part," +
                "MotionDirection," +
                "OpenCVDirection," +
                "MotionLength," +
                "OpenCVLength");

            foreach (string motionLine in motionLines.Skip(1))
            {
                string[] motionCols =
                    motionLine.Split(',');

                string frame =
                    motionCols[0];

                string part =
                    motionCols[1];

                string motionDirection =
                    motionCols[6];

                string motionLength =
                    motionCols[8];

                foreach (string cvLine in openCvLines.Skip(1))
                {
                    string[] cvCols =
                        cvLine.Split(',');

                    if (cvCols[0] == frame &&
                        cvCols[1] == part)
                    {
                        string cvDirection =
                            cvCols[4];

                        string cvLength =
                            cvCols[6];

                        compareLines.Add(
                            $"{frame}," +
                            $"{part}," +
                            $"{motionDirection}," +
                            $"{cvDirection}," +
                            $"{motionLength}," +
                            $"{cvLength}");

                        break;
                    }
                }
            }

            string compareFile =
                @"C:\Anime\TestImages\OpenCV_Output\CompareMotion.csv";

            File.WriteAllLines(
                compareFile,
                compareLines);

            MessageBox.Show(
                "CompareMotion.csv generated.");
        }

        // Remap Function
        private Mat CreateWarpImage(
            Mat source,
            Mat flow,
            double ratio)
        {
            Mat mapX =
                new Mat(
                    source.Rows,
                    source.Cols,
                    MatType.CV_32FC1);

            Mat mapY =
                new Mat(
                    source.Rows,
                    source.Cols,
                    MatType.CV_32FC1);

            for (int y = 0;
                 y < source.Rows;
                 y++)
            {
                for (int x = 0;
                     x < source.Cols;
                     x++)
                {
                    Vec2f vec =
                        flow.At<Vec2f>(
                            y,
                            x);

                    mapX.Set(
                        y,
                        x,
                        (float)(x - vec.Item0 * ratio));

                    mapY.Set(
                        y,
                        x,
                        (float)(y - vec.Item1 * ratio));
                }
            }

            Mat warped =
                new Mat();

            Cv2.Remap(
                source,
                warped,
                mapX,
                mapY,
                InterpolationFlags.Linear);

            return warped;
        }

        private void btnGenerateInbetween_Click(object reader, EventArgs e)
        {
            Mat img1 =
                    Cv2.ImRead(
                    @"C:\Anime\TestImages\Source\W01_001.png",
                    ImreadModes.Unchanged);

            Mat img2 =
                Cv2.ImRead(
                @"C:\Anime\TestImages\Source\W02_001.png",
                ImreadModes.Unchanged);

            Mat gray1 =
                    new Mat();

            // Grey Scale Conversion
            Mat gray2 =
                new Mat();

            Cv2.CvtColor(
                img1,
                gray1,
                ColorConversionCodes.BGR2GRAY);

            Cv2.CvtColor(
                img2,
                gray2,
                ColorConversionCodes.BGR2GRAY);

            // Optical Flow Calculation
            Mat flow =
                    new Mat();

            Cv2.CalcOpticalFlowFarneback(
                gray1,
                gray2,
                flow,
                0.5,
                3,
                15,
                3,
                5,
                1.2,
                0);

            // Warped Image Generation
            Mat mapX =
                    new Mat(
                        img1.Rows,
                        img1.Cols,
                        MatType.CV_32FC1);

            Mat mapY =
                new Mat(
                    img1.Rows,
                    img1.Cols,
                    MatType.CV_32FC1);

            // Half Flow Calculation
            for (int y = 0;
                     y < img1.Rows;
                     y++)
            {
                for (int x = 0;
                     x < img1.Cols;
                     x++)
                {
                    Vec2f vec =
                        flow.At<Vec2f>(
                            y,
                            x);

                    mapX.Set(
                        y,
                        x,
                        (float)(x - vec.Item0 * 0.5));

                    mapY.Set(
                        y,
                        x,
                        (float)(y - vec.Item1 * 0.5));
                }
            }

            // Remap 25% Image Generation
            Mat warpA25 =
                CreateWarpImage(
                    img1,
                    flow,
                    0.25);

            Mat warpB25 =
                CreateWarpImage(
                    img2,
                    flow,
                    -0.75);

            Mat blend25 =
                new Mat();

            Cv2.AddWeighted(
                warpA25,
                0.75,
                warpB25,
                0.25,
                0,
                blend25);


            // Remap 50% Image Generation
            Mat warpA50 =
                CreateWarpImage(
                    img1,
                    flow,
                    0.50);

            Mat warpB50 =
                CreateWarpImage(
                    img2,
                    flow,
                    -0.50);

            Mat blend50 =
                new Mat();

            Cv2.AddWeighted(
                warpA50,
                0.50,
                warpB50,
                0.50,
                0,
                blend50);

            // Remap 75% Image Generation
            Mat warpA75 =
                CreateWarpImage(
                    img1,
                    flow,
                    0.75);

            Mat warpB75 =
                CreateWarpImage(
                    img2,
                    flow,
                    -0.25);

            Mat blend75 =
                new Mat();

            Cv2.AddWeighted(
                warpA75,
                0.25,
                warpB75,
                0.75,
                0,
                blend75);



            // Distination for Saving
            string inbetweenFolder =
                    @"C:\Anime\TestImages\Inbetween_Output";

            Directory.CreateDirectory(
                inbetweenFolder);

            // White Background Generation
            //Mat whiteBackground =
            //    new Mat(
            //        warped.Size(),
            //        MatType.CV_8UC3,
            //        Scalar.White);

            // Saved
            string outputFile =
                    Path.Combine(
                        inbetweenFolder,
                        "W02_050_OpenCV.png");
            // Test PNGs
            Cv2.ImWrite(
                @"C:\Anime\TestImages\Inbetween_Output\Test_Source.png",
                img1);
            //Cv2.ImWrite(
            //    @"C:\Anime\TestImages\Inbetween_Output\Test_Warp.png",
            //    warped);

            // Final Output
            Cv2.ImWrite(
                Path.Combine(
                    inbetweenFolder,
                    "W02_025_OpenCV.png"),
                blend25);

            Cv2.ImWrite(
                Path.Combine(
                    inbetweenFolder,
                    "W02_050_OpenCV.png"),
                blend50);

            Cv2.ImWrite(
                Path.Combine(
                    inbetweenFolder,
                    "W02_075_OpenCV.png"),
                blend75);

            MessageBox.Show(
                "OpenCV Inbetween 3 Frames Generated.");

        }

        //

        public void ConnectDiffViewer(DiffForm diff)
        {
            diffViewer = diff;
        }

        public Form1()
        {
            InitializeComponent();

            this.Text = "BetweenConCon_v0.8.0 Alpha";

            this.Width = 1280;
            this.Height = 480;
            
            timer1.Tick += timer1_Tick;

    

        }
        public void GenerateSequence()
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

            // MotionVecotor.csv Output Initialize
            MotionVectorLines.Clear();
            MotionVectorLines.Add(
                "Frame,Part,X,Y,DeltaX,DeltaY,Direction,Angle,Length,MaxDiff");

            CreateDiffOutput();

            MessageBox.Show(
                $"{generatedCount} Created");
        }

        public void SetFrame(int frame)
        {
            currentFrame = frame;

            ShowFrame();
        }

        public void SetFPS(int fps)
        {
            currentFPS = fps;

            timer1.Interval =
                1000 / fps;
        }

        public int CurrentFPS
        {
            get
            {
                return currentFPS;
            }
        }

        public int CurrentFrame
        {
            get
            {
                return currentFrame;
            }
        }


        public int TotalFrames
        {
            get
            {
                return imageFiles.Count;
            }
        }

        public string CurrentFileName
        {
            get
            {
                if (imageFiles.Count == 0)
                    return "";

                return Path.GetFileName(
                    imageFiles[currentFrame]);
            }
        }

        private Bitmap CreateBlendImage(Bitmap bmp1, Bitmap bmp2, double ratio)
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

            ShowFrame();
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

        private void trkFrame_Scroll(object sender, EventArgs e)
        {
            if (imageFiles.Count == 0)
                return;

            currentFrame = trkFrame.Value;

            ShowFrame();
        }

        public void ShowFrame()
        {
            if (imageFiles.Count == 0)
                return;

            pictureBox1.Image =
                new Bitmap(
                    imageFiles[currentFrame]);

            lblFrame.Text =
                $"Frame : {currentFrame + 1}/{imageFiles.Count}"
                + $" [{Path.GetFileName(imageFiles[currentFrame])}]";

            this.Text =
                $"Normal Viewer"
              + $"  Frame:  {currentFrame + 1}/{imageFiles.Count}"
              + $" << FPS:{currentFPS}>"
              + $" [{Path.GetFileName(imageFiles[currentFrame])}]";

            lblFrame.Text =
                $"{currentFrame + 1}/{imageFiles.Count}"
              + $" [{Path.GetFileName(imageFiles[currentFrame])}]";

            if (diffForm != null &&
                !diffForm.IsDisposed)
            {
                if (currentFrame <
                    diffFiles.Count)
                {
                    diffForm.ShowImage(
                        diffFiles[currentFrame]);
                }
            }

            if (diffViewer != null &&
                !diffViewer.IsDisposed)
            {
                if (currentFrame <
                    diffFiles.Count)
                {
                    diffViewer.ShowImage(
                        diffFiles[currentFrame]);
                }
            }
        }


        public void ShowImage(string fileName)
        {
            if (pictureBox1.Image != null)
            {
                Image oldImage =
                    pictureBox1.Image;

                pictureBox1.Image = null;

                oldImage.Dispose();
            }

            using Image tmp =
                Image.FromFile(fileName);

            pictureBox1.Image =
                new Bitmap(tmp);
        }

        

        private string GetDirection(int dx,int dy)
        {
            if (dx == 0 && dy == 0)
                return "Stop";

            if (dx > 0 && dy < 0)
                return "UR";

            if (dx > 0 && dy > 0)
                return "DR";

            if (dx < 0 && dy < 0)
                return "UL";

            if (dx < 0 && dy > 0)
                return "DL";

            if (dx > 0)
                return "R";

            if (dx < 0)
                return "L";

            if (dy > 0)
                return "D";

            if (dy < 0)
                return "U";

            return "?";
        }

        private Bitmap CreateDifferenceImage(Bitmap bmp1, Bitmap bmp2)
        {
            long upperSumX = 0;
            long upperSumY = 0;
            int upperCount = 0;

            long middleSumX = 0;
            long middleSumY = 0;
            int middleCount = 0;

            long lowerSumX = 0;
            long lowerSumY = 0;
            int lowerCount = 0;

          //  int count = 0;
            int maxDiff = 0;

            Bitmap result =
                new Bitmap(
                    bmp1.Width,
                    bmp1.Height);

            for (int y = 0; y < bmp1.Height; y++)
            {
                for (int x = 0; x < bmp1.Width; x++)
                {
                    Color c1 = bmp1.GetPixel(x, y);
                    Color c2 = bmp2.GetPixel(x, y);

                    // Difference Calculation -> diff /= 4; ÅY
                    int diff =
                          Math.Abs(c1.A - c2.A)
                        + Math.Abs(c1.R - c2.R)
                        + Math.Abs(c1.G - c2.G)
                        + Math.Abs(c1.B - c2.B);

                    diff /= 4;

                    // Aggregate Diff > 8
                    if (diff > maxDiff)
                    {
                        maxDiff = diff;
                    }

                    if (diff > 8)
                    {
                        int upperLimit =
                            bmp1.Height / 3;

                        int lowerLimit =
                            bmp1.Height * 2 / 3;

                        if (y < upperLimit)
                        {
                            upperSumX += x;
                            upperSumY += y;
                            upperCount++;
                        }
                        else if (y < lowerLimit)
                        {
                            middleSumX += x;
                            middleSumY += y;
                            middleCount++;
                        }
                        else
                        {
                            lowerSumX += x;
                            lowerSumY += y;
                            lowerCount++;
                        }
                    }

                    Color heatColor;

                    if (diff <= 3)
                    {
                        heatColor = Color.White;
                    }
                    else if (diff <= 8)
                    {
                        heatColor = Color.Blue;
                    }
                    else if (diff <= 15)
                    {
                        heatColor = Color.Yellow;
                    }
                    else
                    {
                        heatColor = Color.Red;
                    }

                        result.SetPixel(
                            x,
                            y,
                            heatColor);
                    
                }
            }
            // Three levels in the vertical direction of Gravity Calculation
            int upperX = 0;
            int upperY = 0;

            int middleX = 0;
            int middleY = 0;

            int lowerX = 0;
            int lowerY = 0;


            if (upperCount > 0)
            {
                upperX =
                    (int)(upperSumX / upperCount);

                upperY =
                    (int)(upperSumY / upperCount);
            }

            if (middleCount > 0)
            {
                middleX =
                    (int)(middleSumX / middleCount);
                middleY =
                    (int)(middleSumY / middleCount);
            }

            if (lowerCount > 0)
                {
                lowerX =
                    (int)(lowerSumX / lowerCount);
                lowerY =
                    (int)(lowerSumY / lowerCount);
            }

            // Surveying of coordinates in the direction of movement("delta"Calulatior)
            int deltaUpperX = 0;
            int deltaUpperY = 0;

            int deltaMiddleX = 0;
            int deltaMiddleY = 0;

            int deltaLowerX = 0;
            int deltaLowerY = 0;

            if (!firstFrame)
            {
                deltaUpperX =
                    upperX - prevUpperX;

                deltaUpperY =
                    upperY - prevUpperY;

                deltaMiddleX =
                    middleX - prevMiddleX;

                deltaMiddleY =
                    middleY - prevMiddleY;

                deltaLowerX =
                    lowerX - prevLowerX;

                deltaLowerY =
                    lowerY - prevLowerY;
            }
            firstFrame = false;


            double upperLength =
                Math.Sqrt(
                    deltaUpperX * deltaUpperX +
                    deltaUpperY * deltaUpperY);

            double middleLength =
                Math.Sqrt(
                    deltaMiddleX * deltaMiddleX +
                    deltaMiddleY * deltaMiddleY);

            double lowerLength =
                Math.Sqrt(
                    deltaLowerX * deltaLowerX +
                    deltaLowerY * deltaLowerY);



            double angleUpper = 0.0;

            double angleMiddle = 0.0;

            double angleLower = 0.0;

            if (!firstFrame)
            {
                angleUpper =
                    Math.Atan2(
                        deltaUpperY,
                        deltaUpperX)
                    * 180.0
                    / Math.PI;

                angleMiddle =
                    Math.Atan2(
                        deltaMiddleY,
                        deltaMiddleX)
                    * 180.0
                    / Math.PI;

                angleLower =
                    Math.Atan2(
                        deltaLowerY,
                        deltaLowerX)
                    * 180.0
                    / Math.PI;
            }

            // Direction Calculation
            string upperDir =
                GetDirection(
                    deltaUpperX,
                    deltaUpperY);

            string middleDir =
                GetDirection(
                    deltaMiddleX,
                    deltaMiddleY);

            string lowerDir =
                GetDirection(
                    deltaLowerX,
                    deltaLowerY);

            // Activ part
            string activePart ="Upper";

            double activeLength =
                upperLength;

            if (middleLength > activeLength)
            {
                activePart = "Middle";
                activeLength = middleLength;
            }

            if (lowerLength > activeLength)
            {
                activePart = "Lower";
                activeLength = lowerLength;
            }

            // Angle Calculation
           double upperAngle =
                Math.Atan2(
                    deltaUpperY,
                    deltaUpperX) * 180 / Math.PI;

            double middleAngle =
                Math.Atan2(
                    deltaMiddleY,
                    deltaMiddleX) * 180 / Math.PI;
            
            double lowerAngle =
                Math.Atan2(
                    deltaLowerY,
                    deltaLowerX) * 180 / Math.PI;

            // Graphics "+" mark
            using (Graphics g = Graphics.FromImage(result))
            {                
                if (prevUpperX != 0)
                {
                    using (Pen upperPen =
                           new Pen(Color.Cyan, 2))

                    {
                        int upperEndX =
                            upperX - deltaUpperX / 4;

                        int upperEndY =
                            upperY - deltaUpperY / 4;

                        upperPen.EndCap =
                            LineCap.ArrowAnchor;

                        g.DrawLine(
                            upperPen,
                            prevUpperX,
                            prevUpperY,
                            upperEndX,
                            upperEndY);
                    }
                }

                g.DrawLine(
                    Pens.Blue,
                    upperX - 10,
                    upperY,
                    upperX + 10,
                    upperY);

                g.DrawLine(
                    Pens.Blue,
                    upperX,
                    upperY -10,
                    upperX,
                    upperY + 10);

                if (prevMiddleX != 0)
                {
                    using (Pen middlePen =
                           new Pen(Color.Lime, 2))
                    {
                        int middleEndX =
                            middleX - deltaMiddleX / 4;

                        int middleEndY =
                            middleY - deltaMiddleY / 4;

                        middlePen.EndCap =
                            LineCap.ArrowAnchor;

                        g.DrawLine(
                            middlePen,
                            prevMiddleX,
                            prevMiddleY,
                            middleEndX,
                            middleEndY);
                    }
                }

                g.DrawLine(
                    Pens.Green,
                    middleX - 10,
                    middleY,
                    middleX + 10,
                    middleY);

                g.DrawLine(
                    Pens.Green,
                    middleX,
                    middleY - 10,
                    middleX,
                    middleY + 10);

                if (prevLowerX != 0)
                {
                    using (Pen lowerPen =
                           new Pen(Color.Magenta, 2))
                    {
                        int lowerEndX =
                            lowerX - deltaLowerX / 4;

                        int lowerEndY =
                            lowerY - deltaLowerY / 4;

                        lowerPen.EndCap =
                            LineCap.ArrowAnchor;

                        g.DrawLine(
                            lowerPen,
                            prevLowerX,
                            prevLowerY,
                            lowerEndX,
                            lowerEndY);
                    }
                }

                g.DrawLine(
                    Pens.Red,
                    lowerX - 10,
                    lowerY,
                    lowerX + 10,
                    lowerY);

                g.DrawLine(
                    Pens.Red,
                    lowerX,
                    lowerY - 10,
                    lowerX,
                    lowerY + 10);

            }

                // Outbut rogs
                System.Diagnostics.Debug.WriteLine(
                $"Upper=({upperX},{upperY}) " +
                $"É¢({deltaUpperX},{deltaUpperY}) " +
                $"{upperDir} " +
                $"angle={angleUpper:F1} " +
                $"L={upperLength:F1}  " +

                $"Middle=({middleX},{middleY}) " +
                $"É¢({deltaMiddleX},{deltaMiddleY}) " +
                $"{middleDir} " +
                $"angle={angleMiddle:F1} " +
                $"L={middleLength:F1}  " +

                $"Lower=({lowerX},{lowerY}) " +
                $"É¢({deltaLowerX},{deltaLowerY}) " +
                $"{lowerDir} " +
                $"angle={angleLower:F1} " +
                $"L={lowerLength:F1}  " +

                $"Active={activePart} " +
                $"MaxDiff={maxDiff}");

            string logLine =
                $"Upper=({upperX},{upperY}) " +
                $"É¢({deltaUpperX},{deltaUpperY}) " +
                $"{upperDir} " +
                $"angle={angleUpper:F1} " +
                $"L={upperLength:F1}  " +

                $"Middle=({middleX},{middleY}) " +
                $"É¢({deltaMiddleX},{deltaMiddleY}) " +
                $"{middleDir} " +
                $"angle={angleMiddle:F1} " +
                $"L={middleLength:F1}  " +

                $"Lower=({lowerX},{lowerY}) " +
                $"É¢({deltaLowerX},{deltaLowerY}) " +
                $"{lowerDir} " +
                $"angle={angleLower:F1} " +
                $"L={lowerLength:F1}  " +

                $"Active={activePart} " +
                $"MaxDiff={maxDiff}";

            DiffLogLines.Add(logLine);

            prevUpperX = upperX;
            prevUpperY = upperY;

            prevMiddleX = middleX;
            prevMiddleY = middleY;

            prevLowerX = lowerX;
            prevLowerY = lowerY;

            MotionVectorLines.Add(
                $"{currentMotionFrame}," +
                $"Upper," +
                $"{upperX}," +
                $"{upperY}," +
                $"{deltaUpperX}," +
                $"{deltaUpperY}," +
                $"{upperDir}," +
                $"{angleUpper:F1}," +
                $"{upperLength:F1}," +
                $"{maxDiff}");

            MotionVectorLines.Add(
                $"{currentMotionFrame}," +
                $"Middle," +
                $"{middleX}," +
                $"{middleY}," +
                $"{deltaMiddleX}," +
                $"{deltaMiddleY}," +
                $"{middleDir}," +
                $"{angleMiddle:F1}," +
                $"{middleLength:F1}," +
                $"{maxDiff}");

            MotionVectorLines.Add(
                $"{currentMotionFrame}," +
                $"Lower," +
                $"{lowerX}," +
                $"{lowerY}," +
                $"{deltaLowerX}," +
                $"{deltaLowerY}," +
                $"{lowerDir}," +
                $"{angleLower:F1}," +
                $"{lowerLength:F1}," +
                $"{maxDiff}");

            currentMotionFrame++;

            return result;
            
        }

        // Of Logs Exists only in MEMORY
        public List<string> DiffLogLines =
                new List<string>();

        // MotionVector.csv Output Exists only in MEMORY
        public List<string> MotionVectorLines =
                new List<string>();


        private void CreateDiffOutput()
        {
            string playbackFolder =
                @"C:\Anime\TestImages\Playback";

            string diffFolder =
                @"C:\Anime\TestImages\Diff_Output";

            currentMotionFrame = 1;

            Directory.CreateDirectory(
                diffFolder);

            foreach (string file in
                Directory.GetFiles(
                    diffFolder,
                    "*.png"))
            {
                File.Delete(file);
            }

            string[] playbackFiles =
                Directory.GetFiles(
                    playbackFolder,
                    "*.png");

            Array.Sort(playbackFiles);

            int diffNo = 1;

            for (int i = 0;
                 i < playbackFiles.Length - 1;
                 i++)
            {
                using Bitmap bmp1 =
                    new Bitmap(
                        playbackFiles[i]);

                using Bitmap bmp2 =
                    new Bitmap(
                        playbackFiles[i + 1]);

                Bitmap diffImage =
                    CreateDifferenceImage(
                        bmp1,
                        bmp2);

                string outputFile =
                    Path.Combine(
                        diffFolder,
                        diffNo.ToString("D4")
                        + ".png");

                diffImage.Save(outputFile);

                diffImage.Dispose();

                diffNo++;
            }
        }



        private void Form1_Resize(object sender,EventArgs e)
        {
            if (diffForm != null &&
                !diffForm.IsDisposed)
            {
                diffForm.Size =
                    this.Size;
            }
        }

        public void LoadSequence()
        {
            string diffFolder =
                @"C:\Anime\TestImages\Diff_Output";

            currentViewFolder =
                @"C:\Anime\TestImages\Playback";


            imageFiles =
                Directory.GetFiles(
                    currentViewFolder,
                    "*.png")
                .OrderBy(f => f)
                .ToList();

            diffFiles =
                Directory.GetFiles(
                    diffFolder,
                    "*.png")
                .OrderBy(f => f)
                .ToList();

            currentFrame = 0;

            if (imageFiles.Count > 0)
            {
                pictureBox1.Image =
                    new Bitmap(imageFiles[0]);

                // MessageBox.Show(
                //     "ç≈èâÇÃâÊëúÇï\é¶ÇµÇ‹ÇµÇΩ");
            }


            lblFrame.Text =
                $"Frame : 1 / {imageFiles.Count}";

            lblFPS.Text =
                $"FPS : {cmbFPS.Text}";

            trkFrame.Minimum = 0;
            trkFrame.Maximum = imageFiles.Count - 1;
            trkFrame.Value = 0;
            trkFrame.SmallChange = 1;
            trkFrame.LargeChange = 1;

            MessageBox.Show(
                $"Playback:{imageFiles.Count}\n" +
                $"Diff:{diffFiles.Count}");

            //MessageBox.Show(
            //    $"{imageFiles.Count}ñáÉçÅ[Éh");

        }

        public void StartPlayback()
        {
            timer1.Start();
        }

        public void StopPlayback()
        {
            timer1.Stop();

            trkFrame.Focus();
        }

    }


}
