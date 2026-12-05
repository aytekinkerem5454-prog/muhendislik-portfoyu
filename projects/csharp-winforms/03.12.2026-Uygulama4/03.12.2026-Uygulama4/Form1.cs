using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03._12._2026_Uygulama4
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        int hiz = 5;
        private void button1_Click(object sender, EventArgs e)
        {
            hiz = 5;           // Her adımda 5 piksel ilerler
            timer1.Interval = 50; // Hız yenileme süresi (milisaniye)
            timer1.Start();    // Hareketi başlatır
        }

        private void button2_Click(object sender, EventArgs e)
        {
            hiz = 15;          // Her adımda 15 piksel ilerler
            timer1.Interval = 20; // Daha akıcı ve hızlı yenileme süresi
            timer1.Start();    // Hareketi başlatır
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            // Atı sağa doğru hareket ettirir
            pictureBox1.Left += hiz;

            // At formun sağ kenarından çıkarsa en soldan tekrar başlatır
            if (pictureBox1.Left > this.Width)
            {
                pictureBox1.Left = -pictureBox1.Width;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            hiz = 35;             // Her adımda 35 piksel atlar (Çok hızlı)
            timer1.Interval = 10; // En akıcı ve yüksek yenileme hızı
            timer1.Start();
        }
    }
}

