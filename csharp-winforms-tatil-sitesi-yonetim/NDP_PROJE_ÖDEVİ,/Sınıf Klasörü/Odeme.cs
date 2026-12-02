using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_PROJE_ÖDEVİ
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
    public class Odeme // ödeme sinifi
    {
        // ödeme sınıfı özellikleri DaireNo Tutar OdemeTutar OdemeTarihi özelliklerini tanımladım
        public int DaireNo { get; set; }
        public decimal Tutar { get; set; }
        public string OdemeTuru { get; set; }
        public DateTime OdemeTarihi { get; set; }

        public override string ToString() //Ödeme sayfasında çıktı vermek için tostring metodunu ovveride ederek yazdım
        {
            return $"Ödeme: Daire:{DaireNo} - Tür:{OdemeTuru} - Tutar:{Tutar} - Tarih:{OdemeTarihi.ToShortDateString()}";
        }

        public static Odeme Parse(string satir)
        {
            // "Ödeme: Daire:10 - Tür:Aidat - Tutar:1000 - Tarih:20.05.2025"
            string[] bolumler = satir.Split(new string[] { " - " }, StringSplitOptions.None);  // satırı - lara böler

            int daireNo = int.Parse(bolumler[0].Replace("Ödeme: Daire:", "").Trim()); // en başta ödeme ve daire yazar
            string tur = bolumler[1].Replace("Tür:", "").Trim(); // sonra ödeme türünü yazar
            decimal tutar = decimal.Parse(bolumler[2].Replace("Tutar:", "").Trim()); // sonra Ödeme Tutarını Yazar
            DateTime tarih = DateTime.Parse(bolumler[3].Replace("Tarih:", "").Trim()); // sonra Ödeme Tarihini yazar

            return new Odeme  // yeni bir ödeme nesnesi oluşturur
            {
                DaireNo = daireNo,
                OdemeTuru = tur,
                Tutar = tutar,
                OdemeTarihi = tarih
            };
        }
    }
}

