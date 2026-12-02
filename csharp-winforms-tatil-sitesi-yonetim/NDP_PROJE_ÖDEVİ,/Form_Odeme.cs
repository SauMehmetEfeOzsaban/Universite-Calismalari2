using NDP_PROJE_ÖDEVİ;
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
    public partial class Form_Odeme : Form
    {
        public Form_Odeme()
        {
            InitializeComponent();
        }


        private bool DairedeOturanVarMi(int daireNo)  // dairede oturan kayıtlı mı diye data.txt yi kontrol eden fonksiyon
        {
            if (!File.Exists("Data.txt")) // data.txt boşsa false döner
                return false;

            string[] satirlar = File.ReadAllLines("Data.txt"); // data.txt dolu ise daireyi kontrol eder
            foreach (string satir in satirlar)
            {
                if (satir.Contains($"Daire: {daireNo}"))
                {
                    return true;
                }
            }
            return false;
        }
        private void OdemeListele() // ödeme listele fonksiyonu
        {
            listBoxOdeme.Items.Clear(); // öncelikle listbox temizler

            if (File.Exists("Odeme.txt")) // odeme.txt dosyasına gider ve satır satır okur  ve satırlar dizisine atar 
            {
                string[] satirlar = File.ReadAllLines("Odeme.txt");

                foreach (string satir in satirlar)
                {
                    // Sadece doğru formatlı (Parse edilebilir) satırları göster
                    if (satir.StartsWith("Ödeme: Daire:"))   //Ödeme: Daire yi bulursa ödeme olarak alır
                    {
                        listBoxOdeme.Items.Add(satir);  // ve o satırı listboxa yazar
                    }
                }
            }
            else   // yoksa ödeme dosyası bulunamadı der
            {
                MessageBox.Show("Ödeme dosyası bulunamadı.");
            }
        }

        private void Form_Odeme_Load(object sender, EventArgs e) 
        {
            cmbOdemeTuru.Items.Clear();

            cmbOdemeTuru.Items.Add("Aidat");
            cmbOdemeTuru.Items.Add("Elektrik");
            cmbOdemeTuru.Items.Add("Su");
            cmbOdemeTuru.Items.Add("Doğalgaz");
            cmbOdemeTuru.Items.Add("İnternet");

            cmbOdemeTuru.SelectedIndex = 0;

            dtpOdemeTarihi.Value = DateTime.Now;

            OdemeListele();
        }

        private void listBoxOdeme_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBoxOdeme.SelectedIndex != -1) // eğer listboxta seçilen öge varsa kutular dolar
            {
                string secilen = listBoxOdeme.SelectedItem.ToString();
                Odeme odeme = Odeme.Parse(secilen);

                txtOdemeDaireNo.Text = odeme.DaireNo.ToString();
                txtOdemeTutar.Text = odeme.Tutar.ToString();
                cmbOdemeTuru.Text = odeme.OdemeTuru;
                dtpOdemeTarihi.Value = odeme.OdemeTarihi;
            }
        }

        private void btnOdemeEkle_Click_1(object sender, EventArgs e)
            //daire numarası veya tutar girilmemişse işlem yapılmaz
        {
            if (string.IsNullOrWhiteSpace(txtOdemeDaireNo.Text) || string.IsNullOrWhiteSpace(txtOdemeTutar.Text))
            {
                MessageBox.Show("Lütfen daire numarası ve tutar bilgilerini girin.");
                return;
            }

            int daireNo;
            decimal tutar;

            if (!int.TryParse(txtOdemeDaireNo.Text, out daireNo)) // daire numarası int türünde mi
            {
                MessageBox.Show("Geçerli bir daire numarası girin.");
                return;
            }

            if (!decimal.TryParse(txtOdemeTutar.Text, out tutar)) // tutar  sayı türüne çevirilebilyo mu o kontrol edilir
            {
                MessageBox.Show("Geçerli bir tutar girin.");
                return;
            }

            //  Dairede oturan kontrolü yapılır 
            if (!DairedeOturanVarMi(daireNo))
            {
                MessageBox.Show("Bu dairede oturan bulunamadığı için ödeme eklenemez.");
                return;
            }

            string odemeTuru = cmbOdemeTuru.SelectedItem.ToString();
            DateTime tarih = dtpOdemeTarihi.Value;

            Odeme yeniOdeme = new Odeme // yeni bir ödeme nesnesi oluşturulur
            {
                DaireNo = daireNo,
                Tutar = tutar,
                OdemeTuru = odemeTuru,
                OdemeTarihi = tarih
            };

            // ödeme bilgisi Odeme.txt ye eklenir
            File.AppendAllText("Odeme.txt", yeniOdeme.ToString() + Environment.NewLine);
            listBoxOdeme.Items.Add(yeniOdeme.ToString()); // ve listboxa yazdırılır

            txtOdemeDaireNo.Clear();
            txtOdemeTutar.Clear();
            cmbOdemeTuru.SelectedIndex = 0;
            dtpOdemeTarihi.Value = DateTime.Now;
        }

        private void btnOdemeSil_Click(object sender, EventArgs e)
        {
            if (listBoxOdeme.SelectedIndex != -1) // eğer listboxtan seçildiyse öge
            {
                string silinecekSatir = listBoxOdeme.SelectedItem.ToString();
                List<string> satirlar = File.ReadAllLines("Odeme.txt").ToList(); // satırdan bulunur
                satirlar.Remove(silinecekSatir); // o satıra kaldırılır
                File.WriteAllLines("Odeme.txt", satirlar);
                listBoxOdeme.Items.RemoveAt(listBoxOdeme.SelectedIndex); // hem odeme.txt den hem de listboxtan silinir
                MessageBox.Show("Ödeme silindi.");
            }
            else
            {
                MessageBox.Show("Silinecek bir ödeme seçiniz.");
            }
        }

        private void btnOdemeDuzenle_Click(object sender, EventArgs e)
        {
            if (listBoxOdeme.SelectedIndex != -1)
            {
                string eskiSatir = listBoxOdeme.SelectedItem.ToString(); // eski satırı bulur

                Odeme guncellenenOdeme = new Odeme // yeni ödeme nesnesi
                {
                    DaireNo = int.Parse(txtOdemeDaireNo.Text),
                    OdemeTuru = cmbOdemeTuru.Text,
                    Tutar = decimal.Parse(txtOdemeTutar.Text),
                    OdemeTarihi = dtpOdemeTarihi.Value
                };

                string yeniSatir = guncellenenOdeme.ToString(); // yenisatır 

                List<string> satirlar = File.ReadAllLines("Odeme.txt").ToList(); //listeyi günceller ve yaniden yazar

                int index = satirlar.IndexOf(eskiSatir);
                if (index != -1)
                {
                    satirlar[index] = yeniSatir;  // eski satır yerine yeni satır yazılır
                    File.WriteAllLines("Odeme.txt", satirlar);
                    listBoxOdeme.Items[listBoxOdeme.SelectedIndex] = yeniSatir;
                    MessageBox.Show("Ödeme bilgisi güncellendi.");
                }
            }
            else
            {
                MessageBox.Show("Lütfen güncellenecek bir ödeme seçin.");
            }
        }

        

        
          

        private void buttonDaireyeGoreListele_Click(object sender, EventArgs e)
        {
            listBoxOdeme.Items.Clear();

            if (!File.Exists("Odeme.txt"))
            {
                MessageBox.Show("Ödeme dosyası bulunamadı.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtOdemeDaireNo.Text)) 
            {
                MessageBox.Show("Lütfen bir daire numarası girin.");
                return;
            }

            int daireNo;
            if (!int.TryParse(txtOdemeDaireNo.Text, out daireNo))
            {
                MessageBox.Show("Geçerli bir daire numarası girin.");
                return;
            }

            string[] satirlar = File.ReadAllLines("Odeme.txt"); //ödeme dosyası okunur
            decimal toplam = 0;
            int sayac = 0;

            foreach (string satir in satirlar)  // ödeme dosyasını tek tek dolaşır
            {
                if (!satir.StartsWith("Ödeme: Daire:"))
                    continue; // Geçersiz satırları atla sadece Ödeme: Daire ile başlayan satırları alır

                Odeme o = Odeme.Parse(satir); // ödeme nesnesi yazım türüne göre listeler
                if (o.DaireNo == daireNo)
                {
                    listBoxOdeme.Items.Add(satir);
                    toplam += o.Tutar;
                    sayac++;
                }
            }

            if (sayac == 0)
            {
                MessageBox.Show("Bu daireye ait ödeme bulunamadı.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                // Sadece ekranda göster, dosyaya yazma!
                MessageBox.Show($"Daire {daireNo} için toplam ödeme: {toplam} TL");
            }
        }

        private void buttonOdemeListele_Click_1(object sender, EventArgs e)
        {
            OdemeListele();
        }

        
    }
    }

       
    

   
    
