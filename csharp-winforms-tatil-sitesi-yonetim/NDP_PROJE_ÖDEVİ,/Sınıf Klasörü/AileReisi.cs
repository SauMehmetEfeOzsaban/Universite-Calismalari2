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

    public class AileReisi : Oturan  //aile reisi sınıfı oturan sınıfından miras alıyor
    {
        public string Telefon { get; set; } // telefon özelliği

        public AileReisi(string adSoyad, string tcNo, int daireNo, string telefon) // aile reisi constructor parametreli
            : base(adSoyad, tcNo, daireNo) // Oturan sınıfına ait parametreler de aktarılır
        {
            Telefon = telefon;
        }

        public AileReisi() { } // parametresiz constructor
    }
}