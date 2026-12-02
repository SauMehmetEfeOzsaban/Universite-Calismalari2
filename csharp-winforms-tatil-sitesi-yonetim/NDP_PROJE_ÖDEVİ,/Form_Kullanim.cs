using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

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
    public partial class Form_Kullanim : Form
    {
        public Form_Kullanim()
        {
            InitializeComponent();
        }

        private void btnKaydet_Click(object sender, EventArgs e)  // Kaydet Butonu
        {
            string daireNo = txtDaireNo.Text.Trim();   // Kullanıcının girdiği daire numarası alınıyor
            string kullanimTur = cmbKullanimTur.Text; // ComboBox’tan seçilen kullanım türü alınıyor (Havuz ya da Fitness)

            if (string.IsNullOrEmpty(daireNo)) //Daire Numarası Boş ise Uyarı Veriyor
            {
                MessageBox.Show("Lütfen daire numarası girin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
             
            //Kullanım Türü Boş Bırakılsa Hata ver
            if (string.IsNullOrEmpty(kullanimTur))
            {
                MessageBox.Show("Lütfen kullanım türünü seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Data.txt Dosyası bulunmazsa hata ver , burası o dairede kimse oturuyor mu kontrolü için data.txt dosyasınına nakildiği için
            if (!File.Exists("Data.txt"))
            {
                MessageBox.Show("Data.txt bulunamadı!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string[] satirlar = File.ReadAllLines("Data.txt");  // Data.txt de ki tüm satırları okur 

            List<string> oturanIsimleri = new List<string>(); // dairedeki kişilerin isimlerini tutan liste 

            foreach (var s in satirlar) //satır satır dolaşarak dairedeki kişileri listeler
            {
                if (s.Contains($"Daire: {daireNo}"))  // ilgili daireyi bulur
                {
                    if (s.Contains("Aile Reisi -"))
                    {
                        int baslangic = s.IndexOf("Aile Reisi -") + "Aile Reisi -".Length;
                        int daireIndex = s.IndexOf(" - Daire:");
                        if (daireIndex > baslangic)
                        {
                            string isimKismi = s.Substring(baslangic, daireIndex - baslangic).Trim();
                            oturanIsimleri.Add("Aile Reisi: " + isimKismi);
                        }
                    }
                    else if (s.Contains("Misafir -"))
                    {
                        int baslangic = s.IndexOf("Misafir -") + "Misafir -".Length;
                        int daireIndex = s.IndexOf(" - Daire:");
                        if (daireIndex > baslangic)
                        {
                            string isimKismi = s.Substring(baslangic, daireIndex - baslangic).Trim();
                            oturanIsimleri.Add("Misafir: " + isimKismi);
                        }
                    }
                }
            }


            //daire dosyada var mı kontrol et
            bool daireVar = satirlar.Any(s =>
            {
                int index = s.IndexOf("Daire:");
                if (index == -1) return false;
                string kalan = s.Substring(index + 6).Trim();
                string[] parcalar = kalan.Split(' ');
                return parcalar[0] == daireNo;
            });

            // dairede kimse yoksa bu uyarıyı verir
            if (!daireVar)
            {
                MessageBox.Show("Bu dairede kimse oturmuyor.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // borcuYok adında değişkenim Odeme. txt dosyasında gider ve ödemelerde o daire ödeme yapmış mı diye kontrol eder
            bool borcuYok = false;
            if (File.Exists("Odeme.txt"))
            {
                string[] odemeler = File.ReadAllLines("Odeme.txt");
                borcuYok = odemeler.Any(s => s.Contains($"Daire:{daireNo}"));
            }

            string tarih = dtpTarih.Value.ToString("dd.MM.yyyy"); // tarihi dd.MM.yyyy formatında aldırdım
            string durum = borcuYok ? "Kullandırıldı" : "Kullandırılmadı - BORÇLU!";  // durum borç bilgisine göre belirleniyor
            string kayit = $"Daire:{daireNo} - {kullanimTur} - Tarih:{tarih} - {durum}"; // kayıt formatını oluşturdum

            lstKayitlar.Items.Add(kayit); // listboxa kayıtı ekledim

            // Kaydı hangi kullanım türü seçildi ise o dosyaya yazdırdım
            if (kullanimTur == "Havuz")
                File.AppendAllText("HavuzKul.txt", kayit + Environment.NewLine);
            else if (kullanimTur == "Fitness")
                File.AppendAllText("Fitness.txt", kayit + Environment.NewLine);

            // Oturanın bilgilerini mesaj olarak gösterdim
            string oturanBilgisi = string.Join("\n", oturanIsimleri);

            if (borcuYok)
            {
                MessageBox.Show("Kayıt işlemi tamamlandı. Kullanım onaylandı.\n\n" +
                                "Dairedeki kişiler:\n" + oturanBilgisi,
                                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Daire borçlu. Kullanım kaydedildi ancak izin verilmedi.\n\n" +
                                "Dairedeki kişiler:\n" + oturanBilgisi,
                                "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        // form yüklendiği gibi combobox a Havuz ve Fitness seçeneklerini ekler
        private void Form_Kullanim_Load(object sender, EventArgs e)
        {
            cmbKullanimTur.Items.Add("Havuz");
            cmbKullanimTur.Items.Add("Fitness");
        }

        // bu buton Sadece Havuz Kullanımı listeler önce listboxı temızler ardından HavuzKul.txt ye giderek Havuz kullanımını listeler
        private void btnHavuzList_Click(object sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();

            lstKayitlar.Items.Clear();

            if (File.Exists("HavuzKul.txt"))
                lstKayitlar.Items.AddRange(File.ReadAllLines("HavuzKul.txt"));
        }

        //Bu buton Direkt Tüm kullanımları listeler hem fitness hem havuz
        private void btnHepsiList_Click(object sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();

            if (File.Exists("HavuzKul.txt"))
                lstKayitlar.Items.AddRange(File.ReadAllLines("HavuzKul.txt"));

            if (File.Exists("Fitness.txt"))
                lstKayitlar.Items.AddRange(File.ReadAllLines("Fitness.txt"));
        }

        // Bu buton sadece Fitness kullanımını listeler
        private void btnFitnesList_Click(object sender, EventArgs e)
        {
            lstKayitlar.Items.Clear();

            if (File.Exists("Fitness.txt"))
                lstKayitlar.Items.AddRange(File.ReadAllLines("Fitness.txt"));
        }


        // bu buton kullanım kayıdını siler
        private void btnSil_Click_Click(object sender, EventArgs e)
        {

            // EĞER LİSTBOXTAN silinecek kısım seçilmez ise messagebox ilehata verir
            if (lstKayitlar.SelectedItem == null)
            {
                MessageBox.Show("Lütfen silmek için bir kayıt seçin.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // secilen kayıt adında bir değişken oluşturdum bu değişken listboxtan seçilen ögeyi tutar
            string secilenKayit = lstKayitlar.SelectedItem.ToString();
            lstKayitlar.Items.Remove(secilenKayit);  // ve o ögeyi listboxtan çıkarır

            string dosyaAdi = "";

            // kayıt hangi dosyaya aitse onu bulur ve o dosyadan da siler eğer farklı dosya ise hata verir
            if (secilenKayit.Contains("Havuz"))
                dosyaAdi = "HavuzKul.txt";
            else if (secilenKayit.Contains("Fitness"))
                dosyaAdi = "Fitness.txt";
            else
            {
                MessageBox.Show("Kayıt geçersiz veya dosya belirlenemedi.", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // kayıt dosyada var ise kayıt çıkarılıp dosya güncellenir File.Exists öyle bir dosya var mı onu kontrol eder
            if (File.Exists(dosyaAdi))
            {
                var satirlar = File.ReadAllLines(dosyaAdi).ToList();
                satirlar.Remove(secilenKayit); // Kayıt satırdan çıkarılıyor
                File.WriteAllLines(dosyaAdi, satirlar); // Güncellenmiş dosya tekrar yazılıyor
            }

            MessageBox.Show("Kayıt başarıyla silindi.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnCikis_Click(object sender, EventArgs e)
        {
            this.Close(); // Mevcut formu kapat
        }
    }
}
