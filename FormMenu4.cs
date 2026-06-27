using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace H13fenasallite
{
    public partial class FormMenu4 : Form
    {
        public FormMenu4()
        {
            InitializeComponent();
        }
        private void buyuk(Control x)
        {
            x.Width += 10;
            x.Height += 10;
        }
        private void kucuk(Control x)
        {
            x.Width -= 10;
            x.Height -= 10;
        }

        private void buttonBuyuk_Click(object sender, EventArgs e)
        {
            Control secilenNesne = null;
            if (comboBox1.SelectedIndex == 0) secilenNesne = label1;
            else if (comboBox1.SelectedIndex == 1) secilenNesne = panel1;
            else if (comboBox1.SelectedIndex == 2) secilenNesne = pictureBox1;

            if (secilenNesne != null)
            {
                buyuk(secilenNesne);
            }
            else
            {
                MessageBox.Show("Lütfen listeden geçerli bir nesne seçin!");
            }

        }

        private void buttonKucuk_Click(object sender, EventArgs e)
        {
            Control secilenNesne = null;
            if (comboBox1.SelectedIndex == 0) secilenNesne = label1;
            else if (comboBox1.SelectedIndex == 1) secilenNesne = panel1;
            else if (comboBox1.SelectedIndex == 2) secilenNesne = pictureBox1;

            if (secilenNesne != null)
            {
                kucuk(secilenNesne);
            }
            else
            {
                MessageBox.Show("Lütfen listeden geçerli bir nesne seçin!");
            }
        }
        private Color renkDondur()
        {
            Random rnd = new Random();
            int sayi = rnd.Next(0, 256);
            int sayi1 = rnd.Next(0, 256);
            int sayi2 = rnd.Next(0, 256);
            Color renk = Color.FromArgb(sayi, sayi1, sayi2);
            return renk;
        }
        private void button1_Click(object sender, EventArgs e)
        {
            groupBox1.BackColor = renkDondur();
        }
    }
}
