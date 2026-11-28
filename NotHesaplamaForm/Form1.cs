using System;
using System.Windows.Forms;

namespace NotHesaplamaForm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }




        private void button1_Click(object sender, EventArgs e)
        {
            if (double.TryParse(textBox1.Text, out double vize) && double.TryParse(textBox2.Text, out double final))
            {
                double ortalama = (vize * 0.40) + (final * 0.60);
                string durum = (ortalama >= 60 && final >= 50) ? "Geçti" : "Kaldı";
                string harf = ortalama >= 85 ? "AA" : (ortalama >= 70 ? "BB" : (ortalama >= 60 ? "CC" : "FF"));

                label1.Text = $"Ortalama: {ortalama:F2} ({harf}) - Durum: {durum}";
            }
            else
            {
                MessageBox.Show("Lütfen vize ve final için geçerli sayısal değerler girin.", "Uyarı");
            }
        }

    }
}