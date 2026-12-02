using NDP_PROJE_ÖDEVİ_;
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
    public partial class Form_Oturan : Form
    {
        public Form_Oturan()
        {
            InitializeComponent();
        }


       

        private void Form_Oturan_Load(object sender, EventArgs e)
        {
            combox_AileTür.Items.Add("Aile Reisi");
            combox_AileTür.Items.Add("Misafir");
            combox_AileTür.SelectedIndex = 0;
        }

        private void combox_AileTür_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (combox_AileTür.SelectedItem.ToString() == "Aile Reisi")
            {
                maskedbox_TC.Enabled = true; 
                masked_Tel.Enabled = true;
                masked_Tel.Text = "";
                txtKalmaSuresi.Enabled = false;
                txtKalmaSuresi.Text = "";
            }
            else
            {
                maskedbox_TC.Enabled = false;
                maskedbox_TC.Text = "";
                txtKalmaSuresi.Enabled = true;
            }
        }

        private void btn_Ekle_Click(object sender, EventArgs e)
        {
            int daireNo;
            if (!int.TryParse(txtDaireNo.Text, out daireNo)) // geçerli daire numarası kontrolü (int türünde mi)
            {
                MessageBox.Show("Geçerli bir daire no girin.");
                return;
            }

            if (combox_AileTür.SelectedItem.ToString() == "Aile Reisi")
            {
                AileReisi ar = new AileReisi( // aile reisi seçildi ise bilgileri alır ve aşağıdaki gibi yazdırır listboxa
                    txtAdSoyad.Text,
                    maskedbox_TC.Text,
                    daireNo,
                    masked_Tel.Text
                );
                listBoxMisafir.Items.Add($"Aile Reisi - {ar.AdSoyad} - Daire: {ar.DaireNo} - Tel: {ar.Telefon} - TC: {ar.TCNo}");
            }
            else
            {
                int kalmaSuresi;
                if (!int.TryParse(txtKalmaSuresi.Text, out kalmaSuresi))
                {
                    MessageBox.Show("Geçerli bir kalma süresi girin.");
                    return;
                }

                Misafir m = new Misafir( // misafir ise aşağıdaki bilgileri alır ve listboxa yazdırır
                    txtAdSoyad.Text,
                    
                    daireNo,
                    kalmaSuresi,
                    masked_Tel.Text 
                );
                listBoxMisafir.Items.Add($"Misafir - {m.AdSoyad} - Daire: {m.DaireNo} - Telefon:{m.Telefon} -{m.KalmaSuresiGun} gün kalacak");
            }
        }

        private void btn_kaydet_Click(object sender, EventArgs e) // kaydet butonu
        {
            using (StreamWriter sw = new StreamWriter("Data.txt")) // data.txt yi oluşturur veya varsa içine yazar
            {
                foreach (var item in listBoxMisafir.Items)  // listboxtaki her öğe satır satır yazılır data.txt ye
                {
                    sw.WriteLine(item.ToString());
                }
            }
            MessageBox.Show("Kayıt tamamlandı!");
        }

        private void btn_listele_Click(object sender, EventArgs e) // listboxı temizler ve data.txt deki tüm bilgileri yazar
        {
            listBoxMisafir.Items.Clear();
            if (File.Exists("Data.txt"))
            {
                string[] satirlar = File.ReadAllLines("Data.txt");
                foreach (string satir in satirlar)
                {
                    listBoxMisafir.Items.Add(satir);
                }
            }
        }

        private void btn_sil_Click(object sender, EventArgs e) //seçilen ögeyi listboxtan siler 
        {
            if (listBoxMisafir.SelectedIndex != -1)
            {
                listBoxMisafir.Items.RemoveAt(listBoxMisafir.SelectedIndex);
            }
            else
            {
                MessageBox.Show("Lütfen silinecek kişiyi seçin!");
            }
        }

        private void btn_düzenle_Click(object sender, EventArgs e)
        {
            int index = listBoxMisafir.SelectedIndex;
            if (index == -1)
            {
                MessageBox.Show("Lütfen düzenlenecek kişiyi seçin!");
                return;
            }

            // Seçilen eski satırı listboxan siler
            listBoxMisafir.Items.RemoveAt(index);

            int daireNo;
            if (!int.TryParse(txtDaireNo.Text, out daireNo))
            {
                MessageBox.Show("Geçerli bir daire numarası girin.");
                return;
            }

            if (combox_AileTür.SelectedItem.ToString() == "Aile Reisi") //aile reisi ise bu bilgileri alır ve yazar
            {
                AileReisi ar = new AileReisi(
                    txtAdSoyad.Text,
                    maskedbox_TC.Text,
                    daireNo,
                    masked_Tel.Text
                );
                listBoxMisafir.Items.Insert(index, $"Aile Reisi - {ar.AdSoyad} - Daire: {ar.DaireNo} - Tel: {ar.Telefon} - TC: {ar.TCNo}");
            }
            else
            {
                int kalmaSuresi;
                if (!int.TryParse(txtKalmaSuresi.Text, out kalmaSuresi))
                {
                    MessageBox.Show("Geçerli bir kalma süresi girin.");
                    return;
                }

                Misafir m = new Misafir( //misafir ise bu bilgileri alır ve yazar
                    txtAdSoyad.Text,
                    
                    daireNo,
                    kalmaSuresi,
                    masked_Tel.Text
                );
                listBoxMisafir.Items.Insert(index, $"Misafir - {m.AdSoyad} - Daire: {m.DaireNo} - Telefon:{m.Telefon} -{m.KalmaSuresiGun} gün kalacak");
            }

            MessageBox.Show("Kişi başarıyla güncellendi.");

        }
       

        private void button1_Click(object sender, EventArgs e)
        {
            this.Close(); // Mevcut formu kapat
        }

        private void btnMisafir_Click(object sender, EventArgs e)
        {
            listBoxMisafir.Items.Clear();
            if (File.Exists("Data.txt"))   //data.txt ye satır satır oku vegider misafir ile başlayan satırları yazar
            {
                string[] satirlar = File.ReadAllLines("Data.txt");
                foreach (string satir in satirlar)
                {
                    if (satir.StartsWith("Misafir"))
                    {
                        listBoxMisafir.Items.Add(satir);
                    }
                }
            }
        }

        private void btnAileReisi_Click(object sender, EventArgs e)
        {
            listBoxMisafir.Items.Clear();
            if (File.Exists("Data.txt"))
            {
                //data.txt ye satır satır oku vegider misafir ile başlayan satırları yazar
                string[] satirlar = File.ReadAllLines("Data.txt"); 
                foreach (string satir in satirlar)
                {
                    if (satir.StartsWith("Aile Reisi"))
                    {
                        listBoxMisafir.Items.Add(satir);
                    }
                }
            }
        }

        private void listBoxMisafir_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Eğer hiçbir öğe seçilmemişse (yani seçim yapılmamışsa), metottan çıkar
            if (listBoxMisafir.SelectedIndex == -1) return;

            string secilen = listBoxMisafir.SelectedItem.ToString();

            if (secilen.StartsWith("Aile Reisi")) //seçilen satır aile reisi ile başlıyosa  o kişinin bilgilerini yazar
            {
                combox_AileTür.SelectedItem = "Aile Reisi";

                
                string[] parcalar = secilen.Split('-');

                txtAdSoyad.Text = parcalar[1].Trim();
                txtDaireNo.Text = parcalar[2].Replace("Daire:", "").Trim();
                masked_Tel.Text = parcalar[3].Replace("Tel:", "").Trim();
                maskedbox_TC.Text = parcalar[4].Replace("TC:", "").Trim();
            }
            else if (secilen.StartsWith("Misafir")) // seçilen satır misafir ile başlıyosa o kişinin bilgilerini yazar
            {
                combox_AileTür.SelectedItem = "Misafir";

                
                string[] parcalar = secilen.Split('-');

                txtAdSoyad.Text = parcalar[1].Trim();
                txtDaireNo.Text = parcalar[2].Replace("Daire:", "").Trim();
                masked_Tel.Text = parcalar[3].Replace("Telefon:", "").Trim();
                txtKalmaSuresi.Text = parcalar[4].Replace("gün kalacak", "").Trim();
            }
        }
    }
}