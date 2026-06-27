using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Reflection.Emit;
using System.Text;
using System.Windows.Forms;

namespace H13fenasallite
{
    public partial class FormMenu1 : Form
    {
        int dakika = 0, saniye = 0, salise = 0;
        public FormMenu1()
        {
            InitializeComponent();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            salise++;
            if (salise == 100)
            {
                salise = 0;
                saniye++;
            }
            if (saniye == 60)
            {
                salise = 0;
                dakika++;
            }

            labelSayac.Text = dakika.ToString("D2") + " : " + saniye.ToString("D2") + " : " + salise.ToString("D2");
        }

        private void buttonBasla_Click(object sender, EventArgs e)
        {
            timer1.Start();
        }

        private void buttonDurdur_Click(object sender, EventArgs e)
        {
            timer1.Stop();
        }

        private void buttonSifirla_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            dakika = 0;
            saniye = 0;
            salise = 0;
            labelSayac.Text = "00 : 00 : 00";
            listBox1.Items.Clear();
        }

        private void buttonTur_Click(object sender, EventArgs e)
        {
            listBox1.Items.Add(labelSayac.Text);
        }
    }
}
