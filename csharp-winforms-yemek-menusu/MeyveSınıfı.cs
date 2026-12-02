using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_ÖDEV_1
{
    public class Meyve : Yiyecek  //Meyve sınıfı yiyecek sınıfından miras alıyor 
    {
        public int kalori;

        public Meyve(string a, string c, double f, double kdv, int k)
            : base(a, c, f, kdv)
        {
            kalori = k;
        }

        public override string Yazdir() // Meyve bilgilerini içeren metodu override ediyor
        {
            return adi + "\t" + cins + "\t" + fiyat + "\t" + kdvOrani + "\t" + kalori + "\tmeyve";
        }
    }
}