namespace Proje_6_Net_Hesaplama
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
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TextBox_td = new System.Windows.Forms.TextBox();
            this.TextBox_md = new System.Windows.Forms.TextBox();
            this.TextBox_ty = new System.Windows.Forms.TextBox();
            this.TextBox_my = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.TextBox_tn = new System.Windows.Forms.TextBox();
            this.TextBox_mn = new System.Windows.Forms.TextBox();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            //
            // label1
            //
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(24, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(73, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Türkçe";
            //
            // label2
            //
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(15, 161);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(102, 25);
            this.label2.TabIndex = 1;
            this.label2.Text = "Matematik";
            //
            // label3
            //
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(181, 16);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(26, 25);
            this.label3.TabIndex = 2;
            this.label3.Text = "D";
            //
            // label4
            //
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(327, 16);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(25, 25);
            this.label4.TabIndex = 3;
            this.label4.Text = "Y";
            //
            // TextBox_td
            //
            this.TextBox_td.Location = new System.Drawing.Point(147, 52);
            this.TextBox_td.Multiline = true;
            this.TextBox_td.Name = "TextBox_td";
            this.TextBox_td.Size = new System.Drawing.Size(90, 42);
            this.TextBox_td.TabIndex = 4;
            this.TextBox_td.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // TextBox_md
            //
            this.TextBox_md.Location = new System.Drawing.Point(147, 143);
            this.TextBox_md.Multiline = true;
            this.TextBox_md.Name = "TextBox_md";
            this.TextBox_md.Size = new System.Drawing.Size(90, 43);
            this.TextBox_md.TabIndex = 5;
            this.TextBox_md.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // TextBox_ty
            //
            this.TextBox_ty.Location = new System.Drawing.Point(289, 52);
            this.TextBox_ty.Multiline = true;
            this.TextBox_ty.Name = "TextBox_ty";
            this.TextBox_ty.Size = new System.Drawing.Size(90, 42);
            this.TextBox_ty.TabIndex = 6;
            this.TextBox_ty.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // TextBox_my
            //
            this.TextBox_my.Location = new System.Drawing.Point(289, 143);
            this.TextBox_my.Multiline = true;
            this.TextBox_my.Name = "TextBox_my";
            this.TextBox_my.Size = new System.Drawing.Size(90, 43);
            this.TextBox_my.TabIndex = 7;
            this.TextBox_my.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            //
            // label5
            //
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 15F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(423, 16);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(100, 25);
            this.label5.TabIndex = 8;
            this.label5.Text = "Net Sayısı";
            //
            // TextBox_tn
            //
            this.TextBox_tn.Location = new System.Drawing.Point(433, 52);
            this.TextBox_tn.Multiline = true;
            this.TextBox_tn.Name = "TextBox_tn";
            this.TextBox_tn.ReadOnly = true;
            this.TextBox_tn.Size = new System.Drawing.Size(90, 42);
            this.TextBox_tn.TabIndex = 9;
            //
            // TextBox_mn
            //
            this.TextBox_mn.Location = new System.Drawing.Point(433, 143);
            this.TextBox_mn.Multiline = true;
            this.TextBox_mn.Name = "TextBox_mn";
            this.TextBox_mn.ReadOnly = true;
            this.TextBox_mn.Size = new System.Drawing.Size(90, 43);
            this.TextBox_mn.TabIndex = 10;
            //
            // button1
            //
            this.button1.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.button1.Location = new System.Drawing.Point(559, 52);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(125, 134);
            this.button1.TabIndex = 11;
            this.button1.Text = "Hesapla";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            //
            // groupBox1
            //
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Controls.Add(this.button1);
            this.groupBox1.Controls.Add(this.label2);
            this.groupBox1.Controls.Add(this.TextBox_mn);
            this.groupBox1.Controls.Add(this.TextBox_td);
            this.groupBox1.Controls.Add(this.TextBox_tn);
            this.groupBox1.Controls.Add(this.TextBox_md);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.label3);
            this.groupBox1.Controls.Add(this.TextBox_my);
            this.groupBox1.Controls.Add(this.label4);
            this.groupBox1.Controls.Add(this.TextBox_ty);
            this.groupBox1.Location = new System.Drawing.Point(238, 165);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(711, 256);
            this.groupBox1.TabIndex = 12;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Sınav 1. Oturum";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1168, 622);
            this.Controls.Add(this.groupBox1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox TextBox_td;
        private System.Windows.Forms.TextBox TextBox_md;
        private System.Windows.Forms.TextBox TextBox_ty;
        private System.Windows.Forms.TextBox TextBox_my;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox TextBox_tn;
        private System.Windows.Forms.TextBox TextBox_mn;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}
