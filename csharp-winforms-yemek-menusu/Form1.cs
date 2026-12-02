using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace NDP_ÖDEV_1
{
               /****************************************************************************
               **					SAKARYA ÜNİVERSİTESİ
               **			BİLGİSAYAR VE BİLİŞİM BİLİMLERİ FAKÜLTESİ
               **			   BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ
               **			   NESNEYE DAYALI PROGRAMLAMA DERSİ
               **					2024-2025 BAHAR DÖNEMİ
               **	
               **				ÖDEV NUMARASI : 1.ÖDEV
               **				ÖĞRENCİ ADI: Mehmet Efe ÖZSABAN
               **				ÖĞRENCİ NUMARASI: B241210058
               **              DERSİN ALINDIĞI GRUP: B GRUBU
               ****************************************************************************/






    public partial class Form1 : Form
    {
        Menu m = new Menu();
        Yiyecek s; // Yiyecek nesnesi tanımladım

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {   // combobox a gerekli dört farklı kategoriyi atadım
            
            comboBox1.Items.Add("Meyve");
            comboBox1.Items.Add("Salata");
            comboBox1.Items.Add("Tatlı");
            comboBox1.Items.Add("İçecek");
            

        }



     //Menüye eklenen yiyeceklerin fiyatını ve kalorilerini kontrol amaçlı bir MenuKontrol adında method oluşturdum
     //Bu method massagebox'lar ile menünün belirlenen kalori ve belirlenen fiyat aralığında olup olmamasına göre uyarı verir
        private void MenuKontrol()  
        {
            double toplamFiyat = 0;  //eklenen yiyeceklerin toplam fiyatı ve toplam kalorisini tutan değişkenler 
            int toplamKalori = 0;

    // menüdeki her ögeyi alır ve döngüye sokar bunun sayesinde menüdeki yiyeceklerin toplamfiyatı ve toplamkalorisi hesaplanır
            foreach (var y in m.MenuYazdir()) 
            {
                toplamFiyat += y.fiyat;
                if (y is Meyve)
                {
                    toplamKalori += ((Meyve)y).kalori;
                }
                else if (y is Salata)
                {
                    toplamKalori += ((Salata)y).kalori;
                }
                else if (y is Tatlı)
                {
                    toplamKalori += ((Tatlı)y).kalori;
                }
                else if (y is Icecek)
                {
                    toplamKalori += ((Icecek)y).kalori;
                }
               
            }




            // En düşük Fiyat 0TL En yüksek ise 500Tl arasında ise menü kabul edilir
            //Ayrıca Kalori kontrolüde yapılır eğer kalori 300 ile 800 arasında ise menü kabul edilir
            //Eğer toplam fiyat ve toplam kalori istenilen aralıkta değilse uyarı mesajı verilir

            if (toplamFiyat >= 0 && toplamFiyat <= 500 && toplamKalori >= 300 && toplamKalori <= 800)
            {
                MessageBox.Show("Menü Kabul Edildi! (Fiyat: " + toplamFiyat + " TL, Kalori: " + toplamKalori + ")", "Geçerli Menü", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Menü belirtilen fiyat veya kalori aralığında değil! (Fiyat: " + toplamFiyat + " TL, Kalori: " + toplamKalori + ")", "Geçersiz Menü", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }





        private void button1_Click(object sender, EventArgs e) //bu butonu ürün ekleyebilmek için oluşturdum
        { // kullanıcıdan bilgi alabilmek için bazı değişkenleri oluşturdum
            string secilen = comboBox1.Text;
            string adi = textBox1.Text;
            string cinsi = textBox2.Text;
            double fiyat = Convert.ToDouble(textBox3.Text.Replace(',', '.'), System.Globalization.CultureInfo.InvariantCulture);  // stringten dönüşüm yapmam gerekti bunun için Convert methodlarını kullandım
            double kdv = Convert.ToDouble(textBox4.Text);
            int kalori = Convert.ToInt32(textBox5.Text);

              

            // Kullanıcının seçimine göre karar yapısı ile nesneleri oluşturmasını sağladım

            // Yiyecek sınıfından oluşturduğum s nesnesine seçime göre uygun sınıf atanıyor
            if (secilen.ToLower() == "meyve")
                s = new Meyve(adi, cinsi, fiyat, kdv, kalori);
            else if (secilen.ToLower() == "salata")
                s = new Salata(adi, cinsi, fiyat, kdv, kalori);
            else if (secilen.ToLower() == "tatlı")
                s = new Tatlı(adi, cinsi, fiyat, kdv, kalori);
            
            else
                s = new Icecek(adi, cinsi, fiyat, kdv, kalori);

            m.Ekle(s); //Yiyecekleri adı,cinsi,fiyatı,kdv,kalori olarak listeye ekliyor
            ListeyiGuncelle(); //Listbox Güncelleniyor
            Hesapla(); //Toplam Tutar hesaplanabilmesi için method
            MenuKontrol();  // Menü kalori ve fiyat bakımından geçerli mi diye kontrol ediyor

        }





        private void ListeyiGuncelle()
        {
            listBox1.Items.Clear(); // ListBox'ı temizliyoruz
            foreach (var item in m.MenuYazdir()) // Menüdeki öğeleri tekrar ekliyoruz
            {
                listBox1.Items.Add(item.Yazdir()); // Burada Yazdir metodunu kullanıyoruz
            }
        }


        public void Hesapla()  // yiyeceklerin toplam tutarını hesaplamak için hesapla adında bir fonkisyon oluşturdum
        {
            double toplam = 0; // toplam tutarı tutan değişken double türünde atadım

            //  foreach dongüsü ile Menüdeki tüm yiyeceklerin fiyatlarını toplattırdım
            foreach (var y in m.MenuYazdir())
                toplam += y.fiyat;

            // Tutar Label'ını güncelledim
            labeltutar.Text = "Tutar:"+ toplam.ToString()+"TL" ;   //Tutar label'ına ürün eklendiğinde fiyatı yazdırıyorum
        }





        private void buttonsil_Click(object sender, EventArgs e)  // Bu butonu öge silebilmek için oluşturdum
        {
            // listBox'ta kullanıcının ürüne tıklayıp tıklamamasını karar yapısı ile kontrol ettim
            if (listBox1.SelectedIndex != -1) // Seçili öğe varsa yani kullanıcı bir öğeye tıklamışsa
            {
                m.Sil(listBox1.SelectedIndex); // Menu sınıfındaki Sil metodunu çağırıyoruz.
                ListeyiGuncelle(); // ListBox'ı güncelledik
                Hesapla(); // Tutarı yeniden hesaplattık
            }
            else // Eğer öğe seçilmeden sil butonuna tıklanmışsa, uyarı mesajı gösteriyoruz
            {
                MessageBox.Show("Lütfen silmek için bir öğe seçin!", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        
    }

            
        
}
    
    


