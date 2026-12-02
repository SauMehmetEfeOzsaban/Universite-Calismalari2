namespace NDP_PROJE_ÖDEVİ_
{
    partial class AnaMenuForm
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
            this.label1 = new System.Windows.Forms.Label();
            this.btnMekan = new System.Windows.Forms.Button();
            this.btnOturan = new System.Windows.Forms.Button();
            this.btnOdeme = new System.Windows.Forms.Button();
            this.btnKullanim = new System.Windows.Forms.Button();
            this.btnCikis = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(162)));
            this.label1.ForeColor = System.Drawing.Color.MidnightBlue;
            this.label1.Location = new System.Drawing.Point(47, 61);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(287, 32);
            this.label1.TabIndex = 0;
            this.label1.Text = "Tatil Sitesi Yönetimi";
            // 
            // btnMekan
            // 
            this.btnMekan.Location = new System.Drawing.Point(118, 163);
            this.btnMekan.Name = "btnMekan";
            this.btnMekan.Size = new System.Drawing.Size(148, 33);
            this.btnMekan.TabIndex = 1;
            this.btnMekan.Text = "Mekan Menüsü";
            this.btnMekan.UseVisualStyleBackColor = true;
            this.btnMekan.Click += new System.EventHandler(this.btnMekan_Click_1);
            // 
            // btnOturan
            // 
            this.btnOturan.Location = new System.Drawing.Point(118, 218);
            this.btnOturan.Name = "btnOturan";
            this.btnOturan.Size = new System.Drawing.Size(148, 33);
            this.btnOturan.TabIndex = 2;
            this.btnOturan.Text = "Oturan Menüsü";
            this.btnOturan.UseVisualStyleBackColor = true;
            this.btnOturan.Click += new System.EventHandler(this.btnOturan_Click_1);
            // 
            // btnOdeme
            // 
            this.btnOdeme.Location = new System.Drawing.Point(118, 273);
            this.btnOdeme.Name = "btnOdeme";
            this.btnOdeme.Size = new System.Drawing.Size(148, 33);
            this.btnOdeme.TabIndex = 3;
            this.btnOdeme.Text = "Ödeme Menüsü";
            this.btnOdeme.UseVisualStyleBackColor = true;
            this.btnOdeme.Click += new System.EventHandler(this.btnOdeme_Click_1);
            // 
            // btnKullanim
            // 
            this.btnKullanim.Location = new System.Drawing.Point(118, 332);
            this.btnKullanim.Name = "btnKullanim";
            this.btnKullanim.Size = new System.Drawing.Size(148, 33);
            this.btnKullanim.TabIndex = 4;
            this.btnKullanim.Text = "Kullanım Menüsü";
            this.btnKullanim.UseVisualStyleBackColor = true;
            this.btnKullanim.Click += new System.EventHandler(this.btnKullanim_Click_1);
            // 
            // btnCikis
            // 
            this.btnCikis.Location = new System.Drawing.Point(129, 382);
            this.btnCikis.Name = "btnCikis";
            this.btnCikis.Size = new System.Drawing.Size(126, 33);
            this.btnCikis.TabIndex = 5;
            this.btnCikis.Text = "Çıkış";
            this.btnCikis.UseVisualStyleBackColor = true;
            this.btnCikis.Click += new System.EventHandler(this.btnCikis_Click_1);
            // 
            // AnaMenuForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(386, 457);
            this.Controls.Add(this.btnCikis);
            this.Controls.Add(this.btnKullanim);
            this.Controls.Add(this.btnOdeme);
            this.Controls.Add(this.btnOturan);
            this.Controls.Add(this.btnMekan);
            this.Controls.Add(this.label1);
            this.Name = "AnaMenuForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Ana Menü";
            this.Load += new System.EventHandler(this.AnaMenuForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnMekan;
        private System.Windows.Forms.Button btnOturan;
        private System.Windows.Forms.Button btnOdeme;
        private System.Windows.Forms.Button btnKullanim;
        private System.Windows.Forms.Button btnCikis;
    }
}