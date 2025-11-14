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
    public partial class frmemtiyaz1 : Form
    {
        WMPLib.WindowsMediaPlayer Mymusic = new WMPLib.WindowsMediaPlayer();

        public frmemtiyaz1()
        {
            InitializeComponent();
            Mymusic.URL = "musicback.mp3";
        }
        public string levelmark { get; set; }
        public int checkmark { get; set; }
        public string namemark { get; set; }
        public int starmark { get; set; }
        private void frmemtiyaz1_Load(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            if (checkmark == 1)
                pictureBox1.Image = Properties.Resources.girl;
            else if (checkmark == 2)
                pictureBox1.Image = Properties.Resources.boy;
            label1.Text = namemark;
            label2.Text = starmark.ToString();
            if (levelmark == "frmlvl3")
                pictureBox3.Visible = false;
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            this.Hide();
            if (levelmark == "frmlvl1")
            {
                frmlvl2 lvl2 = new frmlvl2();
                lvl2.check2 = checkmark;
                lvl2.namelvl2 = namemark;
                lvl2.ShowDialog();
            }
            if (levelmark == "frmlvl2")
            {
                frmlvl3 lvl2 = new frmlvl3();
                lvl2.check3 = checkmark;
                lvl2.namelvl3 = namemark;
                lvl2.ShowDialog();
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            this.Hide();
            if (levelmark == "frmlvl1")
            {
                frmlvl1 lvl1 = new frmlvl1();
                lvl1.check = checkmark;
                lvl1.namelvl1 = namemark;
                lvl1.ShowDialog();
            }
            if (levelmark == "frmlvl2")
            {
                frmlvl2 lvl1 = new frmlvl2();
                lvl1.check2 = checkmark;
                lvl1.namelvl2 = namemark;
                lvl1.ShowDialog();
            }
            if (levelmark == "frmlvl3")
            {
                frmlvl3 lvl1 = new frmlvl3();
                lvl1.check3 = checkmark;
                lvl1.namelvl3 = namemark;
                lvl1.ShowDialog();
            }
        }

        private void pictureBox4_Click(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            frmstart start = new frmstart();
            this.Hide();

            start.ShowDialog();
        }
    }
}
