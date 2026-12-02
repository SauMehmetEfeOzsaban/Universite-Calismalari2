namespace NDP_PROJE_ÖDEVİ_
{
    partial class Form_Kullanim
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
            this.txtDaireNo = new System.Windows.Forms.TextBox();
            this.cmbKullanimTur = new System.Windows.Forms.ComboBox();
            this.btnKaydet = new System.Windows.Forms.Button();
            this.lstKayitlar = new System.Windows.Forms.ListBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpTarih = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnFitnesList = new System.Windows.Forms.Button();
            this.btnHavuzList = new System.Windows.Forms.Button();
            this.btnHepsiList = new System.Windows.Forms.Button();
            this.btnSil_Click = new System.Windows.Forms.Button();
            this.label6 = new System.Windows.Forms.Label();
            this.btnCikis = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtDaireNo
            // 
            this.txtDaireNo.Location = new System.Drawing.Point(181, 145);
            this.txtDaireNo.Name = "txtDaireNo";
            this.txtDaireNo.Size = new System.Drawing.Size(186, 22);
            this.txtDaireNo.TabIndex = 0;
            // 
            // cmbKullanimTur
            // 
            this.cmbKullanimTur.FormattingEnabled = true;
            this.cmbKullanimTur.Location = new System.Drawing.Point(193, 71);
            this.cmbKullanimTur.Name = "cmbKullanimTur";
            this.cmbKullanimTur.Size = new System.Drawing.Size(186, 24);
            this.cmbKullanimTur.TabIndex = 1;
            // 
            // btnKaydet
            // 
            this.btnKaydet.Location = new System.Drawing.Point(181, 297);
            this.btnKaydet.Name = "btnKaydet";
            this.btnKaydet.Size = new System.Drawing.Size(154, 39);
            this.btnKaydet.TabIndex = 3;
            this.btnKaydet.Text = "Kullanım Kaydet";
            this.btnKaydet.UseVisualStyleBackColor = true;
            this.btnKaydet.Click += new System.EventHandler(this.btnKaydet_Click);
            // 
            // lstKayitlar
            // 
            this.lstKayitlar.FormattingEnabled = true;
            this.lstKayitlar.ItemHeight = 16;
            this.lstKayitlar.Location = new System.Drawing.Point(454, 12);
            this.lstKayitlar.Name = "lstKayitlar";
            this.lstKayitlar.Size = new System.Drawing.Size(437, 324);
            this.lstKayitlar.TabIndex = 4;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.label1.Location = new System.Drawing.Point(12, 71);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(163, 22);
            this.label1.TabIndex = 6;
            this.label1.Text = "Hangi Tür Kullanım";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label3.Location = new System.Drawing.Point(27, 143);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(81, 22);
            this.label3.TabIndex = 8;
            this.label3.Text = "Daire No";
            // 
            // dtpTarih
            // 
            this.dtpTarih.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTarih.Location = new System.Drawing.Point(181, 225);
            this.dtpTarih.Name = "dtpTarih";
            this.dtpTarih.Size = new System.Drawing.Size(186, 22);
            this.dtpTarih.TabIndex = 9;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label4.Location = new System.Drawing.Point(27, 225);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(52, 22);
            this.label4.TabIndex = 10;
            this.label4.Text = "Tarih";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label5.Location = new System.Drawing.Point(12, 303);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(127, 22);
            this.label5.TabIndex = 11;
            this.label5.Text = "Daireyi Kaydet";
            // 
            // btnFitnesList
            // 
            this.btnFitnesList.Location = new System.Drawing.Point(581, 342);
            this.btnFitnesList.Name = "btnFitnesList";
            this.btnFitnesList.Size = new System.Drawing.Size(152, 34);
            this.btnFitnesList.TabIndex = 13;
            this.btnFitnesList.Text = "Fitness Listele";
            this.btnFitnesList.UseVisualStyleBackColor = true;
            this.btnFitnesList.Click += new System.EventHandler(this.btnFitnesList_Click);
            // 
            // btnHavuzList
            // 
            this.btnHavuzList.Location = new System.Drawing.Point(423, 342);
            this.btnHavuzList.Name = "btnHavuzList";
            this.btnHavuzList.Size = new System.Drawing.Size(152, 34);
            this.btnHavuzList.TabIndex = 14;
            this.btnHavuzList.Text = "Havuz Listele";
            this.btnHavuzList.UseVisualStyleBackColor = true;
            this.btnHavuzList.Click += new System.EventHandler(this.btnHavuzList_Click);
            // 
            // btnHepsiList
            // 
            this.btnHepsiList.Location = new System.Drawing.Point(739, 341);
            this.btnHepsiList.Name = "btnHepsiList";
            this.btnHepsiList.Size = new System.Drawing.Size(152, 34);
            this.btnHepsiList.TabIndex = 15;
            this.btnHepsiList.Text = "Tümünü Listele";
            this.btnHepsiList.UseVisualStyleBackColor = true;
            this.btnHepsiList.Click += new System.EventHandler(this.btnHepsiList_Click);
            // 
            // btnSil_Click
            // 
            this.btnSil_Click.Location = new System.Drawing.Point(181, 341);
            this.btnSil_Click.Name = "btnSil_Click";
            this.btnSil_Click.Size = new System.Drawing.Size(154, 37);
            this.btnSil_Click.TabIndex = 16;
            this.btnSil_Click.Text = "Kayıt Sil";
            this.btnSil_Click.UseVisualStyleBackColor = true;
            this.btnSil_Click.Click += new System.EventHandler(this.btnSil_Click_Click);
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label6.Location = new System.Drawing.Point(18, 346);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(75, 22);
            this.label6.TabIndex = 17;
            this.label6.Text = "Kayıt Sil";
            // 
            // btnCikis
            // 
            this.btnCikis.Location = new System.Drawing.Point(836, 391);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(112, 34);
            this.btnCikis.TabIndex = 18;
            this.btnCikis.Text = "🏠 Ana Menü";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click);
            // 
            // Form_Kullanim
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(960, 437);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.btnSil_Click);
            this.Controls.Add(this.btnHepsiList);
            this.Controls.Add(this.btnHavuzList);
            this.Controls.Add(this.btnFitnesList);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dtpTarih);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lstKayitlar);
            this.Controls.Add(this.btnKaydet);
            this.Controls.Add(this.cmbKullanimTur);
            this.Controls.Add(this.txtDaireNo);
            this.Name = "Form_Kullanim";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Havuz ve Fitness Kullanımı";
            this.Load += new System.EventHandler(this.Form_Kullanim_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtDaireNo;
        private System.Windows.Forms.ComboBox cmbKullanimTur;
        private System.Windows.Forms.Button btnKaydet;
        private System.Windows.Forms.ListBox lstKayitlar;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpTarih;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnFitnesList;
        private System.Windows.Forms.Button btnHavuzList;
        private System.Windows.Forms.Button btnHepsiList;
        private System.Windows.Forms.Button btnSil_Click;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Button btnCikis;
    }
}