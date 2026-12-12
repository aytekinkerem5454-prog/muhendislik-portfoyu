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
        long bakiye = 1000; // Başlangıç parası
        int yatirilanBahis = 0;
        private void Form1_Load(object sender, EventArgs e)
        {
            lblBakiye.Text = "Bakiye: " + bakiye + " TL";
            cmbAtSec.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAtSec.SelectedIndex = 0;
            startX = pictureBox1.Left;
        }

        private int startX;

        private void btnBaslat_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled) return;
            if (cmbAtSec.SelectedIndex < 0 || !int.TryParse(txtBahis.Text, out yatirilanBahis) ||
                yatirilanBahis < 1 || yatirilanBahis > 1000 || yatirilanBahis > bakiye)
            {
                MessageBox.Show("At seçin ve bakiyeyi aşmayan 1–1000 TL arasında bir tutar girin.");
                return;
            }

            ResetTrack();
            bakiye -= yatirilanBahis;
            lblBakiye.Text = "Bakiye: " + bakiye + " TL";
            btnBaslat.Enabled = btnSifirla.Enabled = cmbAtSec.Enabled = txtBahis.Enabled = false;
            timer1.Interval = 50;
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!timer1.Enabled) return;
            PictureBox[] horses = { pictureBox1, pictureBox2, pictureBox3 };
            foreach (PictureBox horse in horses)
                horse.Left += rastgele.Next(5, 21);

            int front = horses.Max(horse => horse.Right);
            int[] leaders = Enumerable.Range(0, horses.Length).Where(i => horses[i].Right == front).ToArray();
            lblSpiker.Text = leaders.Length == 1
                ? "Spiker: " + cmbAtSec.Items[leaders[0]] + " lider!"
                : "Spiker: Liderlik paylaşılıyor!";
            if (front < lblBitis.Left) return;

            timer1.Stop();
            int winner = leaders[rastgele.Next(leaders.Length)];
            bool won = winner == cmbAtSec.SelectedIndex;
            int prize = won ? yatirilanBahis * 3 : 0;
            bakiye += prize;
            lblBakiye.Text = "Bakiye: " + bakiye + " TL";
            lblSpiker.Text = "Kazanan: " + cmbAtSec.Items[winner];
            btnBaslat.Enabled = btnSifirla.Enabled = cmbAtSec.Enabled = txtBahis.Enabled = true;
            MessageBox.Show(lblSpiker.Text + (won ? " · Kazancın: " + prize + " TL" : " · Kaybettin!"));
        }

        private void ResetTrack()
        {
            pictureBox1.Left = pictureBox2.Left = pictureBox3.Left = startX;
            lblSpiker.Text = "Spiker: Atlar yeni yarış için hazır!";
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            if (timer1.Enabled) return;
            ResetTrack();
            if (bakiye == 0)
            {
                bakiye = 1000;
                lblBakiye.Text = "Bakiye: " + bakiye + " TL";
            }
        }
    }
}
