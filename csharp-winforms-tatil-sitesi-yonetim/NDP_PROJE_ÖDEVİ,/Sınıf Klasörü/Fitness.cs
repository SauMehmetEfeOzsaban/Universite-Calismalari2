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
    public class Fitness : Mekan // fitness sınıfı mekan ana sınıfından miras alıyor
    {
        

        public Fitness(int mekanNo, string ad, double alan)  // parametreli fitness constructırı
            : base(mekanNo, ad, alan) //mekan ana sayfasından parametreler çağrılmıştır
        {
            
        }

        public Fitness() { } // fitness boş constructor
    }
}