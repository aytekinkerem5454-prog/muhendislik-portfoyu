namespace Proje_3_Lamba_Kontrol
{
    partial class Form1
    {
        /// <summary>
        ///Gerekli tasarımcı değişkeni.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///Kullanılan tüm kaynakları temizleyin.
        /// </summary>
        ///<param name="disposing">yönetilen kaynaklar dispose edilmeliyse doğru; aksi halde yanlış.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer üretilen kod

        /// <summary>
        /// Tasarımcı desteği için gerekli metot - bu metodun 
        ///içeriğini kod düzenleyici ile değiştirmeyin.
        /// </summary>
        private void InitializeComponent()
        {
            this.checkBox1_salon = new System.Windows.Forms.CheckBox();
            this.checkBox3_garaj = new System.Windows.Forms.CheckBox();
            this.label1 = new System.Windows.Forms.Label();
            this.checkBox2_mutfak = new System.Windows.Forms.CheckBox();
            this.label2_sonuc = new System.Windows.Forms.Label();
            this.label3_sonuc = new System.Windows.Forms.Label();
            this.label4_sonuc = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // checkBox1_salon
            // 
            this.checkBox1_salon.AutoSize = true;
            this.checkBox1_salon.Location = new System.Drawing.Point(725, 318);
            this.checkBox1_salon.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkBox1_salon.Name = "checkBox1_salon";
            this.checkBox1_salon.Size = new System.Drawing.Size(161, 20);
            this.checkBox1_salon.TabIndex = 0;
            this.checkBox1_salon.Text = "Salon_Aydınlatma_Ac";
            this.checkBox1_salon.UseVisualStyleBackColor = true;
            this.checkBox1_salon.CheckedChanged += new System.EventHandler(this.checkBox1_salon_CheckedChanged);
            // 
            // checkBox3_garaj
            // 
            this.checkBox3_garaj.AutoSize = true;
            this.checkBox3_garaj.Location = new System.Drawing.Point(725, 404);
            this.checkBox3_garaj.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkBox3_garaj.Name = "checkBox3_garaj";
            this.checkBox3_garaj.Size = new System.Drawing.Size(129, 20);
            this.checkBox3_garaj.TabIndex = 2;
            this.checkBox3_garaj.Text = "Garaj_Kapısı_Ac";
            this.checkBox3_garaj.UseVisualStyleBackColor = true;
            this.checkBox3_garaj.CheckedChanged += new System.EventHandler(this.checkBox1_garaj_CheckedChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(923, 283);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Durum:";
            // 
            // checkBox2_mutfak
            // 
            this.checkBox2_mutfak.AutoSize = true;
            this.checkBox2_mutfak.Location = new System.Drawing.Point(725, 363);
            this.checkBox2_mutfak.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.checkBox2_mutfak.Name = "checkBox2_mutfak";
            this.checkBox2_mutfak.Size = new System.Drawing.Size(165, 20);
            this.checkBox2_mutfak.TabIndex = 5;
            this.checkBox2_mutfak.Text = "Mutfak_Aydınlatma_Ac";
            this.checkBox2_mutfak.UseVisualStyleBackColor = true;
            this.checkBox2_mutfak.CheckedChanged += new System.EventHandler(this.checkBox2_mutfak_CheckedChanged);
            // 
            // label2_sonuc
            // 
            this.label2_sonuc.AutoSize = true;
            this.label2_sonuc.Location = new System.Drawing.Point(923, 318);
            this.label2_sonuc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2_sonuc.Name = "label2_sonuc";
            this.label2_sonuc.Size = new System.Drawing.Size(44, 16);
            this.label2_sonuc.TabIndex = 6;
            this.label2_sonuc.Text = "Kapalı";
            // 
            // label3_sonuc
            // 
            this.label3_sonuc.AutoSize = true;
            this.label3_sonuc.Location = new System.Drawing.Point(923, 364);
            this.label3_sonuc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3_sonuc.Name = "label3_sonuc";
            this.label3_sonuc.Size = new System.Drawing.Size(44, 16);
            this.label3_sonuc.TabIndex = 7;
            this.label3_sonuc.Text = "Kapalı";
            // 
            // label4_sonuc
            // 
            this.label4_sonuc.AutoSize = true;
            this.label4_sonuc.Location = new System.Drawing.Point(923, 409);
            this.label4_sonuc.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4_sonuc.Name = "label4_sonuc";
            this.label4_sonuc.Size = new System.Drawing.Size(44, 16);
            this.label4_sonuc.TabIndex = 8;
            this.label4_sonuc.Text = "Kapalı";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1544, 768);
            this.Controls.Add(this.label4_sonuc);
            this.Controls.Add(this.label3_sonuc);
            this.Controls.Add(this.label2_sonuc);
            this.Controls.Add(this.checkBox2_mutfak);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.checkBox3_garaj);
            this.Controls.Add(this.checkBox1_salon);
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.CheckBox checkBox1_salon;
        private System.Windows.Forms.CheckBox checkBox3_garaj;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.CheckBox checkBox2_mutfak;
        private System.Windows.Forms.Label label2_sonuc;
        private System.Windows.Forms.Label label3_sonuc;
        private System.Windows.Forms.Label label4_sonuc;
    }
}

