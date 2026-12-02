namespace NDP_PROJE_ÖDEVİ_
{
    partial class Form_Odeme
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.listBoxOdeme = new System.Windows.Forms.ListBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpOdemeTarihi = new System.Windows.Forms.DateTimePicker();
            this.btnOdemeSil = new System.Windows.Forms.Button();
            this.btnOdemeKaydet = new System.Windows.Forms.Button();
            this.btnOdemeDuzenle = new System.Windows.Forms.Button();
            this.btnOdemeEkle = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtOdemeTutar = new System.Windows.Forms.TextBox();
            this.txtOdemeDaireNo = new System.Windows.Forms.TextBox();
            this.cmbOdemeTuru = new System.Windows.Forms.ComboBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.buttonDaireyeGoreListele = new System.Windows.Forms.Button();
            this.buttonOdemeListele = new System.Windows.Forms.Button();
            this.button1 = new System.Windows.Forms.Button();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // listBoxOdeme
            // 
            this.listBoxOdeme.FormattingEnabled = true;
            this.listBoxOdeme.ItemHeight = 16;
            this.listBoxOdeme.Location = new System.Drawing.Point(13, 32);
            this.listBoxOdeme.Name = "listBoxOdeme";
            this.listBoxOdeme.Size = new System.Drawing.Size(425, 244);
            this.listBoxOdeme.TabIndex = 5;
            this.listBoxOdeme.SelectedIndexChanged += new System.EventHandler(this.listBoxOdeme_SelectedIndexChanged);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.dtpOdemeTarihi);
            this.groupBox2.Controls.Add(this.btnOdemeSil);
            this.groupBox2.Controls.Add(this.btnOdemeKaydet);
            this.groupBox2.Controls.Add(this.btnOdemeDuzenle);
            this.groupBox2.Controls.Add(this.btnOdemeEkle);
            this.groupBox2.Controls.Add(this.label6);
            this.groupBox2.Controls.Add(this.label5);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtOdemeTutar);
            this.groupBox2.Controls.Add(this.txtOdemeDaireNo);
            this.groupBox2.Controls.Add(this.cmbOdemeTuru);
            this.groupBox2.Location = new System.Drawing.Point(12, 12);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(507, 339);
            this.groupBox2.TabIndex = 7;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Ödeme";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.Location = new System.Drawing.Point(58, 231);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(119, 22);
            this.label1.TabIndex = 16;
            this.label1.Text = "Ödeme Tarihi";
            // 
            // dtpOdemeTarihi
            // 
            this.dtpOdemeTarihi.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpOdemeTarihi.Location = new System.Drawing.Point(223, 231);
            this.dtpOdemeTarihi.Name = "dtpOdemeTarihi";
            this.dtpOdemeTarihi.Size = new System.Drawing.Size(200, 22);
            this.dtpOdemeTarihi.TabIndex = 15;
            // 
            // btnOdemeSil
            // 
            this.btnOdemeSil.Location = new System.Drawing.Point(272, 299);
            this.btnOdemeSil.Name = "btnOdemeSil";
            this.btnOdemeSil.Size = new System.Drawing.Size(109, 34);
            this.btnOdemeSil.TabIndex = 14;
            this.btnOdemeSil.Text = "Ödeme Sil";
            this.btnOdemeSil.UseVisualStyleBackColor = true;
            this.btnOdemeSil.Click += new System.EventHandler(this.btnOdemeSil_Click);
            // 
            // btnOdemeKaydet
            // 
            this.btnOdemeKaydet.Location = new System.Drawing.Point(387, 299);
            this.btnOdemeKaydet.Name = "btnOdemeKaydet";
            this.btnOdemeKaydet.Size = new System.Drawing.Size(114, 34);
            this.btnOdemeKaydet.TabIndex = 13;
            this.btnOdemeKaydet.Text = "Ödeme Kaydet";
            this.btnOdemeKaydet.UseVisualStyleBackColor = true;
            // 
            // btnOdemeDuzenle
            // 
            this.btnOdemeDuzenle.Location = new System.Drawing.Point(132, 299);
            this.btnOdemeDuzenle.Name = "btnOdemeDuzenle";
            this.btnOdemeDuzenle.Size = new System.Drawing.Size(134, 34);
            this.btnOdemeDuzenle.TabIndex = 12;
            this.btnOdemeDuzenle.Text = "Ödeme Düzenle";
            this.btnOdemeDuzenle.UseVisualStyleBackColor = true;
            this.btnOdemeDuzenle.Click += new System.EventHandler(this.btnOdemeDuzenle_Click);
            // 
            // btnOdemeEkle
            // 
            this.btnOdemeEkle.Location = new System.Drawing.Point(17, 299);
            this.btnOdemeEkle.Name = "btnOdemeEkle";
            this.btnOdemeEkle.Size = new System.Drawing.Size(109, 34);
            this.btnOdemeEkle.TabIndex = 11;
            this.btnOdemeEkle.Text = "Ödeme Ekle";
            this.btnOdemeEkle.UseVisualStyleBackColor = true;
            this.btnOdemeEkle.Click += new System.EventHandler(this.btnOdemeEkle_Click_1);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(58, 170);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(53, 22);
            this.label6.TabIndex = 10;
            this.label6.Text = "Tutar";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(58, 117);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(81, 22);
            this.label5.TabIndex = 9;
            this.label5.Text = "Daire No";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(58, 69);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(111, 22);
            this.label4.TabIndex = 8;
            this.label4.Text = "Ödeme Türü";
            // 
            // txtOdemeTutar
            // 
            this.txtOdemeTutar.Location = new System.Drawing.Point(223, 170);
            this.txtOdemeTutar.Name = "txtOdemeTutar";
            this.txtOdemeTutar.Size = new System.Drawing.Size(121, 22);
            this.txtOdemeTutar.TabIndex = 2;
            // 
            // txtOdemeDaireNo
            // 
            this.txtOdemeDaireNo.Location = new System.Drawing.Point(223, 117);
            this.txtOdemeDaireNo.Name = "txtOdemeDaireNo";
            this.txtOdemeDaireNo.Size = new System.Drawing.Size(121, 22);
            this.txtOdemeDaireNo.TabIndex = 1;
            // 
            // cmbOdemeTuru
            // 
            this.cmbOdemeTuru.FormattingEnabled = true;
            this.cmbOdemeTuru.Location = new System.Drawing.Point(223, 71);
            this.cmbOdemeTuru.Name = "cmbOdemeTuru";
            this.cmbOdemeTuru.Size = new System.Drawing.Size(121, 24);
            this.cmbOdemeTuru.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.buttonDaireyeGoreListele);
            this.groupBox1.Controls.Add(this.listBoxOdeme);
            this.groupBox1.Controls.Add(this.buttonOdemeListele);
            this.groupBox1.Location = new System.Drawing.Point(536, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(625, 309);
            this.groupBox1.TabIndex = 15;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Listeleme";
            // 
            // buttonDaireyeGoreListele
            // 
            this.buttonDaireyeGoreListele.Location = new System.Drawing.Point(444, 191);
            this.buttonDaireyeGoreListele.Name = "buttonDaireyeGoreListele";
            this.buttonDaireyeGoreListele.Size = new System.Drawing.Size(162, 35);
            this.buttonDaireyeGoreListele.TabIndex = 9;
            this.buttonDaireyeGoreListele.Text = "Daireye Göre Listele";
            this.buttonDaireyeGoreListele.UseVisualStyleBackColor = true;
            this.buttonDaireyeGoreListele.Click += new System.EventHandler(this.buttonDaireyeGoreListele_Click);
            // 
            // buttonOdemeListele
            // 
            this.buttonOdemeListele.Location = new System.Drawing.Point(444, 151);
            this.buttonOdemeListele.Name = "buttonOdemeListele";
            this.buttonOdemeListele.Size = new System.Drawing.Size(162, 34);
            this.buttonOdemeListele.TabIndex = 8;
            this.buttonOdemeListele.Text = "Ödeme Listele ";
            this.buttonOdemeListele.UseVisualStyleBackColor = true;
            this.buttonOdemeListele.Click += new System.EventHandler(this.buttonOdemeListele_Click_1);
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point(1050, 346);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(111, 34);
            this.button1.TabIndex = 16;
            this.button1.Text = "🏠 Ana Menü";
            this.button1.UseVisualStyleBackColor = true;
            // 
            // Form_Odeme
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1173, 392);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox2);
            this.Name = "Form_Odeme";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ödeme Menüsü";
            this.Load += new System.EventHandler(this.Form_Odeme_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ListBox listBoxOdeme;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnOdemeKaydet;
        private System.Windows.Forms.Button btnOdemeDuzenle;
        private System.Windows.Forms.Button btnOdemeEkle;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtOdemeTutar;
        private System.Windows.Forms.TextBox txtOdemeDaireNo;
        private System.Windows.Forms.ComboBox cmbOdemeTuru;
        private System.Windows.Forms.Button btnOdemeSil;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button button1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpOdemeTarihi;
        private System.Windows.Forms.Button buttonDaireyeGoreListele;
        private System.Windows.Forms.Button buttonOdemeListele;
    }
}