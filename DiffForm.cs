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
    public partial class DiffForm : Form
    {

        public DiffForm()
        {
            InitializeComponent();

            this.Text =
                "BetweenConCon Diff Viewer";
            this.Text = "Diff Viewer [White→Blue→Yellow→Red]";
            this.StartPosition =
                FormStartPosition.Manual;

            this.Width = 300;
            this.Height = 300;

            pictureBoxDiff.Dock =
                DockStyle.Fill;

            pictureBoxDiff.SizeMode =
                PictureBoxSizeMode.Zoom;
        }

        public void ShowImage(
            string fileName)
        {
            try
            {
                if (pictureBoxDiff.Image != null)
                {
                    Image oldImage =
                        pictureBoxDiff.Image;

                    pictureBoxDiff.Image = null;

                    oldImage.Dispose();
                }

                using Image tmp =
                    Image.FromFile(
                        fileName);

                pictureBoxDiff.Image =
                    new Bitmap(tmp);
            }
            catch
            {
            }
        }
    }
}
