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
    public partial class frmstart : Form
    {
        WMPLib.WindowsMediaPlayer Mymusic = new WMPLib.WindowsMediaPlayer();
        public int checkbox;
        public string name;
        public int star = 0;
        public frmstart()
        {
            InitializeComponent();
            Mymusic.URL = "musicback.mp3";
        }
        private void Form3_Load(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            InputLanguage.CurrentInputLanguage =
        InputLanguage.FromCulture(System.Globalization.CultureInfo.CreateSpecificCulture("fa-IR"));
        }
        private void pictureBox3_Click(object sender, EventArgs e)
        {
            if (richTextBox1.Text == "")
            {
                DialogResult a = MessageBox.Show("ایا می خواهید نامی مناسب برای بازیکن خود انتخاب نمایید !!", "SUGESTION", MessageBoxButtons.YesNo, MessageBoxIcon.Information);//change buttns
                if (a == DialogResult.Yes)
                    return;
            }
            if (checkBox1.Checked == false && checkBox2.Checked == false)
            {
                MessageBox.Show("برای ادامه بازی لازم است بازیکن مورد نظر خود را انتخاب نمایید !", "SUGESTION", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            Mymusic.controls.pause();
            name = richTextBox1.Text;
            this.Hide();
            frmchooselvl frmchose = new frmchooselvl();
            frmchose.m = checkbox;
            frmchose.namechose = name;
            frmchose.ShowDialog();
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked == true)
            {
                checkBox1.Checked = false;
                checkbox = 2;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked == true)
            {
                checkbox = 1;
                checkBox2.Checked = false;
            }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            Mymusic.controls.pause();
            this.Hide();
            frmhelp help = new frmhelp();
            help.ShowDialog();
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

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            this.Hide();
            Mymusic.controls.pause();
            frmmain main = new frmmain();
            main.ShowDialog();
        }
    }
}
