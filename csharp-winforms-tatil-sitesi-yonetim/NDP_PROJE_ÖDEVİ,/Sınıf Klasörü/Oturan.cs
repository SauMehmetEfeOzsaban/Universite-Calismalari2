using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
    public class Oturan // oturan ana sınıfı
    {
        //oturan sınıfının özelliklerini tanımladım
        public string AdSoyad { get; set; }
        public string TCNo { get; set; }
        public int DaireNo { get; set; }

        //oturan sınıfı parametreli constructor
        public Oturan(string adSoyad, string tcNo, int daireNo)
        {
            AdSoyad = adSoyad;
            TCNo = tcNo;
            DaireNo = daireNo;
        }

        public Oturan() { }
    }
}

