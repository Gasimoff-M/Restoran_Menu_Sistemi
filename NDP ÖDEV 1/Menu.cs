using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_ÖDEV_1
{
    internal class Menü
    {
        private List<Yiyecek> liste;

        public Menü()
        {
            liste = new List<Yiyecek>();
        }

        public void Ekle(Yiyecek yiyecek)
        {
            liste.Add(yiyecek);
        }

        public void Sil(int indeks)
        {
            if (indeks >= 0 && indeks < liste.Count)
            {
                liste.RemoveAt(indeks);
            }
            else
            {
                Console.WriteLine("Geçersiz indeks.");
            }
        }

        public List<Yiyecek> MenuYazdir()
        {
            return liste;
        }

    }
}
