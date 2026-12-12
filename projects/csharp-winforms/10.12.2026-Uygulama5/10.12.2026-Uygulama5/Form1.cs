using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _10._12._2026_Uygulama5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            listBox2.Items.Clear();
            listBox3.Items.Clear();

            foreach (string donanim in listBox1.Items)
            {
                bool icDonanim = donanim == "Ram" || donanim == "Anakart" ||
                    donanim == "Ekran Kartı" || donanim == "Sabit Disk" || donanim == "İşlemci";
                ListBox hedef = icDonanim ? listBox3 : listBox2;
                hedef.Items.Add(donanim);
            }
        }
    }
}
