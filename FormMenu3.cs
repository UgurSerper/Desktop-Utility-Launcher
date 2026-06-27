using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace H13fenasallite
{
    public partial class FormMenu3 : Form
    {
        double ilksayi;
        string islem;
        public FormMenu3()
        {
            InitializeComponent();
        }
        public double Hesapla(double s1, double s2, string secilenIslem)
        {
            switch (secilenIslem)
            {
                case "+": return s1 + s2;
                case "-": return s1 - s2;
                case "*": return s1 * s2;
                case "/": return s1 / s2;
                case "^": return Math.Pow(s1, s2);
                case "%": return s1 % s2;
                default: return 0;
            }
        }
        public double KaresiniAlma(double s1)
        {
            return Math.Pow((double)s1, 2);
        }

        public double KarekokAlma(double s1)
        {
            return Math.Sqrt((double)s1);
        }

        public double FaktoriyelAlma(double s1)
        {
            if (s1 == 0) return 1;
            double toplam = 1;
            for (int i = 1; i <= s1; i++)
            {
                toplam = toplam * i;
            }
            return toplam;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            textBox1.Text += "1";
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox1.Text += "2";
        }

        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Text += "3";
        }

        private void button4_Click(object sender, EventArgs e)
        {
            textBox1.Text += "4";
        }

        private void button5_Click(object sender, EventArgs e)
        {
            textBox1.Text += "5";
        }

        private void button6_Click(object sender, EventArgs e)
        {
            textBox1.Text += "6";
        }

        private void button7_Click(object sender, EventArgs e)
        {
            textBox1.Text += "7";
        }

        private void button8_Click(object sender, EventArgs e)
        {
            textBox1.Text += "8";
        }

        private void button9_Click(object sender, EventArgs e)
        {
            textBox1.Text += "9";
        }

        private void button0_Click(object sender, EventArgs e)
        {
            textBox1.Text += "0";
        }

        private void buttonArti_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)) return;
            ilksayi = Convert.ToDouble(textBox1.Text);
            islem = "+";
            labelSonuc.Text = textBox1.Text + "+";
            textBox1.Clear();
        }

        private void buttonEksi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)) return;
            ilksayi = Convert.ToDouble(textBox1.Text);
            islem = "-";
            labelSonuc.Text = textBox1.Text + "-";
            textBox1.Clear();
        }

        private void buttonCarpi_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)) return;
            ilksayi = Convert.ToDouble(textBox1.Text);
            islem = "*";
            labelSonuc.Text = textBox1.Text + "*";
            textBox1.Clear();
        }

        private void buttonBolme_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)) return;
            ilksayi = Convert.ToDouble(textBox1.Text);
            islem = "/";
            labelSonuc.Text = textBox1.Text + "/";
            textBox1.Clear();
        }

        private void buttonVirgul_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                textBox1.Text = "0,";
            }

            else if (!textBox1.Text.Contains(","))
            {
                textBox1.Text += ",";
            }
        }

        private void buttonEsittir_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text)) return;
            double ikincisayi = Convert.ToDouble(textBox1.Text);
            if (islem == "/" && ikincisayi == 0)
            {
                MessageBox.Show("Bir sayı 0'a bölünemez!");
                return;
            }
            double sonuc = Hesapla(ilksayi, ikincisayi, islem);

            textBox1.Text = sonuc.ToString();
            labelSonuc.Text = sonuc.ToString();
        }

        private void buttonMod_Click(object sender, EventArgs e)
        {
            ilksayi = Convert.ToDouble(textBox1.Text);
            islem = "%";
            labelSonuc.Text = textBox1.Text + "%";
            textBox1.Clear();
        }

        private void buttonKuvvet_Click(object sender, EventArgs e)
        {
            ilksayi = Convert.ToDouble(textBox1.Text);
            islem = "^";
            labelSonuc.Text = textBox1.Text + "^";
            textBox1.Clear();
        }

        private void buttonKare_Click(object sender, EventArgs e)
        {
            double sayi = Convert.ToDouble(textBox1.Text);
            textBox1.Text = KaresiniAlma(sayi).ToString();
            labelSonuc.Text = sayi + " karesi";
        }

        private void buttonKarekok_Click(object sender, EventArgs e)
        {
            double sayi = Convert.ToDouble(textBox1.Text);
            textBox1.Text = KarekokAlma(sayi).ToString(); // KarekokAlma'yı çağır
            labelSonuc.Text = "√" + sayi;
        }

        private void buttonFakt_Click(object sender, EventArgs e)
        {
            double sayi = Convert.ToDouble(textBox1.Text);
            textBox1.Text = FaktoriyelAlma(sayi).ToString();
            labelSonuc.Text = sayi + "!";
        }

        private void buttonArtiEksi_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(textBox1.Text))
            {
                double sayi = Convert.ToDouble(textBox1.Text);
                sayi *= -1;
                textBox1.Text = sayi.ToString();
            }
        }

        private void buttonSilme_Click(object sender, EventArgs e)
        {
            if (textBox1.Text.Length > 0)
            {
                textBox1.Text = textBox1.Text.Remove(textBox1.Text.Length - 1);
            }
        }

        private void buttonCE_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
        }

        private void buttonC_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            labelSonuc.Text = "";
            ilksayi = 0;
            islem = "";
        }

        private void FormMenu3_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) buttonEsittir.PerformClick();
            if (e.KeyCode == Keys.Back) buttonSilme.PerformClick();
            if (e.KeyCode == Keys.D1 || e.KeyCode == Keys.NumPad1) textBox1.Text += "1";
            if (e.KeyCode == Keys.D2 || e.KeyCode == Keys.NumPad2) textBox1.Text += "2";
            if (e.KeyCode == Keys.D3 || e.KeyCode == Keys.NumPad3) textBox1.Text += "3";
            if (e.KeyCode == Keys.D4 || e.KeyCode == Keys.NumPad4) textBox1.Text += "4";
            if (e.KeyCode == Keys.D5 || e.KeyCode == Keys.NumPad5) textBox1.Text += "5";
            if (e.KeyCode == Keys.D6 || e.KeyCode == Keys.NumPad6) textBox1.Text += "6";
            if (e.KeyCode == Keys.D7 || e.KeyCode == Keys.NumPad7) textBox1.Text += "7";
            if (e.KeyCode == Keys.D8 || e.KeyCode == Keys.NumPad8) textBox1.Text += "8";
            if (e.KeyCode == Keys.D9 || e.KeyCode == Keys.NumPad9) textBox1.Text += "9";
            if (e.KeyCode == Keys.Add || (e.Shift && e.KeyCode == Keys.Oemplus)) buttonArti.PerformClick();
            if (e.KeyCode == Keys.Subtract || e.KeyCode == Keys.OemMinus) buttonEksi.PerformClick();
            if (e.KeyCode == Keys.Multiply) buttonCarpi.PerformClick();
            if (e.KeyCode == Keys.Divide) buttonBolme.PerformClick();
        }

        private void FormMenu3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != ','))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == ',') && ((sender as TextBox).Text.IndexOf(',') > -1))
            {
                e.Handled = true;
            }
        }
    }
}
