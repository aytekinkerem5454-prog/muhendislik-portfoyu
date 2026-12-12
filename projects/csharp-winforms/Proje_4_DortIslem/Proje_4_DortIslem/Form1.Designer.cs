namespace Proje_4_DortIslem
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
            this.label1_sayi1 = new System.Windows.Forms.Label();
            this.label2_sayi2 = new System.Windows.Forms.Label();
            this.sonuc = new System.Windows.Forms.Label();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.textBox2 = new System.Windows.Forms.TextBox();
            this.textBox3 = new System.Windows.Forms.TextBox();
            this.button1_textBox_topla = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.textBox4 = new System.Windows.Forms.TextBox();
            this.button2 = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.textBox5 = new System.Windows.Forms.TextBox();
            this.textBox6 = new System.Windows.Forms.TextBox();
            this.cevap = new System.Windows.Forms.Button();
            this.SuspendLayout();
            //
            // label1_sayi1
            //
            this.label1_sayi1.AutoSize = true;
            this.label1_sayi1.Location = new System.Drawing.Point(212, 43);
            this.label1_sayi1.Name = "label1_sayi1";
            this.label1_sayi1.Size = new System.Drawing.Size(39, 13);
            this.label1_sayi1.TabIndex = 0;
            this.label1_sayi1.Text = "Sayı_1";
            //
            // label2_sayi2
            //
            this.label2_sayi2.AutoSize = true;
            this.label2_sayi2.Location = new System.Drawing.Point(212, 78);
            this.label2_sayi2.Name = "label2_sayi2";
            this.label2_sayi2.Size = new System.Drawing.Size(39, 13);
            this.label2_sayi2.TabIndex = 1;
            this.label2_sayi2.Text = "Sayi_2";
            //
            // sonuc
            //
            this.sonuc.AutoSize = true;
            this.sonuc.Location = new System.Drawing.Point(212, 116);
            this.sonuc.Name = "sonuc";
            this.sonuc.Size = new System.Drawing.Size(38, 13);
            this.sonuc.TabIndex = 2;
            this.sonuc.Text = "Sonuc";
            //
            // textBox1
            //
            this.textBox1.Location = new System.Drawing.Point(284, 40);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(100, 20);
            this.textBox1.TabIndex = 1;
            this.textBox1.Text = "0";
            this.textBox1.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // textBox2
            //
            this.textBox2.Location = new System.Drawing.Point(284, 78);
            this.textBox2.Name = "textBox2";
            this.textBox2.Size = new System.Drawing.Size(100, 20);
            this.textBox2.TabIndex = 2;
            this.textBox2.Text = "0";
            this.textBox2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // textBox3
            //
            this.textBox3.Location = new System.Drawing.Point(284, 116);
            this.textBox3.Name = "textBox3";
            this.textBox3.Size = new System.Drawing.Size(100, 20);
            this.textBox3.TabIndex = 3;
            this.textBox3.Text = "0";
            this.textBox3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // button1_textBox_topla
            //
            this.button1_textBox_topla.BackColor = System.Drawing.Color.Gold;
            this.button1_textBox_topla.Location = new System.Drawing.Point(236, 181);
            this.button1_textBox_topla.Name = "button1_textBox_topla";
            this.button1_textBox_topla.Size = new System.Drawing.Size(90, 23);
            this.button1_textBox_topla.TabIndex = 6;
            this.button1_textBox_topla.Text = "Toplama";
            this.button1_textBox_topla.UseVisualStyleBackColor = false;
            this.button1_textBox_topla.Click += new System.EventHandler(this.button1_textBox_topla_Click);
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(672, 116);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(68, 13);
            this.label1.TabIndex = 7;
            this.label1.Text = "Sayıyı_Giriniz";
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(672, 78);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(150, 13);
            this.label2.TabIndex = 8;
            this.label2.Text = "Girilen_Sayının_Değerini_Alma";
            //
            // textBox4
            //
            this.textBox4.Location = new System.Drawing.Point(746, 113);
            this.textBox4.Name = "textBox4";
            this.textBox4.Size = new System.Drawing.Size(76, 20);
            this.textBox4.TabIndex = 9;
            this.textBox4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // button2
            //
            this.button2.Location = new System.Drawing.Point(704, 166);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(90, 23);
            this.button2.TabIndex = 10;
            this.button2.Text = "Karesini al";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            //
            // button1
            //
            this.button1.BackColor = System.Drawing.Color.Green;
            this.button1.Location = new System.Drawing.Point(236, 210);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(90, 23);
            this.button1.TabIndex = 11;
            this.button1.Text = "Çıkarma";
            this.button1.UseVisualStyleBackColor = false;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // button3
            //
            this.button3.BackColor = System.Drawing.Color.DodgerBlue;
            this.button3.Location = new System.Drawing.Point(236, 239);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(90, 23);
            this.button3.TabIndex = 12;
            this.button3.Text = "Çarpma";
            this.button3.UseVisualStyleBackColor = false;
            this.button3.Click += new System.EventHandler(this.button3_Click);
            //
            // button4
            //
            this.button4.BackColor = System.Drawing.Color.DarkOrange;
            this.button4.Location = new System.Drawing.Point(236, 268);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(90, 23);
            this.button4.TabIndex = 13;
            this.button4.Text = "Bölme";
            this.button4.UseVisualStyleBackColor = false;
            this.button4.Click += new System.EventHandler(this.button4_Click);
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(562, 306);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(39, 13);
            this.label3.TabIndex = 14;
            this.label3.Text = "Sayı_3";
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(562, 338);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(39, 13);
            this.label4.TabIndex = 15;
            this.label4.Text = "Sayı_4";
            //
            // textBox5
            //
            this.textBox5.Location = new System.Drawing.Point(616, 306);
            this.textBox5.Name = "textBox5";
            this.textBox5.Size = new System.Drawing.Size(100, 20);
            this.textBox5.TabIndex = 16;
            this.textBox5.Text = "0";
            this.textBox5.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // textBox6
            //
            this.textBox6.Location = new System.Drawing.Point(616, 338);
            this.textBox6.Name = "textBox6";
            this.textBox6.Size = new System.Drawing.Size(100, 20);
            this.textBox6.TabIndex = 17;
            this.textBox6.Text = "0";
            this.textBox6.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // cevap
            //
            this.cevap.BackColor = System.Drawing.Color.Gold;
            this.cevap.Location = new System.Drawing.Point(590, 381);
            this.cevap.Name = "cevap";
            this.cevap.Size = new System.Drawing.Size(90, 23);
            this.cevap.TabIndex = 19;
            this.cevap.Text = "Hesapla";
            this.cevap.UseVisualStyleBackColor = false;
            this.cevap.Click += new System.EventHandler(this.button5_Click);
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1163, 624);
            this.Controls.Add(this.cevap);
            this.Controls.Add(this.textBox6);
            this.Controls.Add(this.textBox5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.textBox4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.button1_textBox_topla);
            this.Controls.Add(this.textBox3);
            this.Controls.Add(this.textBox2);
            this.Controls.Add(this.textBox1);
            this.Controls.Add(this.sonuc);
            this.Controls.Add(this.label2_sayi2);
            this.Controls.Add(this.label1_sayi1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1_sayi1;
        private System.Windows.Forms.Label label2_sayi2;
        private System.Windows.Forms.Label sonuc;
        private System.Windows.Forms.TextBox textBox1;
        private System.Windows.Forms.TextBox textBox2;
        private System.Windows.Forms.TextBox textBox3;
        private System.Windows.Forms.Button button1_textBox_topla;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox textBox4;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox textBox5;
        private System.Windows.Forms.TextBox textBox6;
        private System.Windows.Forms.Button cevap;
    }
}
