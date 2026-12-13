using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using static System.Windows.Forms.DataFormats;

namespace WinTrack
{
    public partial class Form1 : Form
    {
        private string labelsPath = @"D:\WinTrack\w.txt";
        private string savePath1 = @"D:\WinTrack\save1.txt";
        private string savePath2 = @"D:\WinTrack\save2.txt";
        private HashSet<string> save1 = new HashSet<string>();
        private HashSet<string> save2 = new HashSet<string>();
        public Form1()
        {
            InitializeComponent();
            string[] lines = File.ReadAllLines(@"D:\WinTrack\w.txt");
            if (File.Exists(savePath1)) save1 = new HashSet<string>(File.ReadAllLines(savePath1));
            if (File.Exists(savePath2)) save2 = new HashSet<string>(File.ReadAllLines(savePath2));

            flowLayoutPanel1.SuspendLayout();
            int callbackID = WinSelect.senderID;
            int startID = 0;
            int endID = 2017;
            if (callbackID == 1) // Windows 1.0
            {
                startID = 0;
                endID = 15;
            }
            else if (callbackID == 2) // Windows 2.0
            {
                startID = 16;
                endID = 42;
            }
            else if (callbackID == 3) // Windows 3.0
            {
                startID = 43;
                endID = 64;
            }
            else if (callbackID == 4) // Windows 3.1
            {
                startID = 65;
                endID = 105;
            }
            else if (callbackID == 5) // Windows 95
            {
                startID = 106;
                endID = 197;
            }
            else if (callbackID == 6) // Windows 98
            {
                startID = 198;
                endID = 284;
            }
            else if (callbackID == 7) // Windows ME
            {
                startID = 285;
                endID = 317;
            }
            else if (callbackID == 8) // Windows Neptune
            {
                startID = 318;
                endID = 318;
            }
            else if (callbackID == 9) // Windows XP
            {
                startID = 319;
                endID = 414;
            }
            else if (callbackID == 10) // Windows Vista
            {
                startID = 415;
                endID = 561;
            }
            else if (callbackID == 11) // Windows 7
            {
                startID = 562;
                endID = 627;
            }
            else if (callbackID == 12) // Windows 8
            {
                startID = 628;
                endID = 874;
            }
            else if (callbackID == 13) // Windows 8.1
            {
                startID = 875;
                endID = 929;
            }
            else if (callbackID == 14) // Windows 10 1/2
            {
                startID = 930;
                endID = 1263;
            }
            else if (callbackID == 15) // Windows 11
            {
                startID = 1597;
                endID = 2017;
            }
            else if (callbackID == 16) // Windows 10 2/2
            {
                startID = 1264;
                endID = 1596;
            }
            for (int i = startID; i < endID + 1; i++)
                {
                    Button button = new Button();
                    button.Width = flowLayoutPanel1.ClientSize.Width - 25;
                    button.Height = 50;
                    button.Text = lines[i];
                    button.Tag = i;
                ApplyState(button, i.ToString());
                button.MouseDown += button1_MouseDown;

                    flowLayoutPanel1.Controls.Add(button);
                }
            flowLayoutPanel1.ResumeLayout();
            WinSelect existingForm = Application.OpenForms.OfType<WinSelect>().FirstOrDefault();
        }

        private void button1_MouseDown(object sender, MouseEventArgs e)
        {
            Button clickedButton = (Button)sender;
            string id = clickedButton.Tag.ToString();
            if (e.Button == MouseButtons.Left)
            {
                if (!save1.Add(id)) save1.Remove(id);
                File.WriteAllLines(savePath1, save1);

            }
            else if (e.Button == MouseButtons.Right)
            {
                if (!save2.Add(id)) save2.Remove(id);
                File.WriteAllLines(savePath2, save2);
                clickedButton.BackColor = Color.Red;
                clickedButton.ForeColor = Color.White;
            }
            ApplyState(clickedButton, id);

        }
        private void ApplyState(Button button, string id)
        {
            if (save1.Contains(id) && save2.Contains(id))
            {
                button.BackColor = SystemColors.Control;
            }
            else if (save1.Contains(id))
            {
                button.BackColor = Color.Green;
                button.ForeColor = Color.White;
            }
            else if (save2.Contains(id))
            {
                button.BackColor = Color.Red;
                button.ForeColor = Color.White;
            }
            else
            {
                button.BackColor = SystemColors.Control;
            }
        }
    }
}
