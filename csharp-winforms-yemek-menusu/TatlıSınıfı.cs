using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_ÖDEV_1
{
    public class Tatlı : Yiyecek       //Tatlı sınıfı Yiyecek sınıfından türettim
    {
        public int kalori;

        public Tatlı(string a, string c, double f, double kdv, int k)
            : base(a, c, f, kdv)                                         
        { 
            kalori = k;
        }

        public override string Yazdir()    //Tatlının bilgilerini string olarak döndürttüm
        {
            return adi + "\t" + cins + "\t" + fiyat + "\t" + kdvOrani + "\t" + kalori + "\ttatlı";

        }
    }
}
