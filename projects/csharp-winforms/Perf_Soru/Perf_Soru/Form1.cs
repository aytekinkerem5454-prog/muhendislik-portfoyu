using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Perf_Soru
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            int start, end;
            if (!int.TryParse(textBox1.Text, out start) || !int.TryParse(textBox2.Text, out end) || start > end)
            {
                MessageBox.Show("Başlangıç ve bitişi küçükten büyüğe iki tam sayı olarak girin.");
                return;
            }

            long first = (long)start + (5 - start % 5) % 5;
            const int maxRows = 10000;
            if (first + 5L * maxRows <= end)
            {
                MessageBox.Show("En fazla 10000 sonuç gösterilebilir. Aralığı daraltın.");
                return;
            }
            listBox1.BeginUpdate();
            try
            {
                for (long value = first; value <= end; value += 5)
                    listBox1.Items.Add((int)value);
            }
            finally { listBox1.EndUpdate(); }
        }
    }
}
