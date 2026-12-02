using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;


    namespace NDP_PROJE_ÖDEVİ_
    {
    /****************************************************************************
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
    public class Misafir : Oturan // misafir sınıfı oturan ana sınıfından miras alıyor
        {

        //Misafir sınıfı özellikleri Telefon ve KalmaSuresiGun ü tanımladım
            public string Telefon { get; set; }
            public int KalmaSuresiGun { get; set; }  // Örnek: 5 gün kaldı

            public Misafir(string adSoyad, int daireNo, int kalmaSuresi, string telefon) //parametreli Misafir Constructorı
              : base(adSoyad, null , daireNo)
            {
                KalmaSuresiGun = kalmaSuresi;
                Telefon = telefon;
            }

            public Misafir() { } // parametresiz Misafir Constructor ı
        }
    }

