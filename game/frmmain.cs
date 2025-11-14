using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace game
{
    public partial class frmmain : Form
    {
        WMPLib.WindowsMediaPlayer Mymusic = new WMPLib.WindowsMediaPlayer();
        public frmmain()
        {
            InitializeComponent();
            Mymusic.URL = "musicback.mp3";
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            this.Hide();
            frmstart lvl1 = new frmstart();
            lvl1.ShowDialog();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void frmmain_Load(object sender, EventArgs e)
        {
            InputLanguage.CurrentInputLanguage =
       InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));
            Mymusic.controls.play();
        }
    }
}
