using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Proje_5_indirimli_urun
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ApplyDiscount(decimal rate)
        {
            decimal price;
            if (!decimal.TryParse(textBox1.Text.Trim(), System.Globalization.NumberStyles.AllowDecimalPoint,
                null, out price) || price < 0)
            {
                label3.Text = "Geçersiz fiyat";
                return;
            }
            label3.Text = Math.Round(price * (1m - rate), 2, MidpointRounding.AwayFromZero).ToString("F2");
        }

        private void button1_Click(object sender, EventArgs e) => ApplyDiscount(0.10m);
        private void button2_Click(object sender, EventArgs e) => ApplyDiscount(0.25m);
        private void button3_Click(object sender, EventArgs e) => ApplyDiscount(0.50m);
        private void button4_Click(object sender, EventArgs e) => ApplyDiscount(0.75m);
    }
}
