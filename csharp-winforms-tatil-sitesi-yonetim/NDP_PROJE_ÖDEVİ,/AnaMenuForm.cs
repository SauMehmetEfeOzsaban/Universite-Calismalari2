using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NDP_PROJE_ÖDEVİ_
{            /****************************************************************************
             **					SAKARYA ÜNİVERSİTESİ
             **				BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
             **				    BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
             **				   NESNEYE DAYALI PROGRAMLAMA DERSİ
             **					2024-2025 BAHAR DÖNEMİ
             **	
             **				ÖDEV NUMARASI:PROJE
             **				ÖĞRENCİ ADI: Mehmet Efe ÖZSABAN
             **				ÖĞRENCİ NUMARASI: B241210058
             **                         DERSİN ALINDIĞI GRUP:B GRUBU
             ****************************************************************************/
    public partial class AnaMenuForm : Form
    {
        public AnaMenuForm()
        {
            InitializeComponent();
        }

        private void AnaMenuForm_Load(object sender, EventArgs e)
        {

        }


        private void btnMekan_Click_1(object sender, EventArgs e) //Mekan Menüsü bUTONU
        {
            Form_Mekan mekanForm = new Form_Mekan(); //yeni bir form mekan nesnesi oluşturur ynai kullanıcı tıklarsa bu form gösterilcek
            mekanForm.Show(); // oluşturulan form gösterilir
        }

        private void btnOturan_Click_1(object sender, EventArgs e) //Oturan Menüsü bUTONU
        {
            Form_Oturan oturanForm = new Form_Oturan();//yeni bir form Oturan nesnesi oluşturur ynai kullanıcı tıklarsa bu form gösterilcek
            oturanForm.Show(); // oluşturulan form gösterilir
        }

        private void btnOdeme_Click_1(object sender, EventArgs e)//Ödeme Menüsü bUTONU
        {
            Form_Odeme odemeForm = new Form_Odeme(); //yeni bir ödeme form nesnesi oluşturur yani kullanıcı tıklarsa bu form gösterilcek
            odemeForm.Show();// oluşturulan form gösterilir
        }

        private void btnKullanim_Click_1(object sender, EventArgs e) //Kullanım Menüsü bUTONU
        {
            Form_Kullanim kullanimForm = new Form_Kullanim(); //yeni bir kullanımform nesnesi oluşturur yani kullanıcı tıklarsa bu form gösterilcek
            kullanimForm.Show(); // oluşturulan form gösterilir
        }

        private void btnCikis_Click_1(object sender, EventArgs e) //Çıkış bUTONU
        {
            Application.Exit(); // uygulamayı kapatır
        }
    }
}
    
    
    
   
