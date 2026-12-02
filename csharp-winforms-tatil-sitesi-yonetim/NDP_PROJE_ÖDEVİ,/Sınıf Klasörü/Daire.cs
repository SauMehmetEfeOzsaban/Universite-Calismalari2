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
    public class Daire : Mekan
    {
        public int KatNo { get; set; }  // katno ve daire no özellikleri tanımladım
        public int DaireNo { get; set; }

        public Daire(int mekanNo, string ad, double alan, int katNo, int daireNo) // daire parametreli constructorı
            : base(mekanNo, ad, alan) // mekan ana sınıfından da parametrelerr aktarılır
        {
            KatNo = katNo;
            DaireNo = daireNo;
        }

        public Daire() { } // daire boş constructor
    }
}
