using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace _10._12._2026_Uygulama8
{
    public partial class Form1 : Form
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new Form1());
        }

        private List<string> tumKisiler = new List<string>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnEkle_Click(object sender, EventArgs e)
        {
            string ad = txtAd.Text.Trim();
            string soyad = txtSoyad.Text.Trim();

            if (string.IsNullOrWhiteSpace(ad) || string.IsNullOrWhiteSpace(soyad))
            {
                MessageBox.Show("Lütfen hem Ad hem de Soyad alanlarını doldurunuz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                if (string.IsNullOrWhiteSpace(ad)) txtAd.Focus();
                else txtSoyad.Focus();
                return;
            }

            TextInfo textInfo = CultureInfo.CurrentCulture.TextInfo;
            string duzenliAd = textInfo.ToTitleCase(ad.ToLower());
            string duzenliSoyad = textInfo.ToTitleCase(soyad.ToLower());
            string tamIsim = $"{duzenliAd} {duzenliSoyad}";

            if (tumKisiler.Any(k => k.Equals(tamIsim, StringComparison.CurrentCultureIgnoreCase)))
            {
                MessageBox.Show("Bu kişi listede zaten mevcut!", "Tekrar Eden Kayıt", MessageBoxButtons.OK, MessageBoxIcon.Information);
                txtAd.SelectAll();
                txtAd.Focus();
                return;
            }

            tumKisiler.Add(tamIsim);
            tumKisiler.Sort();

            txtArama.Clear();
            ListeyiGuncelle(tumKisiler);

            txtAd.Clear();
            txtSoyad.Clear();
            txtAd.Focus();
        }

        private void txtArama_TextChanged(object sender, EventArgs e)
        {
            string aranan = txtArama.Text.Trim();

            if (string.IsNullOrEmpty(aranan))
            {
                ListeyiGuncelle(tumKisiler);
            }
            else
            {
                var filtrelenmisListe = tumKisiler
                    .Where(kisi => kisi.IndexOf(aranan, StringComparison.CurrentCultureIgnoreCase) >= 0)
                    .ToList();

                ListeyiGuncelle(filtrelenmisListe);
            }
        }

        private void btnSil_Click(object sender, EventArgs e)
        {
            if (lstKisiler.SelectedItem == null)
            {
                MessageBox.Show("Lütfen listeden silmek istediğiniz kişiyi seçiniz.", "Seçim Yapılmadı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string seciliKisi = lstKisiler.SelectedItem.ToString();
            tumKisiler.Remove(seciliKisi);
            txtArama_TextChanged(null, null);
        }

        private void ListeyiGuncelle(List<string> gosterilecekListe)
        {
            lstKisiler.Items.Clear();
            lstKisiler.Items.AddRange(gosterilecekListe.ToArray());
            lblKayitSayisi.Text = $"Gösterilen / Toplam: {gosterilecekListe.Count} / {tumKisiler.Count}";
        }

        private void txtGiris_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                if (sender == txtAd)
                {
                    txtSoyad.Focus();
                }
                else if (sender == txtSoyad)
                {
                    btnEkle.PerformClick();
                }
            }
        }
    }
}
