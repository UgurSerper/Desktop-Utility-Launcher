using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace H13fenasallite
{
    public partial class FormMenu2 : Form
    {
        int araba1SolaUzaklik, araba2SolaUzaklik, araba3SolaUzaklik;
        Random rastgele = new Random();
        public FormMenu2()
        {
            InitializeComponent();
        }
        private void YarisiSifirla()
        {
            pictureBox1.Left = 0;
            pictureBox2.Left = 0;
            pictureBox3.Left = 0;
            timer1.Enabled = false;
            button1.Enabled = true;
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            pictureBox1.Left += rastgele.Next(5, 20);
            pictureBox2.Left += rastgele.Next(5, 20);
            pictureBox3.Left += rastgele.Next(5, 20);

            if (pictureBox1.Right >= pictureBox4.Left)
            {
                timer1.Stop();
                MessageBox.Show("Yarisi 1.araba kazandi.");
                YarisiSifirla();
            }
            if (pictureBox2.Right >= pictureBox4.Left)
            {
                timer1.Stop();
                MessageBox.Show("Yarisi 2.araba kazandi.");
                YarisiSifirla();
            }
            if (pictureBox3.Right >= pictureBox4.Left)
            {
                timer1.Stop();
                MessageBox.Show("Yarisi 3.araba kazandi.");
                YarisiSifirla();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            button1.Enabled = false;
            timer1.Start();
        }

        private void FormMenu2_Load(object sender, EventArgs e)
        {
            araba1SolaUzaklik = pictureBox1.Left;
            araba2SolaUzaklik = pictureBox2.Left;
            araba3SolaUzaklik = pictureBox3.Left;
        }
    }
}
