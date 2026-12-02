using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_ÖDEV_1
{
    public class Yiyecek // Temel yiyecek sınıfını oluşturdum tüm yiyecekler burdan türetiliyor
    {
        public string adi;   
        public string cins;
        public double fiyat;
        public double kdvOrani;

        
        public Yiyecek() //Varsayılan Kurucuda Değişken Değerini Sıfırladım
        {
            adi = "";
            cins = "";
            fiyat = 0.0;
            kdvOrani = 0.0;
        }
        public Yiyecek(string a, string c, double f, double kdv)
        {
            adi = a;
            cins = c;
            fiyat = f;
            kdvOrani = kdv;
        }

        public virtual  string Yazdir() //Yiyeceğin Bilgilerini string olarak döndürdüm
        {
            return adi + "\t" + cins + "\t" + fiyat + "\t" + kdvOrani;
        }
    }
}