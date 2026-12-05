namespace BetweenConCon_ver_0_8_0_Alpha
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            Form1 viewer = new Form1();

            DiffForm diff = new DiffForm();

            viewer.Show();

           // Lunch startup Difference window view OFF
           // diff.Show();

            ControlForm ctrl = new ControlForm();

            ctrl.ConnectViewers(viewer,diff);

            viewer.ConnectDiffViewer(diff);

            Application.Run(ctrl);

            viewer.Left = 50;
            viewer.Top = 50;

            diff.Left =
                viewer.Right + 10;

            diff.Top =
                viewer.Top;

            ctrl.Left = +2;

            ctrl.Top =
                viewer.Top;
        }
    }

    }