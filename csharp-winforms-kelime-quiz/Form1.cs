using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nesneye_Dayalı_Programlama_Ödev_2
{
                  /****************************************************************************
                  **					  SAKARYA ÜNİVERSİTESİ
                  **			  BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
                  **			      BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
                  **			     NESNEYE DAYALI PROGRAMLAMA DERSİ
                  **					  2024-2025 BAHAR DÖNEMİ
                  **	
                  **				ÖDEV NUMARASI : 2.ÖDEV
                  **				ÖĞRENCİ ADI: Mehmet Efe ÖZSABAN
                  **				ÖĞRENCİ NUMARASI: B241210058
                  **                DERSİN ALINDIĞI GRUP: B GRUBU
                  ****************************************************************************/
    public partial class Form1 : Form
    {
        List<Kelime> sozluk = new List<Kelime>(); // Kelime nesnelerinden oluşan bir liste oluşturdum.
        public Form1()
        {
            InitializeComponent();
        }



        private void buttoncikis_Click(object sender, EventArgs e)
        {
            Application.Exit(); //  Çıkış butonuna basılırsa uygulamayı kapatır.
        }







        private void Form1_Load(object sender, EventArgs e)
        {

            string[] dosyalar = Directory.GetFiles(Application.StartupPath, "*.txt"); // Uygulamanın bulunduğu klasördeki .txt dosyalarını alır.

            foreach (string dosya in dosyalar) // bulunan her dosyanın ismini combobox1'e ekler
            {
                comboBox1.Items.Add(Path.GetFileNameWithoutExtension(dosya));
            }

            buttonbaslat.Enabled = false; // Başlat butonu en başta kapalı dosya yüklendikten sonra açılır
        }






        private void buttonyukle_Click(object sender, EventArgs e)
        {
            
          //Bu karar yapısını eğer kullanıcı combobox'tan dosya seçmediği halde yükle tuşuna basarsa hata vermesi için yaptım
            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Lütfen bir sözlük dosyası seçiniz.");
                return; // Eğer dosya seçilmemişse, işlem yapılmaz.
            }



            //sözlük listesini temizliyoruz yani daha önce oluşturulan liste yerine başka liste seçilirse eski listedeki kelimeler siliniyor
            sozluk.Clear(); 

            string secilenDosya = comboBox1.SelectedItem.ToString() + ".txt"; // ComboBox'tan seçilen dosyanın ismini alıyoruz ve ".txt" uzantısını ekliyoruz.
            string dosyaYolu = Path.Combine(Application.StartupPath, secilenDosya);// Uygulamanın olduğu klasör ile dosya adını birleştirip dosyanın yolunu buluyoruz.


            //eğer dosya varsa dosyanın tüm satırlarını okuyup foreach ile her satırı \t karakterine göre ayırdım
            
            if (File.Exists(dosyaYolu))   // Dosya mevcut mu kontrol edilir

            {
                string[] satirlar = File.ReadAllLines(dosyaYolu);

                foreach (string satir in satirlar)
                {
                    string[] parcalar = satir.Split('\t');

                    if (parcalar.Length == 2) //txt dosyasında o satırda 2 kelime varsa
                    {
                        Kelime yeniKelime = new Kelime(); //kelime sınıfından Kelime nesnesi oluşturulur 
                        yeniKelime.Ingilizce = parcalar[0].Trim(); //ingilizce kelime buraya eklenir
                        yeniKelime.Turkce = parcalar[1].Trim(); //Türkçe kelime buraya eklenir
                        sozluk.Add(yeniKelime); // ve sözlük listesine eklenir
                    }
                }

                if (sozluk.Count > 0) // eğer sözlük boş değilse yüklendi mesajı verilir
                {
                    MessageBox.Show("Sözlük başarıyla yüklendi."); 
                    buttonbaslat.Enabled = true;
                }
                else  //eğer sözlük boş ise sözluk boş ya da hatalı mesajı verilir
                {
                    MessageBox.Show("Sözlük boş ya da hatalı.");
                }
            }
            else  //dosya bulunamaz ise de hata verir
            {
                MessageBox.Show("Dosya bulunamadı.");
            }
        }

        private void buttonbaslat_Click_1(object sender, EventArgs e) // dosya yüklendikten sonra başlat butonu açılır
        {
            // ve başlata basıldığında Çoktan seçmeli formuna yani form2'ye geçilir
            Form2 quizForm = new Form2();
            quizForm.gelenSozluk = sozluk; //form2'ye yüklenen sözlüğü gönderttim
            quizForm.ShowDialog();

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            buttonbaslat.Enabled = false; // Yeni bir sözlük seçilince başlat butonunu yeniden kapattım.
        }
    }
}
