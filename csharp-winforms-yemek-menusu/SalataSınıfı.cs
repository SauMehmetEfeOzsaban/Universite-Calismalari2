using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_ÖDEV_1
{
    public class Salata : Yiyecek // Salata sınıfı, Yiyecek sınıfından türetildi
    {
        public int kalori;

        public Salata(string a, string c, double f, double kdv, int k)
            : base(a, c, f, kdv)                                          //Yiyecek sınıfının constructor'ını çağırdım
        {
            kalori = k;
        }

        public override string Yazdir() // Salata bilgilerini string olarak döndürdüm
        {
            return adi + "\t" + cins + "\t" + fiyat + "\t" + kdvOrani + "\t" + kalori + "\tsalata";

        }
    }
}
