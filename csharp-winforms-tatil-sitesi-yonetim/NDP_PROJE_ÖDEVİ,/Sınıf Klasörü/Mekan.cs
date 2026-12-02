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
    public class Mekan   // Mekan Sınıfı
    {
        //Mekan sınıfı özellikleri tanımladım Mekan No Ad ve Alan olarak
        public int MekanNo { get; set; }
        public string Ad { get; set; }
        public double Alan { get; set; }

        public Mekan(int mekanNo, string ad, double alan) // Mekan parametreli constructor
        {
            MekanNo = mekanNo;
            Ad = ad;
            Alan = alan;
        }

        public Mekan() { } // mekan boş constructor
    }

}