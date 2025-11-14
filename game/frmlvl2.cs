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
using WMPLib;
namespace game
{
    public partial class frmlvl2 : Form
    {
        WMPLib.WindowsMediaPlayer Mymusic = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer box = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer mofid = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer mozer = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer bomb = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer setare = new WMPLib.WindowsMediaPlayer();

        public frmlvl2()
        {
            InitializeComponent();
            Mymusic.URL = "musicback.mp3";
            box.URL = "box.mp3";
            mofid.URL = "mofid.mp3";
            mozer.URL = "ops.mp3";
            bomb.URL = "musicbomb۱.mp3";
            setare.URL = "star.mp3";
            setare.controls.stop();
            bomb.controls.stop();
            mofid.controls.stop();
            mozer.controls.stop();
            box.controls.stop();
        }
        public int check2 { get; set; }
        public string namelvl2 { get; set; }
        public int markstar2 { get; set; }
        public string level;
        Point location, flocation;
        Random rnd = new Random();
        int adad_pic, star = 3;
        int[] picbx = new int[10];
        int s = 0, m = 0;
        bool elseif = false;
        private void Form2_Load(object sender, EventArgs e)
        {
            if (check2 == 1)
                picgirl.Image = Properties.Resources.girl;
            if (check2 == 2)
                picgirl.Image = Properties.Resources.boy;
            Mymusic.controls.play();
            flocation = picgirl.Location;
            foreach (object o in panel1.Controls)
                if (o is PictureBox)
                {
                    PictureBox p = (PictureBox)o;
                    p.Visible = false;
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
                            case "picstar8":
                                picstar7.Visible = true;
                                break;
                        }
                    }
                    //
                    for (int i = 0; i < 9; i++)//رندم 5  عدد واس تصویر باکس عکس
                    {
                        adad_pic = rnd.Next(1, 9);
                        for (int c = 0; c < picbx.Length; c++)//جلوگیری از تکراری بود رندم ها 
                            if (adad_pic == picbx[c])
                                adad_pic = 0;

                        //تعیین عکس ها 
                        if (adad_pic == 1)
                        {
                            pbxbomb.Image = Properties.Resources.bomb;
                            pbxbomb.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 2)
                        {
                            pbxbox1.Image = Properties.Resources.box;
                            pbxbox1.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 3)
                        {
                            pbxbox2.Image = Properties.Resources.box;
                            pbxbox2.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 4)
                        {
                            pbxmofid1.Image = Properties.Resources.salad;
                            pbxmofid1.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 5)
                        {
                            pbxmofid2.Image = Properties.Resources.mashroom;
                            pbxmofid2.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 6)
                        {
                            pbxstar.Image = Properties.Resources.star2;
                            pbxstar.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 7)
                        {
                            pbxmozer1.Image = Properties.Resources.chaclet;
                            pbxmozer1.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 8)
                        {
                            pbxmozer2.Image = Properties.Resources.potato;
                            pbxmozer2.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 9)
                        {
                            pbxmozer3.Image = Properties.Resources.pitza;
                            pbxmozer3.Visible = true;
                            picbx[i] = adad_pic;
                        }
                    }
                }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (star == 0)
            {
                level = "frmlvl2";
                timer1.Stop();
                Mymusic.controls.stop();
                markstar2 = star;
                this.Hide();
                frmemtiyaz1 mark1 = new frmemtiyaz1();
                mark1.levelmark = level;
                mark1.checkmark = check2;
                mark1.namemark = namelvl2;
                mark1.starmark = markstar2;
                mark1.ShowDialog();
            }
            if (s < 60)
            {
                s++;
                lbltimer.Text = m + ":" + s.ToString();
            }
            if (s == 60)
            {
                m++;
                s = 0;
                lbltimer.Text = m + ":" + s.ToString();
                if (m == 1)
                {
                    lbltimer.ForeColor = Color.Red;
                }
            }
            if (m == 1 && s >= 10)
            {
                level = "frmlvl2";
                timer1.Stop();
                Mymusic.controls.stop();
                markstar2 = star;
                this.Hide();
                frmemtiyaz1 mark1 = new frmemtiyaz1();
                mark1.levelmark = level;
                mark1.checkmark = check2;
                mark1.namemark = namelvl2;
                mark1.starmark = markstar2;
                mark1.ShowDialog();
            }
        }

        private void Form2_KeyDown(object sender, KeyEventArgs e)
        {
            elseif = false;
            if (e.KeyCode == Keys.Up)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                t -= 143;
                if (t == 54 && l == 479)///////////////////home
                {
                    picgirl.Width = 35;
                    picgirl.Height = 74;
                    picgirl.Left = 468;
                    picgirl.Top = 106;
                    elseif = true;
                    tmchangfrm.Start();
                }
                else if (t == -89)
                {
                    elseif = true;
                    picgirl.Location = location;
                }
                if (picbx[0] == 2 || picbx[1] == 2 || picbx[2] == 2 || picbx[3] == 2 || picbx[4] == 2 || picbx[5] == 2 || picbx[6] == 2 || picbx[7] == 2 || picbx[8] == 2 || picbx[9] == 2)
                    if (t == 54 && l == 336)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 3 || picbx[1] == 3 || picbx[2] == 3 || picbx[3] == 3 || picbx[4] == 3 || picbx[5] == 3 || picbx[6] == 3 || picbx[7] == 3 || picbx[8] == 3 || picbx[9] == 3)
                    if (t == 197 && l == 50)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (elseif == false)
                    picgirl.Top -= 143;
            }
            if (e.KeyCode == Keys.Down)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                t += 143;
                if (t == 626)
                {
                    elseif = true;
                    picgirl.Location = location;
                }
                if (picbx[0] == 2 || picbx[1] == 2 || picbx[2] == 2 || picbx[3] == 2 || picbx[4] == 2 || picbx[5] == 2 || picbx[6] == 2 || picbx[7] == 2 || picbx[8] == 2 || picbx[9] == 2)
                    if (t == 54 && l == 336)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 3 || picbx[1] == 3 || picbx[2] == 3 || picbx[3] == 3 || picbx[4] == 3 || picbx[5] == 3 || picbx[6] == 3 || picbx[7] == 3 || picbx[8] == 3 || picbx[9] == 3)
                    if (t == 197 && l == 50)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (elseif == false)
                    picgirl.Top += 143;
            }
            if (e.KeyCode == Keys.Left)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                l -= 143;
                if (l == -93)
                {
                    elseif = true;
                    picgirl.Location = location;
                }
                if (picbx[0] == 2 || picbx[1] == 2 || picbx[2] == 2 || picbx[3] == 2 || picbx[4] == 2 || picbx[5] == 2 || picbx[6] == 2 || picbx[7] == 2 || picbx[8] == 2 || picbx[9] == 2)
                    if (t == 54 && l == 336)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 3 || picbx[1] == 3 || picbx[2] == 3 || picbx[3] == 3 || picbx[4] == 3 || picbx[5] == 3 || picbx[6] == 3 || picbx[7] == 3 || picbx[8] == 3 || picbx[9] == 3)
                    if (t == 197 && l == 50)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (elseif == false)
                    picgirl.Left -= 143;
            }
            if (e.KeyCode == Keys.Right)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                l += 143;
                if (t == 54 && l == 479)///////////////////home
                {
                    picgirl.Width = 35;
                    picgirl.Height = 74;
                    picgirl.Left = 468;
                    picgirl.Top = 106;
                    elseif = true;
                    tmchangfrm.Start();
                }

                else if (l == 622)
                {
                    elseif = true;
                    picgirl.Location = location;
                }
                if (picbx[0] == 2 || picbx[1] == 2 || picbx[2] == 2 || picbx[3] == 2 || picbx[4] == 2 || picbx[5] == 2 || picbx[6] == 2 || picbx[7] == 2 || picbx[8] == 2 || picbx[9] == 2)
                    if (t == 54 && l == 336)
                    {
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 3 || picbx[1] == 3 || picbx[2] == 3 || picbx[3] == 3 || picbx[4] == 3 || picbx[5] == 3 || picbx[6] == 3 || picbx[7] == 3 || picbx[8] == 3 || picbx[9] == 3)
                    if (t == 197 && l == 50)
                    {
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (elseif == false)
                    picgirl.Left += 143;
            }
            //
            for (int i = 0; i < 9; i++)
            {
                if (picbx[i] == 1)//عکس باکس اولیی
                    if (picgirl.Bounds.IntersectsWith(pbxbomb.Bounds) == true)
                    {
                        if (pbxbomb.Visible == true)
                        {
                            pbxbomb.Visible = false;
                            Mymusic.controls.stop();
                            level = "frmlvl2";
                            bomb.controls.play();
                            markstar2 = star;
                            timer1.Stop();
                            this.Hide();
                            frmemtiyaz1 mark1 = new frmemtiyaz1();
                            mark1.levelmark = level;
                            mark1.checkmark = check2;
                            mark1.namemark = namelvl2;
                            mark1.starmark = markstar2;
                            mark1.ShowDialog();
                        }
                    }
                if (picbx[i] == 2)//عکس باکس 2
                    if (picgirl.Bounds.IntersectsWith(pbxbox1.Bounds) == true)
                    {
                        box.controls.play();
                        picgirl.Location = location;

                    }
                if (picbx[i] == 3)//عکس باکس 3
                    if (picgirl.Bounds.IntersectsWith(pbxbox2.Bounds) == true)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                    }
                if (picbx[i] == 4)//عکس باکس 4
                    if (picgirl.Bounds.IntersectsWith(pbxmofid1.Bounds) == true)
                    {
                        if (pbxmofid1.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid1.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 5)//عکس باکس 5
                    if (picgirl.Bounds.IntersectsWith(pbxmofid2.Bounds) == true)
                    {
                        if (pbxmofid2.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid2.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 6)//عکس باکس 6
                    if (picgirl.Bounds.IntersectsWith(pbxstar.Bounds) == true)
                    {
                        if (pbxstar.Visible == true)
                        {
                            setare.controls.play();
                            pbxstar.Visible = false;
                            star += 2;
                        }
                    }
                if (picbx[i] == 7)//عکس باکس 7
                    if (picgirl.Bounds.IntersectsWith(pbxmozer1.Bounds) == true)
                    {
                        if (pbxmozer1.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer1.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 8)//عکس باکس 8
                    if (picgirl.Bounds.IntersectsWith(pbxmozer2.Bounds) == true)
                    {
                        if (pbxmozer2.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer2.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 9)//عکس باکس9
                    if (picgirl.Bounds.IntersectsWith(pbxmozer3.Bounds) == true)
                    {
                        if (pbxmozer3.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer3.Visible = false;
                            star--;
                        }
                    }
            }
            foreach (object o in panel1.Controls)
                if (o is PictureBox)
                {
                    PictureBox p = (PictureBox)o;
                    p.Visible = false;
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
                            case "picstar8":
                                picstar8.Visible = true;
                                break;
                        }
                    }
                }
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            if (check2 == 1)
                picgirl.Image = Properties.Resources.girl;
            if (check2 == 2)
                picgirl.Image = Properties.Resources.boy;
            Mymusic.controls.pause();
            Mymusic.controls.play();
            picgirl.Location = flocation;
            foreach (object o in panel1.Controls)
                if (o is PictureBox)
                {
                    PictureBox p = (PictureBox)o;
                    p.Visible = false;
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
                            case "picstar8":
                                picstar7.Visible = true;
                                break;
                        }
                    }
                    //
                    for (int i = 0; i < 9; i++)//رندم 5  عدد واس تصویر باکس عکس
                    {
                        adad_pic = rnd.Next(1, 10);
                        for (int c = 0; c < picbx.Length; c++)//جلوگیری از تکراری بود رندم ها 
                            if (adad_pic == picbx[c])
                                adad_pic = 0;

                        //تعیین عکس ها 
                        if (adad_pic == 1)
                        {
                            pbxbomb.Image = Properties.Resources.bomb;
                            pbxbomb.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 2)
                        {
                            pbxbox1.Image = Properties.Resources.box;
                            pbxbox1.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 3)
                        {
                            pbxbox2.Image = Properties.Resources.box;
                            pbxbox2.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 4)
                        {
                            pbxmofid1.Image = Properties.Resources.salad;
                            pbxmofid1.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 5)
                        {
                            pbxmofid2.Image = Properties.Resources.mashroom;
                            pbxmofid2.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 6)
                        {
                            pbxstar.Image = Properties.Resources.star2;
                            pbxstar.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 7)
                        {
                            pbxmozer1.Image = Properties.Resources.chaclet;
                            pbxmozer1.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 8)
                        {
                            pbxmozer2.Image = Properties.Resources.potato;
                            pbxmozer2.Visible = true;
                            picbx[i] = adad_pic;
                        }
                        if (adad_pic == 9)
                        {
                            pbxmozer3.Image = Properties.Resources.pitza;
                            pbxmozer3.Visible = true;
                            picbx[i] = adad_pic;
                        }
                    }
                }
        }
        int f = 0;
        private void tmchangfrm_Tick(object sender, EventArgs e)
        {
            f++;
            if (f == 1)
            {
                timer1.Stop();
                Mymusic.controls.stop();
                this.Hide();
                frmlvl3 lvl3 = new frmlvl3();
                lvl3.check3 = check2;
                lvl3.namelvl3 = namelvl2;
                lvl3.ShowDialog();
            }
        }
    }
}
