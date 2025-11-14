using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Diagnostics;
using System.Windows;
using WMPLib;

namespace game
{
    public partial class frmlvl1 : Form
    {

        WMPLib.WindowsMediaPlayer Mymusic = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer box = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer mofid = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer mozer = new WMPLib.WindowsMediaPlayer();
        public frmlvl1()
        {
            InitializeComponent();
            Mymusic.URL = "musicback.mp3";
            box.URL = "box.mp3";
            mofid.URL = "mofid.mp3";
            mozer.URL = "ops.mp3";
            box.controls.stop();
            mofid.controls.stop();
            mozer.controls.stop();
        }
        public int check { get; set; }
        public string namelvl1 { get; set; }
        public int markstar1 { get; set; }
        public int star = 5;
        public string level;
        Point location, flocation;
        Random rnd = new Random();
        int adad_pic;
        int[] picbx = new int[6];
        int s = 0, m = 0;
        private void frmlvl1_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                t -= 187;
                if (t == 78 && l == 451)
                {
                    if (check == 1)
                        picgirl.Image = Properties.Resources.girlw1;
                    if (check == 2)
                        picgirl.Image = Properties.Resources.boy2;
                    picgirl.Width = 32;
                    picgirl.Height = 85;
                    picgirl.Left = 422;
                    picgirl.Top = 139;
                    tmchangefrm.Start();
                }
                else if (t == -109)
                    picgirl.Location = location;
                else if (picbx[0] == 3 || picbx[1] == 3 || picbx[2] == 3 || picbx[3] == 3 || picbx[4] == 3)
                    if (t == 265 && l == 451)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                    }
                    else picgirl.Top -= 187;
                else picgirl.Top -= 187;
            }
            if (e.KeyCode == Keys.Down)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                t += 187;
                if (t == 639)
                    picgirl.Location = location;
                else if (picbx[0] == 3 || picbx[1] == 3 || picbx[2] == 3 || picbx[3] == 3 || picbx[4] == 3)
                    if (t == 265 && l == 451)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                    }
                    else picgirl.Top += 187;
                else picgirl.Top += 187;
            }
            if (e.KeyCode == Keys.Left)
            {
                location = picgirl.Location;
                int l = picgirl.Left;
                l -= 187;
                if (l == -110)
                    picgirl.Location = location;
                else
                    picgirl.Left -= 187;
            }
            if (e.KeyCode == Keys.Right)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                l += 187;
                if (t == 78 && l == 451)
                {
                    if (check == 1)
                        picgirl.Image = Properties.Resources.girlw1;
                    if (check == 2)
                        picgirl.Image = Properties.Resources.boy2;
                    picgirl.Width = 32;
                    picgirl.Height = 85;
                    picgirl.Left = 422;
                    picgirl.Top = 139;
                    tmchangefrm.Start();
                }
                else if (l == 638)
                    picgirl.Location = location;
                else if (picbx[0] == 3 || picbx[1] == 3 || picbx[2] == 3 || picbx[3] == 3 || picbx[4] == 3)
                    if (t == 265 && l == 451)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                    }
                    else picgirl.Left += 187;
                else picgirl.Left += 187;
            }

            //
            for (int i = 0; i < 5; i++)
            {
                if (picbx[i] == 1)//عکس باکس اولیی
                    if (picgirl.Bounds.IntersectsWith(picbx1.Bounds) == true)
                    {
                        if (picbx1.Visible == true)
                        {
                            mofid.controls.play();
                            picbx1.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 2)//عکس باکس 2
                    if (picgirl.Bounds.IntersectsWith(picbx2.Bounds) == true)
                    {
                        if (picbx2.Visible == true)
                        {
                            mozer.controls.play();
                            picbx2.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 3)//عکس باکس 3
                    if (picgirl.Bounds.IntersectsWith(picbx3.Bounds) == true)
                    {
                        picgirl.Location = location;
                    }
                if (picbx[i] == 4)//عکس باکس 4
                    if (picgirl.Bounds.IntersectsWith(picbx4.Bounds) == true)
                    {
                        if (picbx4.Visible == true)
                        {
                            mofid.controls.play();
                            picbx4.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 5)//عکس باکس 5
                    if (picgirl.Bounds.IntersectsWith(picbx5.Bounds) == true)
                    {
                        if (picbx5.Visible == true)
                        {
                            mozer.controls.play();
                            picbx5.Visible = false;
                            star--;
                        }
                    }
                foreach (object o in panel1.Controls)
                    if (o is PictureBox)
                    {
                        PictureBox p = (PictureBox)o;
                        p.Visible = false;
                    }

                for (int b = 0; b < star; b++)
                {
                    string name = "picstar" + b.ToString();
                    switch (name)
                    {
                        case "picstar0":
                            picstar0.Visible = true;
                            break;
                        case "picstar1":
                            picstar1.Visible = true;
                            break;
                        case "picstar2":
                            picstar2.Visible = true;
                            break;
                        case "picstar3":
                            picstar3.Visible = true;
                            break;
                        case "picstar4":
                            picstar4.Visible = true;
                            break;
                        case "picstar5":
                            picstar5.Visible = true;
                            break;
                        case "picstar6":
                            picstar6.Visible = true;
                            break;
                        case "picstar7":
                            picstar7.Visible = true;
                            break;
                    }
                }
            }
        }
        private void tmmove_girl(object sender, EventArgs e)
        {/*
            if (top == true)
            {
                for (int i = 1; i <= 30; i++)
                {
                    picgirl.Image = Properties.Resources.girlw1;
                    picgirl.Top -= 5;
                    picgirl.Image = Properties.Resources.girlw1;
                }
                picgirl.Image = Properties.Resources.girl;
                top = false;
                tmmove.Stop();
            }
            else if (down == true)
            {
                for (int i = 1; i <= 30; i++)
                {
                    picgirl.Image = Properties.Resources.girlw1;
                    picgirl.Top+= 5;
                    picgirl.Image = Properties.Resources.girlw1;
                }
                picgirl.Image = Properties.Resources.girl;
                down = false;
                tmmove.Stop();
            }
            else if (left == true)
            {
                for (int i = 1; i <= 38; i++)
                {
                    picgirl.Image = Properties.Resources.girlw1;
                    picgirl.Left -= 4;
                    picgirl.Image = Properties.Resources.girlw1;
                }
                picgirl.Image = Properties.Resources.girl;
                left = false;
                tmmove.Stop();
            }
            else if (right == true)
            {
                for (int i = 1; i <= 38; i++)
                {
                    picgirl.Image = Properties.Resources.girlw1;
                    picgirl.Left += 4;
                    picgirl.Image = Properties.Resources.girlw1;
                }
                picgirl.Image = Properties.Resources.girl;
                right = false;
                tmmove.Stop();
            }
      */
        }

        private void frmlvl1_Load(object sender, EventArgs e)
        {
            if (check == 1)
                picgirl.Image = Properties.Resources.girlw1;
            if (check == 2)
                picgirl.Image = Properties.Resources.boy2;
            flocation = picgirl.Location;
            foreach (object o in panel1.Controls)
                if (o is PictureBox)
                {
                    PictureBox p = (PictureBox)o;
                    p.Visible = false;
                }

            for (int b = 0; b < star; b++)
            {
                string name = "picstar" + b.ToString();
                switch (name)
                {
                    case "picstar0":
                        picstar0.Visible = true;
                        break;
                    case "picstar1":
                        picstar1.Visible = true;
                        break;
                    case "picstar2":
                        picstar2.Visible = true;
                        break;
                    case "picstar3":
                        picstar3.Visible = true;
                        break;
                    case "picstar4":
                        picstar4.Visible = true;
                        break;
                    case "picstar5":
                        picstar5.Visible = true;
                        break;
                    case "picstar6":
                        picstar6.Visible = true;
                        break;
                    case "picstar7":
                        picstar7.Visible = true;
                        break;
                }
            }
            for (int i = 0; i < 5; i++)//رندم 5  عدد واس تصویر باکس عکس
            {
                adad_pic = rnd.Next(1, 6);
                for (int c = 0; c < picbx.Length; c++)//جلوگیری از تکراری بود رندم ها 
                    if (adad_pic == picbx[c])
                        adad_pic = 0;

                //تعیین عکس ها 
                if (adad_pic == 1)
                {
                    picbx1.Image = Properties.Resources.apple;
                    picbx1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 2)
                {
                    picbx2.Image = Properties.Resources.pofac;
                    picbx2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 3)
                {
                    picbx3.Image = Properties.Resources.box;
                    picbx3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 4)
                {
                    picbx4.Image = Properties.Resources.milk;
                    picbx4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 5)
                {
                    picbx5.Image = Properties.Resources.cocakola;
                    picbx5.Visible = true;
                    picbx[i] = adad_pic;
                }
            }
        }
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (s < 60)
            {
                s++;
                lbltimer.Text = m + ":" + s.ToString();
                if (s > 30)
                    lbltimer.ForeColor = Color.Red;
            }
            if (s == 50)
            {
                level = "frmlvl1";
                timer1.Stop();
                Mymusic.controls.stop();
                markstar1 = star;
                this.Hide();
                frmemtiyaz1 mark1 = new frmemtiyaz1();
                mark1.levelmark = level;
                mark1.checkmark = check;
                mark1.namemark = namelvl1;
                mark1.starmark = markstar1;
                mark1.ShowDialog();
            }
        }
        int f = 0;
        private void tmchangefrm_Tick(object sender, EventArgs e)
        {
            f++;
            if (f == 1)
            {
                timer1.Stop();
                Mymusic.controls.stop();
                this.Hide();
                frmlvl2 frmlvl2_2 = new frmlvl2();
                frmlvl2_2.check2 = check;
                frmlvl2_2.namelvl2 = namelvl1;
                frmlvl2_2.ShowDialog();

            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            frmlvl1_Load();
        }
        private void frmlvl1_Load()
        {
            star = 5;
            picgirl.Location = flocation;
            if (check == 1)
                picgirl.Image = Properties.Resources.girl;
            if (check == 2)
                picgirl.Image = Properties.Resources.boy;
            foreach (object o in panel1.Controls)
                if (o is PictureBox)
                {
                    PictureBox p = (PictureBox)o;
                    p.Visible = false;
                }

            for (int b = 0; b < star; b++)
            {
                string name = "picstar" + b.ToString();
                switch (name)
                {
                    case "picstar0":
                        picstar0.Visible = true;
                        break;
                    case "picstar1":
                        picstar1.Visible = true;
                        break;
                    case "picstar2":
                        picstar2.Visible = true;
                        break;
                    case "picstar3":
                        picstar3.Visible = true;
                        break;
                    case "picstar4":
                        picstar4.Visible = true;
                        break;
                    case "picstar5":
                        picstar5.Visible = true;
                        break;
                    case "picstar6":
                        picstar6.Visible = true;
                        break;
                    case "picstar7":
                        picstar7.Visible = true;
                        break;
                }
            }
            for (int i = 0; i < 5; i++)//رندم 5  عدد واس تصویر باکس عکس
            {
                adad_pic = rnd.Next(1, 6);
                for (int c = 0; c < picbx.Length; c++)//جلوگیری از تکراری بود رندم ها 
                    if (adad_pic == picbx[c])
                        adad_pic = 0;

                //تعیین عکس ها 
                if (adad_pic == 1)
                {
                    picbx1.Image = Properties.Resources.apple;
                    picbx1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 2)
                {
                    picbx2.Image = Properties.Resources.pofac;
                    picbx2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 3)
                {
                    picbx3.Image = Properties.Resources.box;
                    picbx3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 4)
                {
                    picbx4.Image = Properties.Resources.milk;
                    picbx4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 5)
                {
                    picbx5.Image = Properties.Resources.cocakola;
                    picbx5.Visible = true;
                    picbx[i] = adad_pic;
                }
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            /* if (checkBox3.Checked)
                / Mymusic.controls.play();
             else
                 Mymusic.controls.stop();*/
        }

    }
}
