using System;
using System.Windows.Forms;

namespace Proje_4_DortIslem
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            InitializeComponent();
            textBox3.ReadOnly = true;
        }

        private void Calculate(Func<decimal, decimal, decimal> operation, bool divide = false)
        {
            textBox3.Clear();
            decimal first, second;
            if (!ReadNumber(textBox1, out first) || !ReadNumber(textBox2, out second)) return;
            if (divide && second == 0)
            {
                MessageBox.Show("Sıfıra bölme yapılamaz.");
                return;
            }
            try { textBox3.Text = operation(first, second).ToString(); }
            catch (OverflowException) { MessageBox.Show("Sonuç sayı aralığını aşıyor."); }
        }

        private static bool ReadNumber(TextBox input, out decimal value)
        {
            var style = System.Globalization.NumberStyles.AllowLeadingSign |
                        System.Globalization.NumberStyles.AllowDecimalPoint;
            if (decimal.TryParse(input.Text.Trim(), style, null, out value)) return true;
            MessageBox.Show("Geçerli bir sayı girin.");
            input.Focus();
            return false;
        }

        private void button1_textBox_topla_Click(object sender, EventArgs e) => Calculate((a, b) => a + b);
        private void button1_Click(object sender, EventArgs e) => Calculate((a, b) => a - b);
        private void button3_Click(object sender, EventArgs e) => Calculate((a, b) => a * b);
        private void button4_Click(object sender, EventArgs e) => Calculate((a, b) => a / b, true);

        private void button2_Click(object sender, EventArgs e)
        {
            decimal n;
            if (!ReadNumber(textBox4, out n)) return;
            try { MessageBox.Show("İşlem sonucu = " + (n * n)); }
            catch (OverflowException) { MessageBox.Show("Sonuç sayı aralığını aşıyor."); }
        }

        private void button5_Click(object sender, EventArgs e)
        {
            decimal a, b;
            if (!ReadNumber(textBox5, out a) || !ReadNumber(textBox6, out b)) return;
            try { MessageBox.Show("İşlem sonucu = " + ((a + b) * 4 + 5)); }
            catch (OverflowException) { MessageBox.Show("Sonuç sayı aralığını aşıyor."); }
        }
    }
}
