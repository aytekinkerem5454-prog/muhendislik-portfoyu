using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace soru
{
    public partial class Form1 : Form
    {
        private const decimal FirstExamWeight = 0.35m;
        private const decimal SecondExamWeight = 0.45m;
        private const decimal PerformanceWeight = 0.20m;

        private string _studentName = string.Empty;
        private decimal _average;
        private int _absenceDays;

        public Form1()
        {
            InitializeComponent();
            ResetResult();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            TryCalculateStudent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (!TryCalculateStudent())
            {
                return;
            }

            listBox1.Items.Add(string.Format(
                CultureInfo.CurrentCulture,
                "{0} | Ortalama: {1:F2} | Devamsızlık: {2} gün",
                _studentName,
                _average,
                _absenceDays));
        }

        private bool TryCalculateStudent()
        {
            ResetResult();

            string studentName = textBox1.Text.Trim();
            if (string.IsNullOrWhiteSpace(studentName))
            {
                ShowValidationMessage("Öğrencinin adını ve soyadını girin.", textBox1);
                return false;
            }

            int firstExam;
            int secondExam;
            int performanceGrade;
            if (!TryParseScore(textBox2, "1. yazılı notu", out firstExam) ||
                !TryParseScore(textBox3, "2. yazılı notu", out secondExam) ||
                !TryParseScore(textBox4, "performans notu", out performanceGrade))
            {
                return false;
            }

            int absenceDays;
            if (!int.TryParse(textBox5.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out absenceDays) || absenceDays < 0)
            {
                ShowValidationMessage("Devamsızlık gün sayısı sıfır veya daha büyük bir tam sayı olmalıdır.", textBox5);
                return false;
            }

            _studentName = studentName;
            _absenceDays = absenceDays;
            _average = firstExam * FirstExamWeight +
                       secondExam * SecondExamWeight +
                       performanceGrade * PerformanceWeight;

            label8.Text = _average.ToString("F2", CultureInfo.CurrentCulture);
            label_harfnotu.Text = GetLetterGrade(_average);
            UpdateCertificateResult();

            return true;
        }

        private bool TryParseScore(TextBox textBox, string fieldName, out int score)
        {
            if (int.TryParse(textBox.Text, NumberStyles.Integer, CultureInfo.CurrentCulture, out score) &&
                score >= 0 && score <= 100)
            {
                return true;
            }

            ShowValidationMessage(fieldName + " 0 ile 100 arasında bir tam sayı olmalıdır.", textBox);
            return false;
        }

        private void ShowValidationMessage(string message, Control control)
        {
            MessageBox.Show(this, message, "Eksik veya hatalı bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            control.Focus();
        }

        private static string GetLetterGrade(decimal average)
        {
            if (average >= 85)
            {
                return "AA Pekiyi";
            }

            if (average >= 70)
            {
                return "BB İyi";
            }

            if (average > 50)
            {
                return "CC Orta";
            }

            return "FF Başarısız";
        }

        private void UpdateCertificateResult()
        {
            if (_average <= 50)
            {
                label6.Text = "Sınıfta kaldı; belge alamaz.";
                label6.ForeColor = Color.DarkRed;
            }
            else if (checkBox1.Checked || _absenceDays > 5)
            {
                label6.Text = "Disiplin/Devamsızlık nedeniyle belge alamaz.";
                label6.ForeColor = Color.DarkOrange;
            }
            else if (_average >= 85)
            {
                label6.Text = "Takdir belgesi kazandı.";
                label6.ForeColor = Color.DarkGreen;
            }
            else if (_average >= 70)
            {
                label6.Text = "Teşekkür belgesi kazandı.";
                label6.ForeColor = Color.DarkBlue;
            }
            else
            {
                label6.Text = "Ortalama belge için yeterli değil.";
                label6.ForeColor = Color.DarkOrange;
            }
        }

        private void ResetResult()
        {
            _studentName = string.Empty;
            _average = 0;
            _absenceDays = 0;
            label6.Text = "DEĞERLENDİRME SONUCU";
            label6.ForeColor = SystemColors.ControlText;
            label8.Text = "—";
            label_harfnotu.Text = "—";
        }
    }
}
