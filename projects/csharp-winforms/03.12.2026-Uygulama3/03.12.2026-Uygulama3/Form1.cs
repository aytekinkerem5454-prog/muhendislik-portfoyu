using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03._12._2026_Uygulama3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBox1.Text = "0";
        }

        private void ChangeBy(int delta)
        {
            int value;
            if (!int.TryParse(textBox1.Text, out value) ||
                (delta > 0 && value == int.MaxValue) || (delta < 0 && value == int.MinValue))
            {
                MessageBox.Show("Sonuç geçerli bir 32 bit tam sayı olmalıdır.");
                textBox1.SelectAll();
                return;
            }
            textBox1.Text = (value + delta).ToString();
        }

        private void button2_Click(object sender, EventArgs e) => ChangeBy(1);
        private void button1_Click(object sender, EventArgs e) => ChangeBy(-1);
    }
}
