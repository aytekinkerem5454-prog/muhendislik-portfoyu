using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje_6_Net_Hesaplama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int td, ty, md, my;
            TextBox_tn.Clear();
            TextBox_mn.Clear();
            if (!ReadCount(TextBox_td, out td) || !ReadCount(TextBox_ty, out ty) ||
                !ReadCount(TextBox_md, out md) || !ReadCount(TextBox_my, out my)) return;

            TextBox_tn.Text = (td - ty / 3m).ToString("0.##");
            TextBox_mn.Text = (md - my / 3m).ToString("0.##");
        }

        private static bool ReadCount(TextBox input, out int count)
        {
            if (int.TryParse(input.Text, out count) && count >= 0) return true;
            MessageBox.Show("Doğru ve yanlış sayıları sıfır veya pozitif tam sayı olmalıdır.");
            input.Focus();
            return false;
        }
    }
}
