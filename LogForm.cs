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
    public partial class LogForm : Form
    {
        public LogForm()
        {
            InitializeComponent();

            this.Text =
                "BetweenConCon Log Viewer";
        }

        public void AddLog(
            string text)
        {
            txtLog.AppendText(
                text + Environment.NewLine);
        }

        public void ClearLog()
        {
            txtLog.Clear();
        }

        public string GetLogText()
        {
            return txtLog.Text;
        }
                
    }
}
