using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace _10._12._2026_Uygulama7
{
    public partial class Form1 : Form
    {
        private const int MaksimumKota = 3;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            if (lstSayilar.Items.Count >= MaksimumKota)
            {
                MessageBox.Show($"Kota doldu! En fazla {MaksimumKota} adet sayı girebilirsiniz.", "Kota Uyarısı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSayi.Clear();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtSayi.Text))
            {
                MessageBox.Show("Lütfen eklemek için bir sayı giriniz.", "Boş Giriş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSayi.Focus();
                return;
            }

            if (decimal.TryParse(txtSayi.Text.Trim(),
                System.Globalization.NumberStyles.AllowLeadingSign | System.Globalization.NumberStyles.AllowDecimalPoint,
                null, out decimal girilenSayi))
            {
                lstSayilar.Items.Add(girilenSayi);
                lblSonuc.Text = "—";
                txtSayi.Clear();
                txtSayi.Focus();

                // Kota sayacını güncelle
                lblKotaDurumu.Text = $"Kota Durumu: {lstSayilar.Items.Count} / {MaksimumKota}";

                if (lstSayilar.Items.Count == MaksimumKota)
                {
                    btnEkle.Enabled = false;
                    btnEkle.BackColor = Color.Gray;
                    lblKotaDurumu.ForeColor = Color.FromArgb(214, 48, 49);
                    MessageBox.Show("Kota doldu! Şimdi 'Sayıları Topla' butonuna basarak sonucu görebilirsiniz.", "Kota Tamamlandı", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Lütfen sadece geçerli bir sayısal değer giriniz!", "Hatalı Format", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtSayi.SelectAll();
                txtSayi.Focus();
            }
        }

        private void btnTopla_Click(object sender, EventArgs e)
        {
            if (lstSayilar.Items.Count == 0)
            {
                MessageBox.Show("Listede toplanacak hiç sayı yok! Lütfen önce sayı ekleyin.", "Liste Boş", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSayi.Focus();
                return;
            }

            try
            {
                decimal toplam = lstSayilar.Items.Cast<decimal>().Sum();
                lblSonuc.Text = toplam.ToString("G29");
            }
            catch (OverflowException)
            {
                lblSonuc.Text = "—";
                MessageBox.Show("Toplam sayı aralığını aşıyor.");
                return;
            }
            lblSonuc.ForeColor = Color.FromArgb(0, 184, 148);
        }

        private void btnSifirla_Click(object sender, EventArgs e)
        {
            lstSayilar.Items.Clear();
            txtSayi.Clear();
            btnEkle.Enabled = true;
            btnEkle.BackColor = Color.FromArgb(9, 132, 227);
            lblKotaDurumu.Text = $"Kota Durumu: 0 / {MaksimumKota}";
            lblKotaDurumu.ForeColor = Color.FromArgb(99, 110, 114);
            lblSonuc.Text = "0";
            lblSonuc.ForeColor = Color.FromArgb(45, 52, 54);
            txtSayi.Focus();
        }

        private void txtSayi_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnEkle.PerformClick();
            }
        }
    }
}
