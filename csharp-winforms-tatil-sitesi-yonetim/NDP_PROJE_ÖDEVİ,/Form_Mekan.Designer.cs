namespace NDP_PROJE_ÖDEVİ_
{
    partial class Form_Mekan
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
            this.listBox_Mekanlar = new System.Windows.Forms.ListBox();
            this.btnlistele = new System.Windows.Forms.Button();
            this.btnmekansil = new System.Windows.Forms.Button();
            this.btndüzenle = new System.Windows.Forms.Button();
            this.txtMekanNo = new System.Windows.Forms.TextBox();
            this.txtMekanAlan = new System.Windows.Forms.TextBox();
            this.txtKatNo = new System.Windows.Forms.TextBox();
            this.txtDaireNo = new System.Windows.Forms.TextBox();
            this.grpboxMekan = new System.Windows.Forms.GroupBox();
            this.comboxMekanadi = new System.Windows.Forms.ComboBox();
            this.grpboxDaire = new System.Windows.Forms.GroupBox();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.btnMKaydet = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.btnekle = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnGeri = new System.Windows.Forms.Button();
            this.grpboxMekan.SuspendLayout();
            this.grpboxDaire.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBox_Mekanlar
            // 
            this.listBox_Mekanlar.FormattingEnabled = true;
            this.listBox_Mekanlar.ItemHeight = 16;
            this.listBox_Mekanlar.Location = new System.Drawing.Point(157, 21);
            this.listBox_Mekanlar.Name = "listBox_Mekanlar";
            this.listBox_Mekanlar.Size = new System.Drawing.Size(693, 196);
            this.listBox_Mekanlar.TabIndex = 3;
            // 
            // btnlistele
            // 
            this.btnlistele.Location = new System.Drawing.Point(382, 223);
            this.btnlistele.Name = "btnlistele";
            this.btnlistele.Size = new System.Drawing.Size(176, 39);
            this.btnlistele.TabIndex = 4;
            this.btnlistele.Text = "Mekanları Listele";
            this.btnlistele.UseVisualStyleBackColor = true;
            this.btnlistele.Click += new System.EventHandler(this.btnlistele_Click);
            // 
            // btnmekansil
            // 
            this.btnmekansil.Location = new System.Drawing.Point(124, 165);
            this.btnmekansil.Name = "btnmekansil";
            this.btnmekansil.Size = new System.Drawing.Size(112, 32);
            this.btnmekansil.TabIndex = 5;
            this.btnmekansil.Text = "Mekan Sil";
            this.btnmekansil.UseVisualStyleBackColor = true;
            this.btnmekansil.Click += new System.EventHandler(this.btnmekansil_Click);
            // 
            // btndüzenle
            // 
            this.btndüzenle.Location = new System.Drawing.Point(242, 165);
            this.btndüzenle.Name = "btndüzenle";
            this.btndüzenle.Size = new System.Drawing.Size(134, 32);
            this.btndüzenle.TabIndex = 6;
            this.btndüzenle.Text = "Mekan Düzenle";
            this.btndüzenle.UseVisualStyleBackColor = true;
            this.btndüzenle.Click += new System.EventHandler(this.btndüzenle_Click);
            // 
            // txtMekanNo
            // 
            this.txtMekanNo.Location = new System.Drawing.Point(123, 76);
            this.txtMekanNo.Name = "txtMekanNo";
            this.txtMekanNo.Size = new System.Drawing.Size(152, 22);
            this.txtMekanNo.TabIndex = 7;
            // 
            // txtMekanAlan
            // 
            this.txtMekanAlan.Location = new System.Drawing.Point(122, 123);
            this.txtMekanAlan.Name = "txtMekanAlan";
            this.txtMekanAlan.Size = new System.Drawing.Size(153, 22);
            this.txtMekanAlan.TabIndex = 9;
            // 
            // txtKatNo
            // 
            this.txtKatNo.Location = new System.Drawing.Point(100, 93);
            this.txtKatNo.Name = "txtKatNo";
            this.txtKatNo.Size = new System.Drawing.Size(100, 22);
            this.txtKatNo.TabIndex = 10;
            // 
            // txtDaireNo
            // 
            this.txtDaireNo.Location = new System.Drawing.Point(100, 48);
            this.txtDaireNo.Name = "txtDaireNo";
            this.txtDaireNo.Size = new System.Drawing.Size(100, 22);
            this.txtDaireNo.TabIndex = 11;
            // 
            // grpboxMekan
            // 
            this.grpboxMekan.Controls.Add(this.comboxMekanadi);
            this.grpboxMekan.Controls.Add(this.grpboxDaire);
            this.grpboxMekan.Controls.Add(this.btnMKaydet);
            this.grpboxMekan.Controls.Add(this.label3);
            this.grpboxMekan.Controls.Add(this.label2);
            this.grpboxMekan.Controls.Add(this.label1);
            this.grpboxMekan.Controls.Add(this.btnekle);
            this.grpboxMekan.Controls.Add(this.txtMekanNo);
            this.grpboxMekan.Controls.Add(this.btndüzenle);
            this.grpboxMekan.Controls.Add(this.txtMekanAlan);
            this.grpboxMekan.Controls.Add(this.btnmekansil);
            this.grpboxMekan.Location = new System.Drawing.Point(28, 22);
            this.grpboxMekan.Name = "grpboxMekan";
            this.grpboxMekan.Size = new System.Drawing.Size(794, 203);
            this.grpboxMekan.TabIndex = 12;
            this.grpboxMekan.TabStop = false;
            this.grpboxMekan.Text = "Mekan";
            // 
            // comboxMekanadi
            // 
            this.comboxMekanadi.FormattingEnabled = true;
            this.comboxMekanadi.Location = new System.Drawing.Point(123, 33);
            this.comboxMekanadi.Name = "comboxMekanadi";
            this.comboxMekanadi.Size = new System.Drawing.Size(152, 24);
            this.comboxMekanadi.TabIndex = 18;
            this.comboxMekanadi.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // grpboxDaire
            // 
            this.grpboxDaire.Controls.Add(this.label5);
            this.grpboxDaire.Controls.Add(this.label4);
            this.grpboxDaire.Controls.Add(this.txtDaireNo);
            this.grpboxDaire.Controls.Add(this.txtKatNo);
            this.grpboxDaire.Location = new System.Drawing.Point(540, 21);
            this.grpboxDaire.Name = "grpboxDaire";
            this.grpboxDaire.Size = new System.Drawing.Size(230, 142);
            this.grpboxDaire.TabIndex = 13;
            this.grpboxDaire.TabStop = false;
            this.grpboxDaire.Text = "Daire";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(25, 48);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(67, 18);
            this.label5.TabIndex = 13;
            this.label5.Text = "Daire No";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(25, 95);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(54, 18);
            this.label4.TabIndex = 12;
            this.label4.Text = "Kat No";
            // 
            // btnMKaydet
            // 
            this.btnMKaydet.Location = new System.Drawing.Point(382, 165);
            this.btnMKaydet.Name = "btnMKaydet";
            this.btnMKaydet.Size = new System.Drawing.Size(133, 32);
            this.btnMKaydet.TabIndex = 14;
            this.btnMKaydet.Text = "Mekanları Kaydet";
            this.btnMKaydet.UseVisualStyleBackColor = true;
            this.btnMKaydet.Click += new System.EventHandler(this.btnMKaydet_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(16, 78);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 20);
            this.label3.TabIndex = 17;
            this.label3.Text = "Mekan No";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label2.Location = new System.Drawing.Point(16, 123);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 20);
            this.label2.TabIndex = 16;
            this.label2.Text = "Alan";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(13, 37);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(97, 20);
            this.label1.TabIndex = 15;
            this.label1.Text = "Mekan Türü";
            // 
            // btnekle
            // 
            this.btnekle.Location = new System.Drawing.Point(6, 165);
            this.btnekle.Name = "btnekle";
            this.btnekle.Size = new System.Drawing.Size(112, 32);
            this.btnekle.TabIndex = 14;
            this.btnekle.Text = "Mekan Ekle";
            this.btnekle.UseVisualStyleBackColor = true;
            this.btnekle.Click += new System.EventHandler(this.btnekle_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.listBox_Mekanlar);
            this.groupBox1.Controls.Add(this.btnlistele);
            this.groupBox1.Location = new System.Drawing.Point(28, 247);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(925, 273);
            this.groupBox1.TabIndex = 13;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Mekan Listeleme";
            // 
            // btnGeri
            // 
            this.btnGeri.Location = new System.Drawing.Point(977, 470);
            this.btnGeri.Name = "btnGeri";
            this.btnGeri.Size = new System.Drawing.Size(112, 34);
            this.btnGeri.TabIndex = 5;
            this.btnGeri.Text = "🏠 Ana Menü";
            this.btnGeri.UseVisualStyleBackColor = true;
            this.btnGeri.Click += new System.EventHandler(this.btnGeri_Click);
            // 
            // Form_Mekan
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1101, 532);
            this.Controls.Add(this.btnGeri);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.grpboxMekan);
            this.Name = "Form_Mekan";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Mekan Menüsü";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpboxMekan.ResumeLayout(false);
            this.grpboxMekan.PerformLayout();
            this.grpboxDaire.ResumeLayout(false);
            this.grpboxDaire.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListBox listBox_Mekanlar;
        private System.Windows.Forms.Button btnlistele;
        private System.Windows.Forms.Button btnmekansil;
        private System.Windows.Forms.Button btndüzenle;
        private System.Windows.Forms.TextBox txtMekanNo;
        private System.Windows.Forms.TextBox txtMekanAlan;
        private System.Windows.Forms.TextBox txtKatNo;
        private System.Windows.Forms.TextBox txtDaireNo;
        private System.Windows.Forms.GroupBox grpboxMekan;
        private System.Windows.Forms.GroupBox grpboxDaire;
        private System.Windows.Forms.Button btnekle;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnMKaydet;
        private System.Windows.Forms.ComboBox comboxMekanadi;
        private System.Windows.Forms.Button btnGeri;
    }
}

