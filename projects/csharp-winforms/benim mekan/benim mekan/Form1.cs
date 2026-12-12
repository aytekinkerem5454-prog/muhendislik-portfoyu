using System;
using System.Drawing;
using System.Windows.Forms;

namespace benim_mekan
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // 1. Önce açılır listeleri temizliyoruz (Çift kayıt olmasın)
            comboBox1.Items.Clear();
            comboBox2.Items.Clear();
            comboBox3.Items.Clear();
            comboBox4.Items.Clear();

            // 2. Ana Yemekler Listesi
            comboBox1.Items.Add("yumurta");
            comboBox1.Items.Add("lazanya");
            comboBox1.Items.Add("zurna dürüm");
            comboBox1.Items.Add("tost");

            // 3. Çorbalar Listesi
            comboBox2.Items.Add("mercimek");
            comboBox2.Items.Add("yayla");
            comboBox2.Items.Add("tarhana");
            comboBox2.Items.Add("kellepaça");

            // 4. Tatlılar Listesi
            comboBox3.Items.Add("tiramisu");
            comboBox3.Items.Add("beyaz çikolatalı brownie");
            comboBox3.Items.Add("sufle");
            comboBox3.Items.Add("dondurma");

            // 5. İçecekler Listesi
            comboBox4.Items.Add("su");
            comboBox4.Items.Add("ayran");
            comboBox4.Items.Add("ice tea");
            comboBox4.Items.Add("şalgam");

            ApplyDesign();
        }

        private void ApplyDesign()
        {
            Color background = Color.FromArgb(245, 247, 250);
            Color accent = Color.FromArgb(39, 113, 100);
            Color text = Color.FromArgb(44, 54, 64);

            Text = "Benim Mekan | Sipariş";
            ClientSize = new Size(900, 590);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = background;
            Font = new Font("Segoe UI", 9F);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;

            groupBox1.Text = "Siparişini Oluştur";
            groupBox1.Location = new Point(30, 105);
            groupBox1.Size = new Size(530, 445);
            groupBox2.Text = "Menü Fiyatları";
            groupBox2.Location = new Point(585, 105);
            groupBox2.Size = new Size(285, 445);

            foreach (GroupBox group in new[] { groupBox1, groupBox2 })
            {
                group.BackColor = Color.White;
                group.ForeColor = accent;
                group.Font = new Font("Segoe UI Semibold", 10F);
            }

            labelTitle.Text = "Benim Mekan";
            labelTitle.Font = new Font("Segoe UI Semibold", 21F);
            labelTitle.ForeColor = text;
            labelTitle.Location = new Point(30, 18);
            labelSubtitle.Text = "Menünü seç, sana uygun fiyatı hemen gör.";
            labelSubtitle.Font = new Font("Segoe UI", 10F);
            labelSubtitle.ForeColor = Color.FromArgb(115, 125, 135);
            labelSubtitle.Location = new Point(33, 59);

            Label[] categoryLabels = { label1, label2, label3, label4 };
            ComboBox[] menus = { comboBox1, comboBox2, comboBox3, comboBox4 };
            string[] categoryNames = { "Ana yemek", "Çorba", "Tatlı", "İçecek" };
            int[] rowY = { 48, 120, 192, 264 };

            for (int i = 0; i < menus.Length; i++)
            {
                categoryLabels[i].Text = categoryNames[i];
                categoryLabels[i].Location = new Point(28, rowY[i]);
                categoryLabels[i].ForeColor = text;
                categoryLabels[i].Font = new Font("Segoe UI Semibold", 9F);
                menus[i].Location = new Point(28, rowY[i] + 23);
                menus[i].Size = new Size(205, 28);
                menus[i].DropDownStyle = ComboBoxStyle.DropDownList;
                menus[i].BackColor = Color.White;
                menus[i].Font = new Font("Segoe UI", 9F);
            }

            Label[] priceLabels = { label23, label8, label22, label9, label10, label11, label12, label13,
                label14, label15, label16, label17, label18, label19, label20, label21 };
            string[] prices = { "Yumurta — 50 TL", "Lazanya — 100 TL", "Zurna dürüm — 70 TL", "Tost — 30 TL",
                "Mercimek — 30 TL", "Yayla — 30 TL", "Tarhana — 30 TL", "Kelle paça — 30 TL",
                "Tiramisu — 50 TL", "Beyaz çikolatalı brownie — 50 TL", "Sufle — 50 TL", "Dondurma — 50 TL",
                "Su — 20 TL", "Ayran — 25 TL", "Ice tea — 40 TL", "Şalgam — 30 TL" };
            Label[] sectionLabels = { label24, label25, label26, label27 };
            int[] sectionY = { 25, 125, 225, 325 };

            for (int section = 0; section < sectionLabels.Length; section++)
            {
                sectionLabels[section].Location = new Point(22, sectionY[section]);
                sectionLabels[section].ForeColor = accent;
                sectionLabels[section].Font = new Font("Segoe UI Semibold", 9F);

                for (int item = 0; item < 4; item++)
                {
                    int index = section * 4 + item;
                    priceLabels[index].Text = prices[index];
                    priceLabels[index].Location = new Point(22, sectionY[section] + 22 + item * 18);
                    priceLabels[index].ForeColor = text;
                    priceLabels[index].Font = new Font("Segoe UI", 8.5F);
                }
            }

            Label[] resultLabels = { label6, label7, label5 };
            TextBox[] resultBoxes = { textBox2, textBox3, textBox1 };
            string[] resultNames = { "Öğrenci indirimi · %50", "İndirimli fiyat · %10", "Normal toplam" };
            int[] resultY = { 55, 145, 235 };

            for (int i = 0; i < resultLabels.Length; i++)
            {
                resultLabels[i].Text = resultNames[i];
                resultLabels[i].Location = new Point(275, resultY[i]);
                resultLabels[i].ForeColor = text;
                resultLabels[i].Font = new Font("Segoe UI Semibold", 9F);
                resultBoxes[i].Location = new Point(275, resultY[i] + 25);
                resultBoxes[i].Size = new Size(210, 30);
                resultBoxes[i].ReadOnly = true;
                resultBoxes[i].TextAlign = HorizontalAlignment.Right;
                resultBoxes[i].BackColor = Color.FromArgb(247, 249, 250);
                resultBoxes[i].ForeColor = accent;
                resultBoxes[i].Font = new Font("Segoe UI Semibold", 11F);
            }

            button1.Text = "Siparişi Hesapla";
            button1.Location = new Point(28, 355);
            button1.Size = new Size(457, 52);
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.BackColor = accent;
            button1.ForeColor = Color.White;
            button1.Font = new Font("Segoe UI Semibold", 10F);
            button1.Cursor = Cursors.Hand;
        }

        // Form yüklenirken arka planda hata vermemesi için koruma bloğu
        private void Form1_Load(object sender, EventArgs e)
        {
        }

        // "Siparişi ver" butonuna tıklandığında çalışacak ana hesaplama kodu
        private void button1_Click(object sender, EventArgs e)
        {
            double toplam = 0;

            // Büyük-küçük harf hatası olmaması için seçimleri standart hale getiriyoruz
            string yemek = comboBox1.Text.ToLower().Trim();
            string corba = comboBox2.Text.ToLower().Trim();
            string tatli = comboBox3.Text.ToLower().Trim();
            string icecek = comboBox4.Text.ToLower().Trim();

            // ANA YEMEKLER HESAPLAMASI
            if (yemek == "yumurta") toplam += 50;
            else if (yemek == "lazanya") toplam += 100;
            else if (yemek == "zurna dürüm") toplam += 70;
            else if (yemek == "tost") toplam += 30;

            // ÇORBALAR HESAPLAMASI
            if (corba == "mercimek") toplam += 30;
            else if (corba == "yayla") toplam += 30;
            else if (corba == "tarhana") toplam += 30;
            else if (corba == "kellepaça") toplam += 30;

            // TATLILAR HESAPLAMASI
            if (tatli == "tiramisu") toplam += 50;
            else if (tatli == "beyaz çikolatalı brownie") toplam += 50;
            else if (tatli == "sufle") toplam += 50;
            else if (tatli == "dondurma") toplam += 50;

            // İÇECEKLER HESAPLAMASI
            if (icecek == "su") toplam += 20;
            else if (icecek == "ayran") toplam += 25;
            else if (icecek == "ice tea") toplam += 40;
            else if (icecek == "şalgam") toplam += 30;

            // İNDİRİM HESAPLAMALARI
            double ogrenciFiyat = toplam * 0.50; // %50 İndirimli fiyat
            double yasliFiyat = toplam * 0.90;   // %10 İndirimli fiyat

            // SONUÇLARI TAM DOĞRU KUTULARA YAZDIRMA
            textBox2.Text = ogrenciFiyat.ToString() + " TL"; // Öğrenciye %50 İndirim kutusu
            textBox3.Text = yasliFiyat.ToString() + " TL";   // Yaşlılara %10 İndirim kutusu
            textBox1.Text = toplam.ToString() + " TL";       // Toplam Fiyat kutusu
        }
    }
}
