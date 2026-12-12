namespace _10._12._2026_Uygulama7
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblBaslik = new System.Windows.Forms.Label();
            this.txtSayi = new System.Windows.Forms.TextBox();
            this.btnEkle = new System.Windows.Forms.Button();
            this.lstSayilar = new System.Windows.Forms.ListBox();
            this.btnTopla = new System.Windows.Forms.Button();
            this.btnSifirla = new System.Windows.Forms.Button();
            this.pnlSonuc = new System.Windows.Forms.Panel();
            this.lblSonuc = new System.Windows.Forms.Label();
            this.lblSonucBaslik = new System.Windows.Forms.Label();
            this.lblKotaDurumu = new System.Windows.Forms.Label();
            this.pnlSonuc.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblBaslik
            // 
            this.lblBaslik.AutoSize = true;
            this.lblBaslik.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblBaslik.ForeColor = System.Drawing.Color.FromArgb(45, 52, 54);
            this.lblBaslik.Location = new System.Drawing.Point(25, 22);
            this.lblBaslik.Name = "lblBaslik";
            this.lblBaslik.Size = new System.Drawing.Size(87, 19);
            this.lblBaslik.TabIndex = 0;
            this.lblBaslik.Text = "Sayı Giriniz:";
            // 
            // txtSayi
            // 
            this.txtSayi.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtSayi.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtSayi.Location = new System.Drawing.Point(25, 46);
            this.txtSayi.Name = "txtSayi";
            this.txtSayi.Size = new System.Drawing.Size(185, 29);
            this.txtSayi.TabIndex = 1;
            this.txtSayi.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSayi_KeyDown);
            // 
            // btnEkle
            // 
            this.btnEkle.BackColor = System.Drawing.Color.FromArgb(9, 132, 227);
            this.btnEkle.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEkle.FlatAppearance.BorderSize = 0;
            this.btnEkle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEkle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEkle.ForeColor = System.Drawing.Color.White;
            this.btnEkle.Location = new System.Drawing.Point(25, 85);
            this.btnEkle.Name = "btnEkle";
            this.btnEkle.Size = new System.Drawing.Size(185, 38);
            this.btnEkle.TabIndex = 2;
            this.btnEkle.Text = "Listeye Ekle";
            this.btnEkle.UseVisualStyleBackColor = false;
            this.btnEkle.Click += new System.EventHandler(this.btnEkle_Click);
            // 
            // lstSayilar
            // 
            this.lstSayilar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstSayilar.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lstSayilar.FormattingEnabled = true;
            this.lstSayilar.ItemHeight = 20;
            this.lstSayilar.Location = new System.Drawing.Point(25, 135);
            this.lstSayilar.Name = "lstSayilar";
            this.lstSayilar.Size = new System.Drawing.Size(185, 202);
            this.lstSayilar.TabIndex = 3;
            // 
            // btnTopla
            // 
            this.btnTopla.BackColor = System.Drawing.Color.FromArgb(0, 184, 148);
            this.btnTopla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnTopla.FlatAppearance.BorderSize = 0;
            this.btnTopla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTopla.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnTopla.ForeColor = System.Drawing.Color.White;
            this.btnTopla.Location = new System.Drawing.Point(235, 85);
            this.btnTopla.Name = "btnTopla";
            this.btnTopla.Size = new System.Drawing.Size(190, 42);
            this.btnTopla.TabIndex = 4;
            this.btnTopla.Text = "Sayıları Topla";
            this.btnTopla.UseVisualStyleBackColor = false;
            this.btnTopla.Click += new System.EventHandler(this.btnTopla_Click);
            // 
            // btnSifirla
            // 
            this.btnSifirla.BackColor = System.Drawing.Color.FromArgb(214, 48, 49);
            this.btnSifirla.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSifirla.FlatAppearance.BorderSize = 0;
            this.btnSifirla.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSifirla.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.btnSifirla.ForeColor = System.Drawing.Color.White;
            this.btnSifirla.Location = new System.Drawing.Point(235, 299);
            this.btnSifirla.Name = "btnSifirla";
            this.btnSifirla.Size = new System.Drawing.Size(190, 38);
            this.btnSifirla.TabIndex = 5;
            this.btnSifirla.Text = "Listeyi Sıfırla";
            this.btnSifirla.UseVisualStyleBackColor = false;
            this.btnSifirla.Click += new System.EventHandler(this.btnSifirla_Click);
            // 
            // pnlSonuc
            // 
            this.pnlSonuc.BackColor = System.Drawing.Color.White;
            this.pnlSonuc.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlSonuc.Controls.Add(this.lblSonuc);
            this.pnlSonuc.Controls.Add(this.lblSonucBaslik);
            this.pnlSonuc.Location = new System.Drawing.Point(235, 135);
            this.pnlSonuc.Name = "pnlSonuc";
            this.pnlSonuc.Size = new System.Drawing.Size(190, 115);
            this.pnlSonuc.TabIndex = 6;
            // 
            // lblSonuc
            // 
            this.lblSonuc.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblSonuc.ForeColor = System.Drawing.Color.FromArgb(45, 52, 54);
            this.lblSonuc.Location = new System.Drawing.Point(5, 45);
            this.lblSonuc.Name = "lblSonuc";
            this.lblSonuc.Size = new System.Drawing.Size(178, 45);
            this.lblSonuc.TabIndex = 1;
            this.lblSonuc.Text = "0";
            this.lblSonuc.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSonucBaslik
            // 
            this.lblSonucBaslik.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblSonucBaslik.ForeColor = System.Drawing.Color.Gray;
            this.lblSonucBaslik.Location = new System.Drawing.Point(5, 15);
            this.lblSonucBaslik.Name = "lblSonucBaslik";
            this.lblSonucBaslik.Size = new System.Drawing.Size(178, 20);
            this.lblSonucBaslik.TabIndex = 0;
            this.lblSonucBaslik.Text = "TOPLAM SONUÇ";
            this.lblSonucBaslik.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKotaDurumu
            // 
            this.lblKotaDurumu.AutoSize = true;
            this.lblKotaDurumu.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Bold);
            this.lblKotaDurumu.ForeColor = System.Drawing.Color.FromArgb(99, 110, 114);
            this.lblKotaDurumu.Location = new System.Drawing.Point(235, 52);
            this.lblKotaDurumu.Name = "lblKotaDurumu";
            this.lblKotaDurumu.Size = new System.Drawing.Size(106, 17);
            this.lblKotaDurumu.TabIndex = 7;
            this.lblKotaDurumu.Text = "Kota Durumu: 0 / 3";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(245, 246, 250);
            this.ClientSize = new System.Drawing.Size(454, 366);
            this.Controls.Add(this.lblKotaDurumu);
            this.Controls.Add(this.pnlSonuc);
            this.Controls.Add(this.btnSifirla);
            this.Controls.Add(this.btnTopla);
            this.Controls.Add(this.lstSayilar);
            this.Controls.Add(this.btnEkle);
            this.Controls.Add(this.txtSayi);
            this.Controls.Add(this.lblBaslik);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sayı Toplama Uygulaması";
            this.pnlSonuc.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblBaslik;
        private System.Windows.Forms.TextBox txtSayi;
        private System.Windows.Forms.Button btnEkle;
        private System.Windows.Forms.ListBox lstSayilar;
        private System.Windows.Forms.Button btnTopla;
        private System.Windows.Forms.Button btnSifirla;
        private System.Windows.Forms.Panel pnlSonuc;
        private System.Windows.Forms.Label lblSonuc;
        private System.Windows.Forms.Label lblSonucBaslik;
        private System.Windows.Forms.Label lblKotaDurumu;
    }
}
