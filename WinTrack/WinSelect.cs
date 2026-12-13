using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WinTrack
{
    public partial class WinSelect : Form
    {
        static public int senderID = 0;
        public WinSelect()
        {
            InitializeComponent();
        }

        private void WinSelect_Load(object sender, EventArgs e)
        {

        }

        private void w1_Click(object sender, EventArgs e)
        {
            senderID = 1;
            Form1 main = new Form1();
            main.Show();

        }

        private void wxp_Click(object sender, EventArgs e)
        {
            senderID = 9;
            Form1 main = new Form1();
            main.Show();
        }

        private void w2_Click(object sender, EventArgs e)
        {
            senderID = 2;
            Form1 main = new Form1();
            main.Show();
        }

        private void wv_Click(object sender, EventArgs e)
        {
            senderID = 10;
            Form1 main = new Form1();
            main.Show();
        }

        private void w3_Click(object sender, EventArgs e)
        {
            senderID = 3;
            Form1 main = new Form1();
            main.Show();
        }

        private void w7_Click(object sender, EventArgs e)
        {
            senderID = 11;
            Form1 main = new Form1();
            main.Show();
        }

        private void w31_Click(object sender, EventArgs e)
        {
            senderID = 4;
            Form1 main = new Form1();
            main.Show();
        }

        private void w8_Click(object sender, EventArgs e)
        {
            senderID = 12;
            Form1 main = new Form1();
            main.Show();
        }

        private void w95_Click(object sender, EventArgs e)
        {
            senderID = 5;
            Form1 main = new Form1();
            main.Show();
        }

        private void w81_Click(object sender, EventArgs e)
        {
            senderID = 13;
            Form1 main = new Form1();
            main.Show();
        }

        private void w98_Click(object sender, EventArgs e)
        {
            senderID = 6;
            Form1 main = new Form1();
            main.Show();
        }

        private void w10_Click(object sender, EventArgs e)
        {
            senderID = 14;
            Form1 main = new Form1();
            main.Show();
        }

        private void wme_Click(object sender, EventArgs e)
        {
            senderID = 7;
            Form1 main = new Form1();
            main.Show();
        }

        private void w11_Click(object sender, EventArgs e)
        {
            senderID = 15;
            Form1 main = new Form1();
            main.Show();
        }

        private void wn_Click(object sender, EventArgs e)
        {
            senderID = 8;
            Form1 main = new Form1();
            main.Show();
        }

        private void w102_Click(object sender, EventArgs e)
        {
            senderID = 16;
            Form1 main = new Form1();
            main.Show();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            About about = new About();
            about.Show();
        }
    }
}
