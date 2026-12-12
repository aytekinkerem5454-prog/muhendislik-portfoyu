using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _03._12._2026_Uygulama
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            comboBox1.DropDownStyle = ComboBoxStyle.DropDownList;
        }

        private void comboBox1_SelectedValueChanged(object sender, EventArgs e)
        {
            int sinif;
            if (!int.TryParse(comboBox1.SelectedItem as string, out sinif)) return;
            if (sinif >= 1 && sinif <5 )
            {
                MessageBox.Show("İlkokul");
            }
            else if (sinif >= 5 && sinif <9)
            {
                MessageBox.Show("Ortaokul");
            }
            else if (sinif >= 9 && sinif < 13)
            {
                MessageBox.Show("Lise");
            }
            else if (sinif >= 13 && sinif < 18)
            {
                MessageBox.Show("Üniversite");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (radioButton1.Checked==true)
            {
                this.BackColor = Color.Black;
                this.ForeColor = Color.White;
            }
            if (radioButton2.Checked == true)
            {
                this.BackColor = Color.White;
                this.ForeColor = Color.Black;
            }
        }
    }
}
