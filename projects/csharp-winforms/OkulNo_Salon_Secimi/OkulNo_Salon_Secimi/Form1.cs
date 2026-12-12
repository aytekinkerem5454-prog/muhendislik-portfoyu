using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace OkulNo_Salon_Secimi
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int okulNo;
            if (!int.TryParse(textBox1.Text.Trim(), out okulNo) || okulNo <= 0)
            {
                label5.ForeColor = Color.FromArgb(248, 113, 113);
                label5.Text = "Geçerli bir numara gir";
                label6.Text = "Okul numarası pozitif bir sayı olmalıdır.";
                textBox1.Focus();
                textBox1.SelectAll();
                return;
            }

            int salonNo = okulNo > 7331 ? 413 : 402;
            label5.ForeColor = Color.FromArgb(74, 222, 128);
            label5.Text = salonNo + " No'lu salondasın.";
            label6.Text = "Sınav salonun okul numarana göre belirlendi.";
        }
    }
}
