using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_ÖDEV_1
{
    public class Menu
    {
        private List<Yiyecek> liste = new List<Yiyecek>();

        public void Ekle(Yiyecek y) // Menüye yeni yiyecek ekleyen metod
        {
            liste.Add(y);
        }

        public void Sil(int indeks)
        {
            if (indeks >= 0 && indeks < liste.Count)   //Menüdeki seçilen yiyeceği silen metod
            {
                liste.RemoveAt(indeks);
            }
        }

        public List<Yiyecek> MenuYazdir() // Menüdeki tüm yiyecekleri döndüren metod
        {
            return liste;
        }
       
    }
}