using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace At_Yarışı
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        Random rastgele = new Random();
        int bakiye = 1000; // Başlangıç parası
        int yatirilanBahis = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            lblBakiye.Text = "Bakiye: " + bakiye + " TL";
            cmbAtSec.Items.Add("1. At (Şahbatur)");
            cmbAtSec.Items.Add("2. At (Gülbatur)");
            cmbAtSec.Items.Add("3. At (Rüzgar)");
            cmbAtSec.SelectedIndex = 0;
        }

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            yatirilanBahis = Convert.ToInt32(txtBahis.Text);

            if (yatirilanBahis > bakiye || yatirilanBahis <= 0)
            {
                MessageBox.Show("Geçersiz bahis tutarı! Bakiyeni kontrol et.");
                return;
            }

            bakiye -= yatirilanBahis;
            lblBakiye.Text = "Bakiye: " + bakiye + " TL";
            timer1.Interval = 50;
            timer1.Start();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Atlar her adımda rastgele hızlanır (5 ile 20 piksel arası)
            pictureBox1.Left += rastgele.Next(5, 21);
            pictureBox2.Left += rastgele.Next(5, 21);
            pictureBox3.Left += rastgele.Next(5, 21);

            // Canlı spiker kontrolü
            if (pictureBox1.Left > pictureBox2.Left && pictureBox1.Left > pictureBox3.Left)
                lblSpiker.Text = "Spiker: 1. At Şahbatur liderliği ele geçirdi!";
            else if (pictureBox2.Left > pictureBox1.Left && pictureBox2.Left > pictureBox3.Left)
                lblSpiker.Text = "Spiker: 2. At Gülbatur fırtına gibi esiyor!";
            else
                lblSpiker.Text = "Spiker: 3. At Rüzgar dış kulvardan kopup geliyor!";

            // Bitiş çizgisi kontrolü
            if (pictureBox1.Right >= lblBitis.Left)
            {
                YarisiBitir(0, "1. At (Şahbatur)");
            }
            else if (pictureBox2.Right >= lblBitis.Left)
            {
                YarisiBitir(1, "2. At (Gülbatur)");
            }
            else if (pictureBox3.Right >= lblBitis.Left)
            {
                YarisiBitir(2, "3. At (Rüzgar)");
            }
        }
        private void YarisiBitir(int kazananIndex, string kazananAd)
        {
            timer1.Stop();
            if (cmbAtSec.SelectedIndex == kazananIndex)
            {
                int kazanc = yatirilanBahis * 3;
                bakiye += kazanc;
                lblBakiye.Text = "Bakiye: " + bakiye + " TL";
                MessageBox.Show("TEBRİKLER! " + kazananAd + " kazandı! Kazancın: " + kazanc + " TL");
            }
            else
            {
                MessageBox.Show("Kaybettin! Yarışı " + kazananAd + " kazandı.");
            }
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            // Atları başlangıç çizgisine geri alır
            pictureBox1.Left = 20;
            pictureBox2.Left = 20;
            pictureBox3.Left = 20;
            lblSpiker.Text = "Spiker: Atlar yeni yarış için hazır!";
        }

        private void lblBitis_Click(object sender, EventArgs e)
        {

        }

        private void cmbAtSec_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
