using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WMPLib;
namespace game
{
    public partial class frmchooselvl : Form
    {
        WMPLib.WindowsMediaPlayer Mymusic = new WMPLib.WindowsMediaPlayer();
        public frmchooselvl()
        {
            InitializeComponent();
            Mymusic.URL = "musicback.mp3";
        }
        public int m { get; set; }
        public string namechose { get; set; }
        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            this.Hide();
            frmstart frmstart = new frmstart();
            frmstart.ShowDialog();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            this.Hide();
            frmlvl1 frmlvl1_1 = new frmlvl1();
            frmlvl1_1.check = m;
            frmlvl1_1.namelvl1 = namechose;
            frmlvl1_1.ShowDialog();
        }
        bool music = false;
        private void pbxsound_Click(object sender, EventArgs e)
        {
            if (music == false)
            {
                Mymusic.controls.play();
                music = true;
                pbxsound.Image = Properties.Resources.seda;
            }
            else
            {
                Mymusic.controls.pause();
                music = false;
                pbxsound.Image = Properties.Resources.biseda;
            }
        }

    }
}
