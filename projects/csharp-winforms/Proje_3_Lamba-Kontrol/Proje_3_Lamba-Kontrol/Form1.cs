using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje_3_Lamba_Kontrol
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void checkBox1_salon_CheckedChanged(object sender, EventArgs e)
        {
            label2_sonuc.Text = checkBox1_salon.Checked ? "Açık" : "Kapalı";
        }

        private void checkBox2_mutfak_CheckedChanged(object sender, EventArgs e)
        {
            label3_sonuc.Text = checkBox2_mutfak.Checked ? "Açık" : "Kapalı";
        }

        private void checkBox1_garaj_CheckedChanged(object sender, EventArgs e)
        {
            label4_sonuc.Text = checkBox3_garaj.Checked ? "Açık" : "Kapalı";
        }
    }
}
