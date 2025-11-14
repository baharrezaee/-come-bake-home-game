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
    public partial class frmhelp : Form
    {
         WMPLib.WindowsMediaPlayer Mymusic = new WMPLib.WindowsMediaPlayer();
        public frmhelp()
        {
            InitializeComponent();
            Mymusic.URL = "musicback.mp3";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            frmhelp2 help = new frmhelp2();
            help.ShowDialog();
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            this.Hide();
            frmstart help = new frmstart();
            help.ShowDialog();
        }

        private void frmhelp_Load(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            Mymusic.controls.play();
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
