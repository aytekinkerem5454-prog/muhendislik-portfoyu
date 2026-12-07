using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03._12._2026_Uygulama2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string secim = comboBox1.SelectedItem.ToString();

            if (secim == "Klavye" || secim == "Mouse" || secim == "Scanner" || secim == "Yazıcı" || secim == "Hoparlör")
            {
                MessageBox.Show("Dış Donanım Birimidir");
            }
            if (secim =="Ekran Kartı" || secim =="Ses Kartı")
            {
                MessageBox.Show("İç Donanım Birimidir");
            }
            else
            {
                MessageBox.Show("Hatalı Seçim");
            }
        }
    }
}
