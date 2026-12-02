using System;
using Nesneye_Dayalı_Programlama_Ödev_2;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Nesneye_Dayalı_Programlama_Ödev_2
{
                    /****************************************************************************
                    **					   SAKARYA ÜNİVERSİTESİ
                    **			  BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
                    **			       BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
                    **			      NESNEYE DAYALI PROGRAMLAMA DERSİ
                    **					  2024-2025 BAHAR DÖNEMİ
                    **	
                    **				 ÖDEV NUMARASI : 2.ÖDEV
                    **				 ÖĞRENCİ ADI: Mehmet Efe ÖZSABAN
                    **				 ÖĞRENCİ NUMARASI: B241210058
                    **               DERSİN ALINDIĞI GRUP: B GRUBU
                    ****************************************************************************/
    public partial class Form2 : Form
    {

        public List<Kelime> gelenSozluk = new List<Kelime>(); //form1 deki sözlüğü alıp gelenSozluk listesine atadım

        private int puan = 0;  //başlangıç puanını 0 dan başlattım
        private int soruIndex = 0;  // başlangıçtaki soru sayısını 0 dan başlattım
        private Random rnd = new Random(); // Rastgele seçimler için Random nesnesi.
        private Kelime mevcutSoru; // o anki mevcut soruyu tutan mevcutsoru değişkeni
        private Button[] secenekButonlari;  //Dört adet seçenek(şık) tutan Button dizisini oluşturdum
        private bool dogruyaBastinMi = false;  //doğru cevaba basılıp basılmadığını kontrol eder
        private bool soruIcinHakKaybedildi = false;// bu değişkeni soruyu ilk işaretlemede doğru yapamazsa o sorudan puan alamaması için atadım
        public Form2()
        {
            InitializeComponent();
        }


        private void Form2_Load(object sender, EventArgs e)
        {
            secenekButonlari = new Button[] { btnA, btnB, btnC, btnD };

            //Tüm butonlara btn.Click eventine bağladım bunun sayesinde 4 seçenek butonu da aynı işlevi yapar 
            foreach (var btn in secenekButonlari)
            {
                btn.Click += btnSecenek_Click;
            }

            SoruSor();   //soru sor metodunu çağırdım bu şekilde ilk soru sorulur

            // gelenSozluk listesini karıştırır böylece programın her açılışında sözlükteki soru sırası farklı olur
            for (int i = gelenSozluk.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1);
                var temp = gelenSozluk[i];
                gelenSozluk[i] = gelenSozluk[j];
                gelenSozluk[j] = temp;
            }
        }



        private void SoruSor()  // her çağırıldığında yeni bir soru hazırlamak için oluşturduğum SoruSor metodu
        {
            dogruyaBastinMi = false; // doğru şıkka basıp basılmadığını kontrol eden değişken
            soruIcinHakKaybedildi = false; // soruda ilk işaretlemede hata yapılırsa kullanıcının puan alamaması için değişken

            if (soruIndex >= gelenSozluk.Count)  //eğer tüm sorular bitti ise mesaj gönderilir ve form kapatılır
            {
                MessageBox.Show("Tüm sorular bitti!\nToplam Puanınız: " + puan);
                this.Close();
                return;
            }

            mevcutSoru = gelenSozluk[soruIndex];  //o anki soruyu verir

            labelsoru.Text = mevcutSoru.Ingilizce.ToUpper();  // sorulan ingilizce kelimeyi yazdırır(Büyük harfle)

            List<string> secenekler = new List<string> { mevcutSoru.Turkce };

            //4 farklı seçenek oluşturulur 3 tanesine rastgele yanlışlar eklenir
           
            while (secenekler.Count < 4)  //seçenek sayısı 4 olana kadar döngüyü çalıştırdım
            {
                // sözlükten rastgele yanlış 3 tane türkçe kelime seçiyoruz 
                string rastgeleYanlis = gelenSozluk[rnd.Next(gelenSozluk.Count)].Turkce; 

                bool bu_kelime_var = false;

                foreach (string secenek in secenekler)  //eğer o kelime zaten eklenmişse bu_kelime_var true döner ve yine eklenmez
                {
                    if (secenek == rastgeleYanlis)
                    {
                        bu_kelime_var = true;
                        break;
                    }
                }

                if (!bu_kelime_var)  //eğer o kelime yoksa seçeneklere eklenir
                {
                    secenekler.Add(rastgeleYanlis); //seçeneklere ekler
                }
            }

            // bu for döngüsü de şıkları karıştırır doğru şıkkın her soru için hep aynı butona gelmemesini sağlıyor

            for (int i = secenekler.Count - 1; i > 0; i--)
            {
                int j = rnd.Next(i + 1); // 0 ile i arasında rastgele bir indeks seçeriz.
                string temp = secenekler[i];
                secenekler[i] = secenekler[j];
                secenekler[j] = temp; // Seçenekleri karıştırırız.
            }



            // for döngüsü ile Şıkları butonlara dağıttım
            for (int i = 0; i < secenekButonlari.Length; i++)
            {
                secenekButonlari[i].Text = secenekler[i];
                secenekButonlari[i].BackColor = SystemColors.Control; //buton rengini sıfırladım
                secenekButonlari[i].Enabled = true;  //şıkları tıklanabilir yaptım
            }

            labelpuan.Text = "Puan: " + puan;   // puanı günceller
            labelsorusayi.Text = $"{soruIndex + 1} / {gelenSozluk.Count}";  // soru sayısını günceller
        }


        private void btnSecenek_Click(object sender, EventArgs e)
        {

            // Tıklanan butonu alıyoruz. 'sender' parametresi, tıklanan kontrolü temsil eder.
            Button tiklanan = sender as Button;

            if (dogruyaBastinMi) return; // bu satır  ile eğer doğru cevaba basıldı ise tekrar işlem yapılmamasını sağladım

            //tıklanan butondaki kelimeler ile karşılaştırıyoruz
            if (tiklanan.Text == mevcutSoru.Turkce)  

            {

                tiklanan.BackColor = Color.Green; //eğer doğru cevaba tıklanmış ise  tıklanan buton yeşil yaptım
                
                if (!soruIcinHakKaybedildi) // Kullanıcı eğer ilk denemede soruyu doğru yaptıysa kullanıcının +10 puan almasını sağladım
                {
                    puan += 10;
                }
                
                dogruyaBastinMi = true;

                soruIndex++; // soruyu geçiyoruz

                // 1 saniye bekledikten sonra yeni soruya geçiyoruz (1000 ms = 1 sn) 
                Task.Delay(1000).ContinueWith(_ => //ContinueWith ile 1 saniye bekledikten sonra kodu çalışmasını sağladım
                {
                    this.Invoke((MethodInvoker)delegate
                    {
                        SoruSor();
                    });
                });
            }
            else  //yanlış seçenek seçimi yapılmış ise seçilen buton arkası kırmızı yaptım ve yanlış butonu devre dışı bıraktım
            {
                tiklanan.BackColor = Color.Red;
                tiklanan.Enabled = false;
                soruIcinHakKaybedildi = true; // kullanıcının ilk denemede hata yapması sonucu bir dahaki denemelerde puan almamasını sağlar

            }
        }



       // çıkış butonuna tıklanırsa da sadece form 2 kapanır tekrar form 1 deki sözlük seçimine gelinir
        private void butoncikis2_Click(object sender, EventArgs e)
        {
            this.Close(); // Sadece Quiz formunu kapatır
        }

        
    }
}
