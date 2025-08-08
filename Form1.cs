using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace htmlpack
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        private void datashow_Click(object sender, EventArgs e)
        {
            string adress = "https://www.youtube.com/";
           WebRequest html = HttpWebRequest.Create(adress);
            WebResponse res;
            res = html.GetResponse();
            StreamReader sr = new StreamReader(res.GetResponseStream(), Encoding.UTF8);
            string htmlContent = sr.ReadToEnd();
            int start = htmlContent.IndexOf("<title>") + "<title>".Length;
            int end = htmlContent.Substring(start).IndexOf("</title>");
            string title = htmlContent.Substring(start, end);
            MessageBox.Show(title, "Title of the page", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
