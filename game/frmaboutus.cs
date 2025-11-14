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
    public partial class frmaboutus : Form
    {     
        WMPLib.WindowsMediaPlayer Mymusic = new WMPLib.WindowsMediaPlayer();

        public frmaboutus()
        {
            InitializeComponent();
                        Mymusic.URL = "musicback.mp3";
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Mymusic.controls.stop();
            this.Hide();
            frmmain  frmstart_1 = new frmmain();
            frmstart_1.ShowDialog();
        }

        private void frmaboutus_Load(object sender, EventArgs e)
        {
            Mymusic.controls.play();
        }
    }
}
