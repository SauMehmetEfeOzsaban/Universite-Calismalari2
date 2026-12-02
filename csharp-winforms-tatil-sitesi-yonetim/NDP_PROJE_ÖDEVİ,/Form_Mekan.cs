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
using NDP_PROJE_ÖDEVİ_;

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
    public partial class Form_Mekan : Form
    {
        List<Mekan> mekanlar = new List<Mekan>(); // bu liste mekanları tutar (daire,havuz,fitness)
        public Form_Mekan()
        {
            InitializeComponent();
        }


        public List<Mekan> MekanlariOku()
        {
            List<Mekan> mekanlar = new List<Mekan>();

            if (!File.Exists("Mekan.txt"))   //mekan.txt dosyası boş ise liste döner
                return mekanlar;

            var satirlar = File.ReadAllLines("Mekan.txt"); // dosya satır satır okunur

            foreach (var satir in satirlar)
            {
                var parcalar = satir.Split(',');

                switch (parcalar[0])
                {
                    case "Daire":    //eğer satır daire ile başlıyorsa  daire nesnesi oluşturulur ve listeye eklenir
                        mekanlar.Add(new Daire
                        {
                            MekanNo = int.Parse(parcalar[1]),
                            Ad = parcalar[2],
                            Alan = double.Parse(parcalar[3]),
                            KatNo = int.Parse(parcalar[4]),
                            DaireNo = int.Parse(parcalar[5])
                        });
                        break;
                    case "Havuz": // satır havuz ile başlıyorsa havuz nesnesi oluşturulur ve listeye eklenir
                        mekanlar.Add(new Havuz
                        {
                            MekanNo = int.Parse(parcalar[1]),
                            Ad = parcalar[2],
                            Alan = double.Parse(parcalar[3]),
                            
                        });
                        break;
                    case "Fitness":   //satır fitness ile başlıyorsa fitness nesnesi oluşturulur ve listeye eklenir
                        mekanlar.Add(new Fitness
                        {
                            MekanNo = int.Parse(parcalar[1]),
                            Ad = parcalar[2],
                            Alan = double.Parse(parcalar[3]),
                            
                        });
                        break;
                }
            }

            return mekanlar;
        }

        private void TemizleMekan()  // tüm metin kutularını temizleyen fonksiyon
        {
            txtMekanNo.Clear();
            txtMekanAlan.Clear();
            txtKatNo.Clear();
            txtDaireNo.Clear();
            comboxMekanadi.SelectedIndex = 0;
        }
        private void Form1_Load(object sender, EventArgs e) // form başlatıldığında Combobox a gerekli metinleri ekler
        {
            comboxMekanadi.Items.Add("Daire");
            comboxMekanadi.Items.Add("Havuz");
            comboxMekanadi.Items.Add("Fitness");
            comboxMekanadi.SelectedIndex = 0; //varsaılan daire olarak seçilir


            string secilen = comboxMekanadi.SelectedItem.ToString();
            bool daireMi = secilen == "Daire";

            txtKatNo.Enabled = daireMi;    //daire seçidli ise dairemi true olur katno ve daire no görünür olur
            txtDaireNo.Enabled = daireMi;
            

            // Mekanları dosyadan okur
            mekanlar = MekanlariOku();

            // ListBox'a yazdırır
            btnlistele.PerformClick();

        }



        private void btnekle_Click(object sender, EventArgs e)
        {
            {
                int no = int.Parse(txtMekanNo.Text);  //txtmekanno dan mekan no alınır ve int e çevrilir
                double alan = double.Parse(txtMekanAlan.Text); //txtmekanalan dan alan alınır ve double e çevrilir
                string tur = comboxMekanadi.SelectedItem.ToString(); //combobox dan mekan türü alınır ve string e çevrilir

                if (tur == "Daire") //daire seçilmişse
                {
                    int katNo = int.Parse(txtKatNo.Text); // kat no ve daire no da int olur
                    int daireNo = int.Parse(txtDaireNo.Text);

                    Daire yeniDaire = new Daire // yeni daire nesnes oluşturulur
                    {
                        MekanNo = no,
                        Ad = tur,
                        Alan = alan,
                        KatNo = katNo,
                        DaireNo = daireNo
                    };
                    //daire listeye eklenir ve mesaj verilir
                    mekanlar.Add(yeniDaire);
                    MessageBox.Show("Daire eklendi.");
                }
                else // daire seçilmediyse yeni mekan nesnesi oluşturulur ve tür listeye eklenir  türe göre mesaj verilir
                {
                    Mekan yeniMekan = new Mekan(no, tur, alan);
                    mekanlar.Add(yeniMekan);
                    MessageBox.Show($"{tur} eklendi.");
                }

                TemizleMekan();
                btnlistele.PerformClick();
            }
        }

        private void btnlistele_Click(object sender, EventArgs e)
        {
            listBox_Mekanlar.Items.Clear(); // listbox önce temizlenir

            foreach (var m in mekanlar)  //daire ise daire türünde yazılır listboxa diğer türler ise diğer türler yazılır
            {
                if (m is Daire d)
                {
                    listBox_Mekanlar.Items.Add($"{d.Ad}, No: {d.MekanNo}, {d.Alan} m², Kat: {d.KatNo}, Daire: {d.DaireNo}");
                }
                else
                {
                    listBox_Mekanlar.Items.Add($"{m.Ad}, No: {m.MekanNo}, {m.Alan} m²");
                }
            }
        }

               // bu buton mekan silmeye yaraar hem listboxtan hemde mekan.txt den
        private void btnmekansil_Click(object sender, EventArgs e)
        {
            int seciliIndex = listBox_Mekanlar.SelectedIndex;
            if (seciliIndex >= 0)
            {
                mekanlar.RemoveAt(seciliIndex); // mekanı siler ardından kalan mekanlar listelenir
                btnlistele.PerformClick();
            }
        }

        private void btndüzenle_Click(object sender, EventArgs e)
        {
            int index = listBox_Mekanlar.SelectedIndex;
            if (index == -1) //mekan seçilmemişse uyarı verir
            {
                MessageBox.Show("Lütfen düzenlenecek mekanı seçin!");
                return;
            }

            
            string mekanTuru = comboxMekanadi.SelectedItem?.ToString();
            string no = txtMekanNo.Text.Trim();
            string alan = txtMekanAlan.Text.Trim();

            // alanları doldurmazsak hata verir
            if (string.IsNullOrEmpty(mekanTuru) || string.IsNullOrEmpty(no) || string.IsNullOrEmpty(alan))
            {
                MessageBox.Show("Lütfen tüm gerekli alanları doldurun.");
                return;
            }

            int mekanNo = int.Parse(no);
            double mekanAlan = double.Parse(alan);

            // Güncellenmiş mekanı oluştur
            Mekan guncellenenMekan = null;   // güncellenen mekan için nesne tanımlanır

            if (mekanTuru == "Daire") // mekan türü daire ise kat ve daire kısmı int yapar
            {
                string kat = txtKatNo.Text.Trim();
                string daire = txtDaireNo.Text.Trim();

                if (string.IsNullOrEmpty(kat) || string.IsNullOrEmpty(daire))
                {
                    MessageBox.Show("Daire için Kat No ve Daire No gerekli.");
                    return;
                }

                int katNo = int.Parse(kat);
                int daireNo = int.Parse(daire);

                guncellenenMekan = new Daire // ve yeni nesneyi tanımlar daire için
                {
                    MekanNo = mekanNo,
                    Ad = mekanTuru,
                    Alan = mekanAlan,
                    KatNo = katNo,
                    DaireNo = daireNo
                };
            }
            else
            {
                // Diğer türler için (Havuz, Fitness) geçici değerlerle mekan oluşturuluyor
                guncellenenMekan = new Mekan(mekanNo, mekanTuru, mekanAlan);
            }

            // Önce listeden kaldır
            mekanlar.RemoveAt(index);

            // Listemize tekrar ekle
            mekanlar.Insert(index, guncellenenMekan);

            // Liste kutusunu yeniden doldur
            btnlistele.PerformClick();

            MessageBox.Show("Mekan başarıyla güncellendi.");
        }

        

        // comboboxta seçilen daire isi ona göre katno ve daire no aktif edilir
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            string secilen = comboxMekanadi.SelectedItem.ToString();
            bool daireMi = (secilen == "Daire");
            txtKatNo.Enabled = daireMi;
            txtDaireNo.Enabled = daireMi;
        }

        private void btnMKaydet_Click(object sender, EventArgs e)
        {
            using (StreamWriter sw = new StreamWriter("Mekan.txt"))  // mekan.txt dosyasını oluşturur varsa üstüne yazar
            {
                foreach (var m in mekanlar)
                {
                    if (m is Daire d) // daire nesnesi ise daireyi aşağıdaki türden yazar
                    {
                        sw.WriteLine($"Daire,{d.MekanNo},{d.Ad},{d.Alan},{d.KatNo},{d.DaireNo}");
                    }
                    else if (m.Ad == "Havuz") // havuz nesnesi ise daireyi aşağıdaki türden yazar
                    {
                        sw.WriteLine($"Havuz,{m.MekanNo},{m.Ad},{m.Alan}");
                    }
                    else if (m.Ad == "Fitness") // fitness nesnesi ise daireyi aşağıdaki türden yazar
                    {
                        sw.WriteLine($"Fitness,{m.MekanNo},{m.Ad},{m.Alan}");
                    }
                }
            }

            MessageBox.Show("Mekanlar dosyaya kaydedildi.");
        }

        private void btnGeri_Click(object sender, EventArgs e)
        {
            this.Close(); // Mevcut formu kapat

        }

       
    }
}
