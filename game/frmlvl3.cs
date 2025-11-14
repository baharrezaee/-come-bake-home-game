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
    public partial class frmlvl3 : Form
    {
        WMPLib.WindowsMediaPlayer Mymusic = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer box = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer mofid = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer mozer = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer bomb = new WMPLib.WindowsMediaPlayer();
        WMPLib.WindowsMediaPlayer setare = new WMPLib.WindowsMediaPlayer();


        public frmlvl3()
        {
            InitializeComponent();
            box.URL = "box.mp3";
            mofid.URL = "mofid.mp3";
            mozer.URL = "ops.mp3";
            bomb.URL = "musicbomb۱.mp3";
            setare.URL = "star.mp3";
            Mymusic.URL = "musicback.mp3";
            setare.controls.stop();
            bomb.controls.stop();
            mofid.controls.stop();
            mozer.controls.stop();
            box.controls.stop();
        }
        public int check3 { get; set; }
        public string namelvl3 { get; set; }
        public int markstar3 { get; set; }
        public string level;
        Point location, flocation;
        Random rnd = new Random();
        int adad_pic, star;
        int[] picbx = new int[40];
        int s = 0, m = 0;
        bool elseif = false;
        private void frmlvl3_Load(object sender, EventArgs e)
        {
            star = 1;
            if (check3 == 1)
                picgirl.Image = Properties.Resources.girlw2;
            if (check3 == 2)
                picgirl.Image = Properties.Resources.boy3;
            Mymusic.controls.play();
            flocation = picgirl.Location;
            foreach (object o in panel1.Controls)
                if (o is PictureBox)
                {
                    PictureBox p = (PictureBox)o;
                    p.Visible = false;
                }
            for (int b = 1; b <= star; b++)
            {
                string name = "picstar" + b.ToString();
                switch (name)
                {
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
                    case "picstar9":
                        picstar9.Visible = true;
                        break;
                    case "picstar10":
                        picstar10.Visible = true;
                        break;
                    case "picstar11":
                        picstar11.Visible = true;
                        break;
                    case "picstar12":
                        picstar12.Visible = true;
                        break;
                    case "picstar13":
                        picstar13.Visible = true;
                        break;
                    case "picstar14":
                        picstar14.Visible = true;
                        break;
                    case "picstar15":
                        picstar15.Visible = true;
                        break;
                    case "picstar16":
                        picstar16.Visible = true;
                        break;
                    case "picstar17":
                        picstar17.Visible = true;
                        break;
                    case "picstar18":
                        picstar18.Visible = true;
                        break;
                    case "picstar19":
                        picstar19.Visible = true;
                        break;
                }
            }
            for (int i = 0; i < 39; i++)//رندم 5  عدد واس تصویر باکس عکس
            {
                adad_pic = rnd.Next(1, 39);
                for (int c = 0; c < picbx.Length; c++)//جلوگیری از تکراری بود رندم ها 
                    if (adad_pic == picbx[c])
                        adad_pic = 0;

                //تعیین عکس ها 
                if (adad_pic == 1)
                {
                    pbxbomb1.Image = Properties.Resources.bomb;
                    pbxbomb1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 2)
                {
                    pbxbomb2.Image = Properties.Resources.bomb;
                    pbxbomb2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 3)
                {
                    pbxbomb3.Image = Properties.Resources.bomb;
                    pbxbomb3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 4)
                {
                    pbxbomb4.Image = Properties.Resources.bomb;
                    pbxbomb4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 5)
                {
                    pbxbomb5.Image = Properties.Resources.bomb;
                    pbxbomb5.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 6)
                {
                    pbxbomb6.Image = Properties.Resources.bomb;
                    pbxbomb6.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 7)
                {
                    pbxbox1.Image = Properties.Resources.box3;
                    pbxbox1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 8)
                {
                    pbxbox2.Image = Properties.Resources.box3;
                    pbxbox2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 9)
                {
                    pbxbox3.Image = Properties.Resources.box3;
                    pbxbox3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 10)
                {
                    pbxbox4.Image = Properties.Resources.box3;
                    pbxbox4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 11)
                {
                    pbxbox5.Image = Properties.Resources.box3;
                    pbxbox5.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 12)
                {
                    pbxbox6.Image = Properties.Resources.box3;
                    pbxbox6.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 13)
                {
                    pbxmozer1.Image = Properties.Resources.donat;
                    pbxmozer1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 14)
                {
                    pbxmozer2.Image = Properties.Resources.estake;
                    pbxmozer2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 15)
                {
                    pbxmozer3.Image = Properties.Resources.hamberger;
                    pbxmozer3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 16)
                {
                    pbxmozer4.Image = Properties.Resources.icecream;
                    pbxmozer4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 17)
                {
                    pbxmozer5.Image = Properties.Resources.phone;
                    pbxmozer5.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 18)
                {
                    pbxmozer6.Image = Properties.Resources.phone;
                    pbxmozer6.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 19)
                {
                    pbxmozer7.Image = Properties.Resources.sigar;
                    pbxmozer7.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 20)
                {
                    pbxmozer8.Image = Properties.Resources.shokolat;
                    pbxmozer8.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 21)
                {
                    pbxmozer9.Image = Properties.Resources.pitza;
                    pbxmozer9.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 22)
                {
                    pbxmozer10.Image = Properties.Resources.potato;
                    pbxmozer10.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 23)
                {
                    pbxmozer11.Image = Properties.Resources.pofac;
                    pbxmozer11.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 24)
                {
                    pbxmofid1.Image = Properties.Resources.apple2;
                    pbxmofid1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 25)
                {
                    pbxmofid2.Image = Properties.Resources.bread;
                    pbxmofid2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 26)
                {
                    pbxmofid3.Image = Properties.Resources.egg;
                    pbxmofid3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 27)
                {
                    pbxmofid4.Image = Properties.Resources.estrowberi;
                    pbxmofid4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 28)
                {
                    pbxmofid5.Image = Properties.Resources.zorat;
                    pbxmofid5.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 29)
                {
                    pbxmofid6.Image = Properties.Resources.lobia;
                    pbxmofid6.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 30)
                {
                    pbxmofid7.Image = Properties.Resources.kalam;
                    pbxmofid7.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 31)
                {
                    pbxmofid8.Image = Properties.Resources.salad2;
                    pbxmofid8.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 32)
                {
                    pbxmofid9.Image = Properties.Resources.milk;
                    pbxmofid9.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 33)
                {
                    pbxmofid10.Image = Properties.Resources.havig;
                    pbxmofid10.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 34)
                {
                    pbxmofid11.Image = Properties.Resources.mashroom;
                    pbxmofid11.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 35)
                {
                    pbxstar1.Image = Properties.Resources.star2;
                    pbxstar1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 36)
                {
                    pbxstar2.Image = Properties.Resources.star2;
                    pbxstar2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 37)
                {
                    pbxstar3.Image = Properties.Resources.star2;
                    pbxstar3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 38)
                {
                    pbxstar4.Image = Properties.Resources.star2;
                    pbxstar4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 39)
                {
                    pbxstar5.Image = Properties.Resources.star2;
                    pbxstar5.Visible = true;
                    picbx[i] = adad_pic;
                }
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (star == 0)
            {
                level = "frmlvl3";
                timer1.Stop();
                Mymusic.controls.stop();
                markstar3 = star;
                this.Hide();
                frmemtiyaz1 mark1 = new frmemtiyaz1();
                mark1.levelmark = level;
                mark1.checkmark = check3;
                mark1.namemark = namelvl3;
                mark1.starmark = markstar3;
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
            if (m == 1 && s >= 30)
            {
                level = "frmlvl3";
                timer1.Stop();
                Mymusic.controls.stop();
                markstar3 = star;
                this.Hide();
                frmemtiyaz1 mark1 = new frmemtiyaz1();
                mark1.levelmark = level;
                mark1.checkmark = check3;
                mark1.namemark = namelvl3;
                mark1.starmark = markstar3;
                mark1.ShowDialog();
            }
        }

        private void frmlvl3_KeyDown(object sender, KeyEventArgs e)
        {
            elseif = false;
            if (e.KeyCode == Keys.Up)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                t -= 67;
                if (t == 27 && l == 547)///////////////////home
                {
                    level = "frmlvl3";
                    timer1.Stop();
                    Mymusic.controls.pause();
                    markstar3 = star;
                    this.Hide();
                    frmemtiyaz1 mark1 = new frmemtiyaz1();
                    mark1.levelmark = level;
                    mark1.checkmark = check3;
                    mark1.namemark = namelvl3;
                    mark1.starmark = markstar3;
                    mark1.ShowDialog();
                }

                else if (t == -40)//خارج از ضفخه
                {
                    elseif = true;
                    picgirl.Location = location;
                }
                else if (picbx[0] == 7 || picbx[1] == 7 || picbx[2] == 7 || picbx[3] == 7 || picbx[4] == 7 || picbx[5] == 7 || picbx[6] == 7 || picbx[7] == 7 || picbx[8] == 7 || picbx[9] == 7 || picbx[10] == 7 || picbx[11] == 7 || picbx[12] == 7 || picbx[13] == 7 || picbx[14] == 7 || picbx[15] == 7 || picbx[16] == 7 || picbx[17] == 7 || picbx[18] == 7 || picbx[19] == 7 || picbx[20] == 7 || picbx[21] == 7 || picbx[22] == 7 || picbx[23] == 7 || picbx[24] == 7 || picbx[25] == 7 || picbx[26] == 7 || picbx[27] == 7 || picbx[28] == 7 || picbx[29] == 7 || picbx[30] == 7 || picbx[31] == 7 || picbx[32] == 7 || picbx[33] == 7 || picbx[34] == 7 || picbx[35] == 7 || picbx[36] == 7 || picbx[37] == 7 || picbx[38] == 7 || picbx[39] == 7)
                    if (t == 362 && l == 145)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 8 || picbx[1] == 8 || picbx[2] == 8 || picbx[3] == 8 || picbx[4] == 8 || picbx[5] == 8 || picbx[6] == 8 || picbx[7] == 8 || picbx[8] == 8 || picbx[9] == 8 || picbx[10] == 8 || picbx[11] == 8 || picbx[12] == 8 || picbx[13] == 8 || picbx[14] == 8 || picbx[15] == 8 || picbx[16] == 8 || picbx[17] == 8 || picbx[18] == 8 || picbx[19] == 8 || picbx[20] == 8 || picbx[21] == 8 || picbx[22] == 8 || picbx[23] == 8 || picbx[24] == 8 || picbx[25] == 8 || picbx[26] == 8 || picbx[27] == 8 || picbx[28] == 8 || picbx[29] == 8 || picbx[30] == 8 || picbx[31] == 8 || picbx[32] == 8 || picbx[33] == 8 || picbx[34] == 8 || picbx[35] == 8 || picbx[36] == 8 || picbx[37] == 8 || picbx[38] == 8 || picbx[39] == 8)
                    if (t == 295 && l == 547)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 9 || picbx[1] == 9 || picbx[2] == 9 || picbx[3] == 9 || picbx[4] == 9 || picbx[5] == 9 || picbx[6] == 9 || picbx[7] == 9 || picbx[8] == 9 || picbx[9] == 9 || picbx[10] == 9 || picbx[11] == 9 || picbx[12] == 9 || picbx[13] == 9 || picbx[14] == 9 || picbx[15] == 9 || picbx[16] == 9 || picbx[17] == 9 || picbx[18] == 9 || picbx[19] == 9 || picbx[20] == 9 || picbx[21] == 9 || picbx[22] == 9 || picbx[23] == 9 || picbx[24] == 9 || picbx[25] == 9 || picbx[26] == 9 || picbx[27] == 9 || picbx[28] == 9 || picbx[29] == 9 || picbx[30] == 9 || picbx[31] == 9 || picbx[32] == 9 || picbx[33] == 9 || picbx[34] == 9 || picbx[35] == 9 || picbx[36] == 9 || picbx[37] == 9 || picbx[38] == 9 || picbx[39] == 9)
                    if (t == 161 && l == 78)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 10 || picbx[1] == 10 || picbx[2] == 10 || picbx[3] == 10 || picbx[4] == 10 || picbx[5] == 10 || picbx[6] == 10 || picbx[7] == 10 || picbx[8] == 10 || picbx[9] == 10 || picbx[10] == 10 || picbx[11] == 10 || picbx[12] == 10 || picbx[13] == 10 || picbx[14] == 10 || picbx[15] == 10 || picbx[16] == 10 || picbx[17] == 10 || picbx[18] == 10 || picbx[19] == 10 || picbx[20] == 10 || picbx[21] == 10 || picbx[22] == 10 || picbx[23] == 10 || picbx[24] == 10 || picbx[25] == 10 || picbx[26] == 10 || picbx[27] == 10 || picbx[28] == 10 || picbx[29] == 10 || picbx[30] == 10 || picbx[31] == 10 || picbx[32] == 10 || picbx[33] == 10 || picbx[34] == 10 || picbx[35] == 10 || picbx[36] == 10 || picbx[37] == 10 || picbx[38] == 10 || picbx[39] == 10)
                    if (t == 228 && l == 279)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 11 || picbx[1] == 11 || picbx[2] == 11 || picbx[3] == 11 || picbx[4] == 11 || picbx[5] == 11 || picbx[6] == 11 || picbx[7] == 11 || picbx[8] == 11 || picbx[9] == 11 || picbx[10] == 11 || picbx[11] == 11 || picbx[12] == 11 || picbx[13] == 11 || picbx[14] == 11 || picbx[15] == 11 || picbx[16] == 11 || picbx[17] == 11 || picbx[18] == 11 || picbx[19] == 11 || picbx[20] == 11 || picbx[21] == 11 || picbx[22] == 11 || picbx[23] == 11 || picbx[24] == 11 || picbx[25] == 11 || picbx[26] == 11 || picbx[27] == 11 || picbx[28] == 11 || picbx[29] == 11 || picbx[30] == 11 || picbx[31] == 11 || picbx[32] == 11 || picbx[33] == 11 || picbx[34] == 11 || picbx[35] == 11 || picbx[36] == 11 || picbx[37] == 11 || picbx[38] == 11 || picbx[39] == 11)
                    if (t == 429 && l == 78)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 12 || picbx[1] == 12 || picbx[2] == 12 || picbx[3] == 12 || picbx[4] == 12 || picbx[5] == 12 || picbx[6] == 12 || picbx[7] == 12 || picbx[8] == 12 || picbx[9] == 12 || picbx[10] == 12 || picbx[11] == 12 || picbx[12] == 12 || picbx[13] == 12 || picbx[14] == 12 || picbx[15] == 12 || picbx[16] == 12 || picbx[17] == 12 || picbx[18] == 12 || picbx[19] == 12 || picbx[20] == 12 || picbx[21] == 12 || picbx[22] == 12 || picbx[23] == 12 || picbx[24] == 12 || picbx[25] == 12 || picbx[26] == 12 || picbx[27] == 12 || picbx[28] == 12 || picbx[29] == 12 || picbx[30] == 12 || picbx[31] == 12 || picbx[32] == 12 || picbx[33] == 12 || picbx[34] == 12 || picbx[35] == 12 || picbx[36] == 12 || picbx[37] == 12 || picbx[38] == 12 || picbx[39] == 12)
                    if (t == 496 && l == 413)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (elseif == false)
                    picgirl.Top -= 67;
            }
            if (e.KeyCode == Keys.Down)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                t += 67;
                if (t == 27 && l == 547)///////////////////home
                {
                    level = "frmlvl3";
                    timer1.Stop();
                    Mymusic.controls.pause();
                    markstar3 = star;
                    this.Hide();
                    frmemtiyaz1 mark1 = new frmemtiyaz1();
                    mark1.levelmark = level;
                    mark1.checkmark = check3;
                    mark1.namemark = namelvl3;
                    mark1.starmark = markstar3;
                    mark1.ShowDialog();
                }

                else if (t == 630)//خارج از ضفخه
                {
                    elseif = true;
                    picgirl.Location = location;
                }
                else if (picbx[0] == 7 || picbx[1] == 7 || picbx[2] == 7 || picbx[3] == 7 || picbx[4] == 7 || picbx[5] == 7 || picbx[6] == 7 || picbx[7] == 7 || picbx[8] == 7 || picbx[9] == 7 || picbx[10] == 7 || picbx[11] == 7 || picbx[12] == 7 || picbx[13] == 7 || picbx[14] == 7 || picbx[15] == 7 || picbx[16] == 7 || picbx[17] == 7 || picbx[18] == 7 || picbx[19] == 7 || picbx[20] == 7 || picbx[21] == 7 || picbx[22] == 7 || picbx[23] == 7 || picbx[24] == 7 || picbx[25] == 7 || picbx[26] == 7 || picbx[27] == 7 || picbx[28] == 7 || picbx[29] == 7 || picbx[30] == 7 || picbx[31] == 7 || picbx[32] == 7 || picbx[33] == 7 || picbx[34] == 7 || picbx[35] == 7 || picbx[36] == 7 || picbx[37] == 7 || picbx[38] == 7 || picbx[39] == 7)
                    if (t == 362 && l == 145)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 8 || picbx[1] == 8 || picbx[2] == 8 || picbx[3] == 8 || picbx[4] == 8 || picbx[5] == 8 || picbx[6] == 8 || picbx[7] == 8 || picbx[8] == 8 || picbx[9] == 8 || picbx[10] == 8 || picbx[11] == 8 || picbx[12] == 8 || picbx[13] == 8 || picbx[14] == 8 || picbx[15] == 8 || picbx[16] == 8 || picbx[17] == 8 || picbx[18] == 8 || picbx[19] == 8 || picbx[20] == 8 || picbx[21] == 8 || picbx[22] == 8 || picbx[23] == 8 || picbx[24] == 8 || picbx[25] == 8 || picbx[26] == 8 || picbx[27] == 8 || picbx[28] == 8 || picbx[29] == 8 || picbx[30] == 8 || picbx[31] == 8 || picbx[32] == 8 || picbx[33] == 8 || picbx[34] == 8 || picbx[35] == 8 || picbx[36] == 8 || picbx[37] == 8 || picbx[38] == 8 || picbx[39] == 8)
                    if (t == 295 && l == 547)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 9 || picbx[1] == 9 || picbx[2] == 9 || picbx[3] == 9 || picbx[4] == 9 || picbx[5] == 9 || picbx[6] == 9 || picbx[7] == 9 || picbx[8] == 9 || picbx[9] == 9 || picbx[10] == 9 || picbx[11] == 9 || picbx[12] == 9 || picbx[13] == 9 || picbx[14] == 9 || picbx[15] == 9 || picbx[16] == 9 || picbx[17] == 9 || picbx[18] == 9 || picbx[19] == 9 || picbx[20] == 9 || picbx[21] == 9 || picbx[22] == 9 || picbx[23] == 9 || picbx[24] == 9 || picbx[25] == 9 || picbx[26] == 9 || picbx[27] == 9 || picbx[28] == 9 || picbx[29] == 9 || picbx[30] == 9 || picbx[31] == 9 || picbx[32] == 9 || picbx[33] == 9 || picbx[34] == 9 || picbx[35] == 9 || picbx[36] == 9 || picbx[37] == 9 || picbx[38] == 9 || picbx[39] == 9)
                    if (t == 161 && l == 78)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 10 || picbx[1] == 10 || picbx[2] == 10 || picbx[3] == 10 || picbx[4] == 10 || picbx[5] == 10 || picbx[6] == 10 || picbx[7] == 10 || picbx[8] == 10 || picbx[9] == 10 || picbx[10] == 10 || picbx[11] == 10 || picbx[12] == 10 || picbx[13] == 10 || picbx[14] == 10 || picbx[15] == 10 || picbx[16] == 10 || picbx[17] == 10 || picbx[18] == 10 || picbx[19] == 10 || picbx[20] == 10 || picbx[21] == 10 || picbx[22] == 10 || picbx[23] == 10 || picbx[24] == 10 || picbx[25] == 10 || picbx[26] == 10 || picbx[27] == 10 || picbx[28] == 10 || picbx[29] == 10 || picbx[30] == 10 || picbx[31] == 10 || picbx[32] == 10 || picbx[33] == 10 || picbx[34] == 10 || picbx[35] == 10 || picbx[36] == 10 || picbx[37] == 10 || picbx[38] == 10 || picbx[39] == 10)
                    if (t == 228 && l == 279)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 11 || picbx[1] == 11 || picbx[2] == 11 || picbx[3] == 11 || picbx[4] == 11 || picbx[5] == 11 || picbx[6] == 11 || picbx[7] == 11 || picbx[8] == 11 || picbx[9] == 11 || picbx[10] == 11 || picbx[11] == 11 || picbx[12] == 11 || picbx[13] == 11 || picbx[14] == 11 || picbx[15] == 11 || picbx[16] == 11 || picbx[17] == 11 || picbx[18] == 11 || picbx[19] == 11 || picbx[20] == 11 || picbx[21] == 11 || picbx[22] == 11 || picbx[23] == 11 || picbx[24] == 11 || picbx[25] == 11 || picbx[26] == 11 || picbx[27] == 11 || picbx[28] == 11 || picbx[29] == 11 || picbx[30] == 11 || picbx[31] == 11 || picbx[32] == 11 || picbx[33] == 11 || picbx[34] == 11 || picbx[35] == 11 || picbx[36] == 11 || picbx[37] == 11 || picbx[38] == 11 || picbx[39] == 11)
                    if (t == 429 && l == 78)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 12 || picbx[1] == 12 || picbx[2] == 12 || picbx[3] == 12 || picbx[4] == 12 || picbx[5] == 12 || picbx[6] == 12 || picbx[7] == 12 || picbx[8] == 12 || picbx[9] == 12 || picbx[10] == 12 || picbx[11] == 12 || picbx[12] == 12 || picbx[13] == 12 || picbx[14] == 12 || picbx[15] == 12 || picbx[16] == 12 || picbx[17] == 12 || picbx[18] == 12 || picbx[19] == 12 || picbx[20] == 12 || picbx[21] == 12 || picbx[22] == 12 || picbx[23] == 12 || picbx[24] == 12 || picbx[25] == 12 || picbx[26] == 12 || picbx[27] == 12 || picbx[28] == 12 || picbx[29] == 12 || picbx[30] == 12 || picbx[31] == 12 || picbx[32] == 12 || picbx[33] == 12 || picbx[34] == 12 || picbx[35] == 12 || picbx[36] == 12 || picbx[37] == 12 || picbx[38] == 12 || picbx[39] == 12)
                    if (t == 496 && l == 413)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (elseif == false)
                    picgirl.Top += 67;
            }
            if (e.KeyCode == Keys.Left)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                l -= 67;
                if (t == 27 && l == 547)///////////////////home
                {
                    level = "frmlvl3";
                    timer1.Stop();
                    Mymusic.controls.pause();
                    markstar3 = star;
                    this.Hide();
                    frmemtiyaz1 mark1 = new frmemtiyaz1();
                    mark1.levelmark = level;
                    mark1.checkmark = check3;
                    mark1.namemark = namelvl3;
                    mark1.starmark = markstar3;
                    mark1.ShowDialog();
                }

                else if (l == -56)//خارج از ضفخه
                {
                    elseif = true;
                    picgirl.Location = location;
                }
                else if (picbx[0] == 7 || picbx[1] == 7 || picbx[2] == 7 || picbx[3] == 7 || picbx[4] == 7 || picbx[5] == 7 || picbx[6] == 7 || picbx[7] == 7 || picbx[8] == 7 || picbx[9] == 7 || picbx[10] == 7 || picbx[11] == 7 || picbx[12] == 7 || picbx[13] == 7 || picbx[14] == 7 || picbx[15] == 7 || picbx[16] == 7 || picbx[17] == 7 || picbx[18] == 7 || picbx[19] == 7 || picbx[20] == 7 || picbx[21] == 7 || picbx[22] == 7 || picbx[23] == 7 || picbx[24] == 7 || picbx[25] == 7 || picbx[26] == 7 || picbx[27] == 7 || picbx[28] == 7 || picbx[29] == 7 || picbx[30] == 7 || picbx[31] == 7 || picbx[32] == 7 || picbx[33] == 7 || picbx[34] == 7 || picbx[35] == 7 || picbx[36] == 7 || picbx[37] == 7 || picbx[38] == 7 || picbx[39] == 7)
                    if (t == 362 && l == 145)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 8 || picbx[1] == 8 || picbx[2] == 8 || picbx[3] == 8 || picbx[4] == 8 || picbx[5] == 8 || picbx[6] == 8 || picbx[7] == 8 || picbx[8] == 8 || picbx[9] == 8 || picbx[10] == 8 || picbx[11] == 8 || picbx[12] == 8 || picbx[13] == 8 || picbx[14] == 8 || picbx[15] == 8 || picbx[16] == 8 || picbx[17] == 8 || picbx[18] == 8 || picbx[19] == 8 || picbx[20] == 8 || picbx[21] == 8 || picbx[22] == 8 || picbx[23] == 8 || picbx[24] == 8 || picbx[25] == 8 || picbx[26] == 8 || picbx[27] == 8 || picbx[28] == 8 || picbx[29] == 8 || picbx[30] == 8 || picbx[31] == 8 || picbx[32] == 8 || picbx[33] == 8 || picbx[34] == 8 || picbx[35] == 8 || picbx[36] == 8 || picbx[37] == 8 || picbx[38] == 8 || picbx[39] == 8)
                    if (t == 295 && l == 547)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 9 || picbx[1] == 9 || picbx[2] == 9 || picbx[3] == 9 || picbx[4] == 9 || picbx[5] == 9 || picbx[6] == 9 || picbx[7] == 9 || picbx[8] == 9 || picbx[9] == 9 || picbx[10] == 9 || picbx[11] == 9 || picbx[12] == 9 || picbx[13] == 9 || picbx[14] == 9 || picbx[15] == 9 || picbx[16] == 9 || picbx[17] == 9 || picbx[18] == 9 || picbx[19] == 9 || picbx[20] == 9 || picbx[21] == 9 || picbx[22] == 9 || picbx[23] == 9 || picbx[24] == 9 || picbx[25] == 9 || picbx[26] == 9 || picbx[27] == 9 || picbx[28] == 9 || picbx[29] == 9 || picbx[30] == 9 || picbx[31] == 9 || picbx[32] == 9 || picbx[33] == 9 || picbx[34] == 9 || picbx[35] == 9 || picbx[36] == 9 || picbx[37] == 9 || picbx[38] == 9 || picbx[39] == 9)
                    if (t == 161 && l == 78)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 10 || picbx[1] == 10 || picbx[2] == 10 || picbx[3] == 10 || picbx[4] == 10 || picbx[5] == 10 || picbx[6] == 10 || picbx[7] == 10 || picbx[8] == 10 || picbx[9] == 10 || picbx[10] == 10 || picbx[11] == 10 || picbx[12] == 10 || picbx[13] == 10 || picbx[14] == 10 || picbx[15] == 10 || picbx[16] == 10 || picbx[17] == 10 || picbx[18] == 10 || picbx[19] == 10 || picbx[20] == 10 || picbx[21] == 10 || picbx[22] == 10 || picbx[23] == 10 || picbx[24] == 10 || picbx[25] == 10 || picbx[26] == 10 || picbx[27] == 10 || picbx[28] == 10 || picbx[29] == 10 || picbx[30] == 10 || picbx[31] == 10 || picbx[32] == 10 || picbx[33] == 10 || picbx[34] == 10 || picbx[35] == 10 || picbx[36] == 10 || picbx[37] == 10 || picbx[38] == 10 || picbx[39] == 10)
                    if (t == 228 && l == 279)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 11 || picbx[1] == 11 || picbx[2] == 11 || picbx[3] == 11 || picbx[4] == 11 || picbx[5] == 11 || picbx[6] == 11 || picbx[7] == 11 || picbx[8] == 11 || picbx[9] == 11 || picbx[10] == 11 || picbx[11] == 11 || picbx[12] == 11 || picbx[13] == 11 || picbx[14] == 11 || picbx[15] == 11 || picbx[16] == 11 || picbx[17] == 11 || picbx[18] == 11 || picbx[19] == 11 || picbx[20] == 11 || picbx[21] == 11 || picbx[22] == 11 || picbx[23] == 11 || picbx[24] == 11 || picbx[25] == 11 || picbx[26] == 11 || picbx[27] == 11 || picbx[28] == 11 || picbx[29] == 11 || picbx[30] == 11 || picbx[31] == 11 || picbx[32] == 11 || picbx[33] == 11 || picbx[34] == 11 || picbx[35] == 11 || picbx[36] == 11 || picbx[37] == 11 || picbx[38] == 11 || picbx[39] == 11)
                    if (t == 429 && l == 78)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 12 || picbx[1] == 12 || picbx[2] == 12 || picbx[3] == 12 || picbx[4] == 12 || picbx[5] == 12 || picbx[6] == 12 || picbx[7] == 12 || picbx[8] == 12 || picbx[9] == 12 || picbx[10] == 12 || picbx[11] == 12 || picbx[12] == 12 || picbx[13] == 12 || picbx[14] == 12 || picbx[15] == 12 || picbx[16] == 12 || picbx[17] == 12 || picbx[18] == 12 || picbx[19] == 12 || picbx[20] == 12 || picbx[21] == 12 || picbx[22] == 12 || picbx[23] == 12 || picbx[24] == 12 || picbx[25] == 12 || picbx[26] == 12 || picbx[27] == 12 || picbx[28] == 12 || picbx[29] == 12 || picbx[30] == 12 || picbx[31] == 12 || picbx[32] == 12 || picbx[33] == 12 || picbx[34] == 12 || picbx[35] == 12 || picbx[36] == 12 || picbx[37] == 12 || picbx[38] == 12 || picbx[39] == 12)
                    if (t == 496 && l == 413)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (elseif == false)
                    picgirl.Left -= 67;
            }
            if (e.KeyCode == Keys.Right)
            {
                location = picgirl.Location;
                int t = picgirl.Top;
                int l = picgirl.Left;
                l += 67;
                if (t == 27 && l == 547)///////////////////home
                {
                    level = "frmlvl3";
                    timer1.Stop();
                    Mymusic.controls.pause();
                    markstar3 = star;
                    this.Hide();
                    frmemtiyaz1 mark1 = new frmemtiyaz1();
                    mark1.levelmark = level;
                    mark1.checkmark = check3;
                    mark1.namemark = namelvl3;
                    mark1.starmark = markstar3;
                    mark1.ShowDialog();
                }

                else if (l == 614)//خارج از ضفخه
                {
                    elseif = true;
                    picgirl.Location = location;
                }
                else if (picbx[0] == 7 || picbx[1] == 7 || picbx[2] == 7 || picbx[3] == 7 || picbx[4] == 7 || picbx[5] == 7 || picbx[6] == 7 || picbx[7] == 7 || picbx[8] == 7 || picbx[9] == 7 || picbx[10] == 7 || picbx[11] == 7 || picbx[12] == 7 || picbx[13] == 7 || picbx[14] == 7 || picbx[15] == 7 || picbx[16] == 7 || picbx[17] == 7 || picbx[18] == 7 || picbx[19] == 7 || picbx[20] == 7 || picbx[21] == 7 || picbx[22] == 7 || picbx[23] == 7 || picbx[24] == 7 || picbx[25] == 7 || picbx[26] == 7 || picbx[27] == 7 || picbx[28] == 7 || picbx[29] == 7 || picbx[30] == 7 || picbx[31] == 7 || picbx[32] == 7 || picbx[33] == 7 || picbx[34] == 7 || picbx[35] == 7 || picbx[36] == 7 || picbx[37] == 7 || picbx[38] == 7 || picbx[39] == 7)
                    if (t == 362 && l == 145)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 8 || picbx[1] == 8 || picbx[2] == 8 || picbx[3] == 8 || picbx[4] == 8 || picbx[5] == 8 || picbx[6] == 8 || picbx[7] == 8 || picbx[8] == 8 || picbx[9] == 8 || picbx[10] == 8 || picbx[11] == 8 || picbx[12] == 8 || picbx[13] == 8 || picbx[14] == 8 || picbx[15] == 8 || picbx[16] == 8 || picbx[17] == 8 || picbx[18] == 8 || picbx[19] == 8 || picbx[20] == 8 || picbx[21] == 8 || picbx[22] == 8 || picbx[23] == 8 || picbx[24] == 8 || picbx[25] == 8 || picbx[26] == 8 || picbx[27] == 8 || picbx[28] == 8 || picbx[29] == 8 || picbx[30] == 8 || picbx[31] == 8 || picbx[32] == 8 || picbx[33] == 8 || picbx[34] == 8 || picbx[35] == 8 || picbx[36] == 8 || picbx[37] == 8 || picbx[38] == 8 || picbx[39] == 8)
                    if (t == 295 && l == 547)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 9 || picbx[1] == 9 || picbx[2] == 9 || picbx[3] == 9 || picbx[4] == 9 || picbx[5] == 9 || picbx[6] == 9 || picbx[7] == 9 || picbx[8] == 9 || picbx[9] == 9 || picbx[10] == 9 || picbx[11] == 9 || picbx[12] == 9 || picbx[13] == 9 || picbx[14] == 9 || picbx[15] == 9 || picbx[16] == 9 || picbx[17] == 9 || picbx[18] == 9 || picbx[19] == 9 || picbx[20] == 9 || picbx[21] == 9 || picbx[22] == 9 || picbx[23] == 9 || picbx[24] == 9 || picbx[25] == 9 || picbx[26] == 9 || picbx[27] == 9 || picbx[28] == 9 || picbx[29] == 9 || picbx[30] == 9 || picbx[31] == 9 || picbx[32] == 9 || picbx[33] == 9 || picbx[34] == 9 || picbx[35] == 9 || picbx[36] == 9 || picbx[37] == 9 || picbx[38] == 9 || picbx[39] == 9)
                    if (t == 161 && l == 78)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 10 || picbx[1] == 10 || picbx[2] == 10 || picbx[3] == 10 || picbx[4] == 10 || picbx[5] == 10 || picbx[6] == 10 || picbx[7] == 10 || picbx[8] == 10 || picbx[9] == 10 || picbx[10] == 10 || picbx[11] == 10 || picbx[12] == 10 || picbx[13] == 10 || picbx[14] == 10 || picbx[15] == 10 || picbx[16] == 10 || picbx[17] == 10 || picbx[18] == 10 || picbx[19] == 10 || picbx[20] == 10 || picbx[21] == 10 || picbx[22] == 10 || picbx[23] == 10 || picbx[24] == 10 || picbx[25] == 10 || picbx[26] == 10 || picbx[27] == 10 || picbx[28] == 10 || picbx[29] == 10 || picbx[30] == 10 || picbx[31] == 10 || picbx[32] == 10 || picbx[33] == 10 || picbx[34] == 10 || picbx[35] == 10 || picbx[36] == 10 || picbx[37] == 10 || picbx[38] == 10 || picbx[39] == 10)
                    if (t == 228 && l == 279)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 11 || picbx[1] == 11 || picbx[2] == 11 || picbx[3] == 11 || picbx[4] == 11 || picbx[5] == 11 || picbx[6] == 11 || picbx[7] == 11 || picbx[8] == 11 || picbx[9] == 11 || picbx[10] == 11 || picbx[11] == 11 || picbx[12] == 11 || picbx[13] == 11 || picbx[14] == 11 || picbx[15] == 11 || picbx[16] == 11 || picbx[17] == 11 || picbx[18] == 11 || picbx[19] == 11 || picbx[20] == 11 || picbx[21] == 11 || picbx[22] == 11 || picbx[23] == 11 || picbx[24] == 11 || picbx[25] == 11 || picbx[26] == 11 || picbx[27] == 11 || picbx[28] == 11 || picbx[29] == 11 || picbx[30] == 11 || picbx[31] == 11 || picbx[32] == 11 || picbx[33] == 11 || picbx[34] == 11 || picbx[35] == 11 || picbx[36] == 11 || picbx[37] == 11 || picbx[38] == 11 || picbx[39] == 11)
                    if (t == 429 && l == 78)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (picbx[0] == 12 || picbx[1] == 12 || picbx[2] == 12 || picbx[3] == 12 || picbx[4] == 12 || picbx[5] == 12 || picbx[6] == 12 || picbx[7] == 12 || picbx[8] == 12 || picbx[9] == 12 || picbx[10] == 12 || picbx[11] == 12 || picbx[12] == 12 || picbx[13] == 12 || picbx[14] == 12 || picbx[15] == 12 || picbx[16] == 12 || picbx[17] == 12 || picbx[18] == 12 || picbx[19] == 12 || picbx[20] == 12 || picbx[21] == 12 || picbx[22] == 12 || picbx[23] == 12 || picbx[24] == 12 || picbx[25] == 12 || picbx[26] == 12 || picbx[27] == 12 || picbx[28] == 12 || picbx[29] == 12 || picbx[30] == 12 || picbx[31] == 12 || picbx[32] == 12 || picbx[33] == 12 || picbx[34] == 12 || picbx[35] == 12 || picbx[36] == 12 || picbx[37] == 12 || picbx[38] == 12 || picbx[39] == 12)
                    if (t == 496 && l == 413)
                    {
                        box.controls.play();
                        picgirl.Location = location;
                        elseif = true;
                    }
                if (elseif == false)
                    picgirl.Left += 67;
            }
            for (int i = 0; i < 35; i++)
            {
                if (picbx[i] == 1)//عکس بمب 1
                    if (picgirl.Bounds.IntersectsWith(pbxbomb1.Bounds) == true)
                    {
                        bomb.controls.play();
                        if (pbxbomb1.Visible == true)
                        {
                            pbxbomb1.Visible = false;
                            markstar3 = star;
                            timer1.Stop();
                            level = "frmlvl3";
                            Mymusic.controls.pause();
                            this.Hide();
                            frmemtiyaz1 mark1 = new frmemtiyaz1();
                            mark1.levelmark = level;
                            mark1.checkmark = check3;
                            mark1.namemark = namelvl3;
                            mark1.starmark = markstar3;
                            mark1.ShowDialog();
                        }
                    }
                if (picbx[i] == 2)//عکس بمب 2
                    if (picgirl.Bounds.IntersectsWith(pbxbomb2.Bounds) == true)
                    {
                        bomb.controls.play();
                        if (pbxbomb2.Visible == true)
                        {
                            pbxbomb2.Visible = false;
                            markstar3 = star;
                            timer1.Stop();
                            level = "frmlvl3";
                            Mymusic.controls.pause();
                            this.Hide();
                            frmemtiyaz1 mark1 = new frmemtiyaz1();
                            mark1.levelmark = level;
                            mark1.checkmark = check3;
                            mark1.namemark = namelvl3;
                            mark1.starmark = markstar3;
                            mark1.ShowDialog();
                        }
                    }
                if (picbx[i] == 3)//عکس بمب3
                    if (picgirl.Bounds.IntersectsWith(pbxbomb3.Bounds) == true)
                    {
                        bomb.controls.play();
                        if (pbxbomb3.Visible == true)
                        {
                            pbxbomb3.Visible = false;
                            markstar3 = star;
                            level = "frmlvl3";
                            timer1.Stop();
                            Mymusic.controls.pause();
                            this.Hide();
                            frmemtiyaz1 mark1 = new frmemtiyaz1();
                            mark1.levelmark = level;
                            mark1.checkmark = check3;
                            mark1.namemark = namelvl3;
                            mark1.starmark = markstar3;
                            mark1.ShowDialog();
                        }
                    }
                if (picbx[i] == 4)//عکس بمب 4
                    if (picgirl.Bounds.IntersectsWith(pbxbomb4.Bounds) == true)
                    {
                        bomb.controls.play();
                        if (pbxbomb4.Visible == true)
                        {
                            pbxbomb4.Visible = false;
                            markstar3 = star;
                            level = "frmlvl3";
                            timer1.Stop();
                            Mymusic.controls.pause();
                            this.Hide();
                            frmemtiyaz1 mark1 = new frmemtiyaz1();
                            mark1.levelmark = level;
                            mark1.checkmark = check3;
                            mark1.namemark = namelvl3;
                            mark1.starmark = markstar3;
                            mark1.ShowDialog();
                        }
                    }
                if (picbx[i] == 5)//عکس بمب5
                    if (picgirl.Bounds.IntersectsWith(pbxbomb5.Bounds) == true)
                    {
                        bomb.controls.play();
                        if (pbxbomb5.Visible == true)
                        {
                            pbxbomb5.Visible = false;
                            markstar3 = star;
                            level = "frmlvl3";
                            timer1.Stop();
                            Mymusic.controls.pause();
                            this.Hide();
                            frmemtiyaz1 mark1 = new frmemtiyaz1();
                            mark1.levelmark = level;
                            mark1.checkmark = check3;
                            mark1.namemark = namelvl3;
                            mark1.starmark = markstar3;
                            mark1.ShowDialog();
                        }
                    }
                if (picbx[i] == 6)//عکس بمب 6
                    if (picgirl.Bounds.IntersectsWith(pbxbomb6.Bounds) == true)
                    {
                        bomb.controls.play();
                        if (pbxbomb6.Visible == true)
                        {
                            pbxbomb6.Visible = false;
                            markstar3 = star;
                            level = "frmlvl3";
                            timer1.Stop();
                            Mymusic.controls.pause();
                            this.Hide();
                            frmemtiyaz1 mark1 = new frmemtiyaz1();
                            mark1.levelmark = level;
                            mark1.checkmark = check3;
                            mark1.namemark = namelvl3;
                            mark1.starmark = markstar3;
                            mark1.ShowDialog();
                        }
                    }
                if (picbx[i] == 7)//عکس باکس1
                    if (picgirl.Bounds.IntersectsWith(pbxbox1.Bounds) == true)
                    {
                        picgirl.Location = location;
                    }
                if (picbx[i] == 8)//عکس باکس 2
                    if (picgirl.Bounds.IntersectsWith(pbxbox2.Bounds) == true)
                    {
                        picgirl.Location = location;
                    }
                if (picbx[i] == 9)//عکس باکس 3
                    if (picgirl.Bounds.IntersectsWith(pbxbox3.Bounds) == true)
                    {
                        picgirl.Location = location;
                    }
                if (picbx[i] == 10)//عکس باکس 4
                    if (picgirl.Bounds.IntersectsWith(pbxbox4.Bounds) == true)
                    {
                        picgirl.Location = location;
                    }
                if (picbx[i] == 11)//عکس باکس 5
                    if (picgirl.Bounds.IntersectsWith(pbxbox5.Bounds) == true)
                    {
                        picgirl.Location = location;
                    }
                if (picbx[i] == 12)//عکس باکس 6
                    if (picgirl.Bounds.IntersectsWith(pbxbox6.Bounds) == true)
                    {
                        picgirl.Location = location;
                    }
                if (picbx[i] == 13)//عکس مضر 1
                    if (picgirl.Bounds.IntersectsWith(pbxmozer1.Bounds) == true)
                    {
                        if (pbxmozer1.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer1.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 14)//عکس مضر 2
                    if (picgirl.Bounds.IntersectsWith(pbxmozer2.Bounds) == true)
                    {
                        if (pbxmozer2.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer2.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 15)//عکس مضر 3
                    if (picgirl.Bounds.IntersectsWith(pbxmozer3.Bounds) == true)
                    {
                        if (pbxmozer3.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer3.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 16)//عکس مضر 4
                    if (picgirl.Bounds.IntersectsWith(pbxmozer4.Bounds) == true)
                    {
                        if (pbxmozer4.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer4.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 17)//عکس مضر 5
                    if (picgirl.Bounds.IntersectsWith(pbxmozer5.Bounds) == true)
                    {
                        if (pbxmozer5.Visible == true)
                        {
                            lblphone1.Visible = true;
                            txtphone1.Visible = true;
                            mozer.controls.play();
                            picgirl.Enabled = false;
                            if (btmphone == false)
                                timer2.Start();
                            btmphone = true;
                            btmphone = false;
                            lblphone1.Visible = false;
                            txtphone1.Visible = false;
                            pbxmozer6.Visible = false;
                            picgirl.Enabled = true;
                            star--;
                        }
                    }
                if (picbx[i] == 18)//عکس مضر 6
                    if (picgirl.Bounds.IntersectsWith(pbxmozer6.Bounds) == true)
                    {
                        if (pbxmozer6.Visible == true)
                        {
                            lblphone2.Visible = true;
                            txtphone2.Visible = true;
                            mozer.controls.play();
                            picgirl.Enabled = false;
                            if (btmphone == false)
                                while (sanie <= 50)
                                    lblphone2.Text = (sanie++).ToString();
                            btmphone = true;
                            btmphone = false;
                            lblphone2.Visible = false;
                            txtphone2.Visible = false;
                            pbxmozer6.Visible = false;
                            picgirl.Enabled = true;
                            star--;
                        }
                    }
                if (picbx[i] == 19)//عکس مضر 7
                    if (picgirl.Bounds.IntersectsWith(pbxmozer7.Bounds) == true)
                    {
                        if (pbxmozer7.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer6.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 20)//عکس مضر 8
                    if (picgirl.Bounds.IntersectsWith(pbxmozer8.Bounds) == true)
                    {
                        if (pbxmozer8.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer8.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 21)//عکس مضر 9
                    if (picgirl.Bounds.IntersectsWith(pbxmozer9.Bounds) == true)
                    {
                        if (pbxmozer9.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer9.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 22)//عکس مضر10
                    if (picgirl.Bounds.IntersectsWith(pbxmozer10.Bounds) == true)
                    {
                        if (pbxmozer10.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer10.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 23)//عکس مضر11
                    if (picgirl.Bounds.IntersectsWith(pbxmozer11.Bounds) == true)
                    {
                        if (pbxmozer11.Visible == true)
                        {
                            mozer.controls.play();
                            pbxmozer11.Visible = false;
                            star--;
                        }
                    }
                if (picbx[i] == 24)//عکس مفید 1
                    if (picgirl.Bounds.IntersectsWith(pbxmofid1.Bounds) == true)
                    {
                        if (pbxmofid1.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid1.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 25)//عکس مفید 2
                    if (picgirl.Bounds.IntersectsWith(pbxmofid2.Bounds) == true)
                    {
                        if (pbxmofid2.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid2.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 26)//عکس مفید 3
                    if (picgirl.Bounds.IntersectsWith(pbxmofid3.Bounds) == true)
                    {
                        if (pbxmofid3.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid3.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 27)//عکس مفید 4
                    if (picgirl.Bounds.IntersectsWith(pbxmofid4.Bounds) == true)
                    {
                        if (pbxmofid4.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid4.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 28)//عکس مفید 5
                    if (picgirl.Bounds.IntersectsWith(pbxmofid5.Bounds) == true)
                    {
                        if (pbxmofid5.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid5.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 29)//عکس مفید 6
                    if (picgirl.Bounds.IntersectsWith(pbxmofid6.Bounds) == true)
                    {
                        if (pbxmofid6.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid6.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 30)//عکس مفید 7
                    if (picgirl.Bounds.IntersectsWith(pbxmofid7.Bounds) == true)
                    {
                        if (pbxmofid7.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid7.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 31)//عکس مفید 8
                    if (picgirl.Bounds.IntersectsWith(pbxmofid8.Bounds) == true)
                    {
                        if (pbxmofid8.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid8.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 32)//عکس مفید 9
                    if (picgirl.Bounds.IntersectsWith(pbxmofid9.Bounds) == true)
                    {
                        if (pbxmofid9.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid9.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 33)//عکس مفید10
                    if (picgirl.Bounds.IntersectsWith(pbxmofid10.Bounds) == true)
                    {
                        if (pbxmofid10.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid10.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 34)//عکس مفید11
                    if (picgirl.Bounds.IntersectsWith(pbxmofid11.Bounds) == true)
                    {
                        if (pbxmofid11.Visible == true)
                        {
                            mofid.controls.play();
                            pbxmofid11.Visible = false;
                            star++;
                        }
                    }
                if (picbx[i] == 35)//عکس ستاره 1
                    if (picgirl.Bounds.IntersectsWith(pbxstar1.Bounds) == true)
                    {
                        if (pbxstar1.Visible == true)
                        {
                            setare.controls.play();
                            pbxstar1.Visible = false;
                            star += 2;
                        }
                    }
                if (picbx[i] == 36)//عکس ستاره 2
                    if (picgirl.Bounds.IntersectsWith(pbxstar2.Bounds) == true)
                    {
                        if (pbxstar2.Visible == true)
                        {
                            setare.controls.play();
                            pbxstar2.Visible = false;
                            star += 2;
                        }
                    }
                if (picbx[i] == 37)//عکس ستاره 3
                    if (picgirl.Bounds.IntersectsWith(pbxstar3.Bounds) == true)
                    {
                        if (pbxstar3.Visible == true)
                        {
                            setare.controls.play();
                            pbxstar3.Visible = false;
                            star += 2;
                        }
                    }
                if (picbx[i] == 38)//عکس ستاره 4
                    if (picgirl.Bounds.IntersectsWith(pbxstar4.Bounds) == true)
                    {
                        if (pbxstar4.Visible == true)
                        {
                            setare.controls.play();
                            pbxstar4.Visible = false;
                            star += 2;
                        }
                    }
                if (picbx[i] == 39)//عکس ستاره 5
                    if (picgirl.Bounds.IntersectsWith(pbxstar5.Bounds) == true)
                    {
                        if (pbxstar5.Visible == true)
                        {
                            setare.controls.play();
                            pbxstar5.Visible = false;
                            star += 2;
                        }
                    }

            }
            foreach (object o in panel1.Controls)
                if (o is PictureBox)
                {
                    PictureBox p = (PictureBox)o;
                    p.Visible = false;
                }
            for (int b = 1; b <= star; b++)
            {
                string name = "picstar" + b.ToString();
                switch (name)
                {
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
                    case "picstar9":
                        picstar9.Visible = true;
                        break;
                    case "picstar10":
                        picstar10.Visible = true;
                        break;
                    case "picstar11":
                        picstar11.Visible = true;
                        break;
                    case "picstar12":
                        picstar12.Visible = true;
                        break;
                    case "picstar13":
                        picstar13.Visible = true;
                        break;
                    case "picstar14":
                        picstar14.Visible = true;
                        break;
                    case "picstar15":
                        picstar15.Visible = true;
                        break;
                    case "picstar16":
                        picstar16.Visible = true;
                        break;
                    case "picstar17":
                        picstar17.Visible = true;
                        break;
                    case "picstar18":
                        picstar18.Visible = true;
                        break;
                    case "picstar19":
                        picstar19.Visible = true;
                        break;
                }
            }
        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {
            Mymusic.controls.stop();
            Mymusic.controls.play();
            picgirl.Location = flocation;
            /*     foreach (object ob in this.Controls)
                     if (ob is PictureBox)
                     {
                         PictureBox pj = (PictureBox)ob;
                         pj.Visible = false;
                     }*/
            foreach (object o in panel1.Controls)
                if (o is PictureBox)
                {
                    PictureBox p = (PictureBox)o;
                    p.Visible = false;
                }
            for (int b = 1; b <= star; b++)
            {
                string name = "picstar" + b.ToString();
                switch (name)
                {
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
                    case "picstar9":
                        picstar9.Visible = true;
                        break;
                    case "picstar10":
                        picstar10.Visible = true;
                        break;
                    case "picstar11":
                        picstar11.Visible = true;
                        break;
                    case "picstar12":
                        picstar12.Visible = true;
                        break;
                    case "picstar13":
                        picstar13.Visible = true;
                        break;
                    case "picstar14":
                        picstar14.Visible = true;
                        break;
                    case "picstar15":
                        picstar15.Visible = true;
                        break;
                    case "picstar16":
                        picstar16.Visible = true;
                        break;
                    case "picstar17":
                        picstar17.Visible = true;
                        break;
                    case "picstar18":
                        picstar18.Visible = true;
                        break;
                    case "picstar19":
                        picstar19.Visible = true;
                        break;
                }
            }
            star = 1;
            if (check3 == 1)
                picgirl.Image = Properties.Resources.girlw2;
            if (check3 == 2)
                picgirl.Image = Properties.Resources.boy3;
            /*     picgirl.Visible = true;
                 pictureBox1.Visible = true;
                 pictureBox2.Visible = true;*/

            for (int i = 0; i < 39; i++)//رندم 5  عدد واس تصویر باکس عکس
            {
                adad_pic = rnd.Next(1, 40);
                for (int c = 0; c < picbx.Length; c++)//جلوگیری از تکراری بود رندم ها 
                    if (adad_pic == picbx[c])
                        adad_pic = 0;

                //تعیین عکس ها 
                if (adad_pic == 1)
                {
                    pbxbomb1.Image = Properties.Resources.bomb;
                    pbxbomb1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 2)
                {
                    pbxbomb2.Image = Properties.Resources.bomb;
                    pbxbomb2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 3)
                {
                    pbxbomb3.Image = Properties.Resources.bomb;
                    pbxbomb3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 4)
                {
                    pbxbomb4.Image = Properties.Resources.bomb;
                    pbxbomb4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 5)
                {
                    pbxbomb5.Image = Properties.Resources.bomb;
                    pbxbomb5.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 6)
                {
                    pbxbomb6.Image = Properties.Resources.bomb;
                    pbxbomb6.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 7)
                {
                    pbxbox1.Image = Properties.Resources.box3;
                    pbxbox1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 8)
                {
                    pbxbox2.Image = Properties.Resources.box3;
                    pbxbox2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 9)
                {
                    pbxbox3.Image = Properties.Resources.box3;
                    pbxbox3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 10)
                {
                    pbxbox4.Image = Properties.Resources.box3;
                    pbxbox4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 11)
                {
                    pbxbox5.Image = Properties.Resources.box3;
                    pbxbox5.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 12)
                {
                    pbxbox6.Image = Properties.Resources.box3;
                    pbxbox6.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 13)
                {
                    pbxmozer1.Image = Properties.Resources.donat;
                    pbxmozer1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 14)
                {
                    pbxmozer2.Image = Properties.Resources.estake;
                    pbxmozer2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 15)
                {
                    pbxmozer3.Image = Properties.Resources.hamberger;
                    pbxmozer3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 16)
                {
                    pbxmozer4.Image = Properties.Resources.icecream;
                    pbxmozer4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 17)
                {
                    pbxmozer5.Image = Properties.Resources.phone;
                    pbxmozer5.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 18)
                {
                    pbxmozer6.Image = Properties.Resources.phone;
                    pbxmozer6.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 19)
                {
                    pbxmozer7.Image = Properties.Resources.sigar;
                    pbxmozer7.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 20)
                {
                    pbxmozer8.Image = Properties.Resources.shokolat;
                    pbxmozer8.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 21)
                {
                    pbxmozer9.Image = Properties.Resources.pitza;
                    pbxmozer9.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 22)
                {
                    pbxmozer10.Image = Properties.Resources.potato;
                    pbxmozer10.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 23)
                {
                    pbxmozer11.Image = Properties.Resources.pofac;
                    pbxmozer11.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 24)
                {
                    pbxmofid1.Image = Properties.Resources.apple2;
                    pbxmofid1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 25)
                {
                    pbxmofid2.Image = Properties.Resources.bread;
                    pbxmofid2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 26)
                {
                    pbxmofid3.Image = Properties.Resources.egg;
                    pbxmofid3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 27)
                {
                    pbxmofid4.Image = Properties.Resources.estrowberi;
                    pbxmofid4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 28)
                {
                    pbxmofid5.Image = Properties.Resources.zorat;
                    pbxmofid5.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 29)
                {
                    pbxmofid6.Image = Properties.Resources.lobia;
                    pbxmofid6.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 30)
                {
                    pbxmofid7.Image = Properties.Resources.kalam;
                    pbxmofid7.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 31)
                {
                    pbxmofid8.Image = Properties.Resources.salad2;
                    pbxmofid8.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 32)
                {
                    pbxmofid9.Image = Properties.Resources.milk;
                    pbxmofid9.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 33)
                {
                    pbxmofid10.Image = Properties.Resources.havig;
                    pbxmofid10.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 34)
                {
                    pbxmofid11.Image = Properties.Resources.mashroom;
                    pbxmofid11.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 35)
                {
                    pbxstar1.Image = Properties.Resources.star2;
                    pbxstar1.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 36)
                {
                    pbxstar2.Image = Properties.Resources.star2;
                    pbxstar2.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 37)
                {
                    pbxstar3.Image = Properties.Resources.star2;
                    pbxstar3.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 38)
                {
                    pbxstar4.Image = Properties.Resources.star2;
                    pbxstar4.Visible = true;
                    picbx[i] = adad_pic;
                }
                if (adad_pic == 39)
                {
                    pbxstar5.Image = Properties.Resources.star2;
                    pbxstar5.Visible = true;
                    picbx[i] = adad_pic;
                }
            }
        }
        bool btmphone = false;
        int sanie;
        private void timer2_Tick()
        {
            while (sanie <= 10)
                lblphone1.Text = (sanie++).ToString();
        }
    }
}
