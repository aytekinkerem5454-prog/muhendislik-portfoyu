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
        int sayi1, sayi2;
        private void button1_Click(object sender, EventArgs e)
        {
            int baslangıc = Convert.ToInt32(textBox1.Text);
            int bitis = Convert.ToInt32(textBox2.Text);

            for (int i = baslangıc; i <= bitis; i++)
            {
                if (i % 5 == 0)
                {
                    listBox1.Items.Add(i);
                }
            }
        }
    }
}

