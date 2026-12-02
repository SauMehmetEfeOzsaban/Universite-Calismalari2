namespace Nesneye_Dayalı_Programlama_Ödev_2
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
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.buttonbaslat = new System.Windows.Forms.Button();
            this.buttonyukle = new System.Windows.Forms.Button();
            this.buttoncikis = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // comboBox1
            // 
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Location = new System.Drawing.Point(30, 21);
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(282, 24);
            this.comboBox1.TabIndex = 0;
            this.comboBox1.SelectedIndexChanged += new System.EventHandler(this.comboBox1_SelectedIndexChanged);
            // 
            // buttonbaslat
            // 
            this.buttonbaslat.Location = new System.Drawing.Point(130, 216);
            this.buttonbaslat.Name = "buttonbaslat";
            this.buttonbaslat.Size = new System.Drawing.Size(100, 30);
            this.buttonbaslat.TabIndex = 1;
            this.buttonbaslat.Text = "Başlat";
            this.buttonbaslat.UseVisualStyleBackColor = true;
            this.buttonbaslat.Click += new System.EventHandler(this.buttonbaslat_Click_1);
            // 
            // buttonyukle
            // 
            this.buttonyukle.Location = new System.Drawing.Point(130, 283);
            this.buttonyukle.Name = "buttonyukle";
            this.buttonyukle.Size = new System.Drawing.Size(100, 30);
            this.buttonyukle.TabIndex = 2;
            this.buttonyukle.Text = "Yükle";
            this.buttonyukle.UseVisualStyleBackColor = true;
            this.buttonyukle.Click += new System.EventHandler(this.buttonyukle_Click);
            // 
            // buttoncikis
            // 
            this.buttoncikis.Location = new System.Drawing.Point(130, 347);
            this.buttoncikis.Name = "buttoncikis";
            this.buttoncikis.Size = new System.Drawing.Size(100, 30);
            this.buttoncikis.TabIndex = 3;
            this.buttoncikis.Text = "Çıkış";
            this.buttoncikis.UseVisualStyleBackColor = true;
            this.buttoncikis.Click += new System.EventHandler(this.buttoncikis_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(55, 69);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(247, 28);
            this.label1.TabIndex = 4;
            this.label1.Text = "Kelime Ezber Oyunu";
            this.label1.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.comboBox1);
            this.groupBox1.Location = new System.Drawing.Point(12, 123);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(337, 56);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Sözlük";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(361, 401);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.buttoncikis);
            this.Controls.Add(this.buttonyukle);
            this.Controls.Add(this.buttonbaslat);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Kelime Ezber";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.Button buttonbaslat;
        private System.Windows.Forms.Button buttonyukle;
        private System.Windows.Forms.Button buttoncikis;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox1;
    }
}

