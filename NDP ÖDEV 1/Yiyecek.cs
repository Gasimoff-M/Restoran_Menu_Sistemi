using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NDP_ÖDEV_1
{
    internal class Yiyecek
    {
        public string adi;
        public string cins;
        public double fiyat;
        public double KdvOrani;

        public Yiyecek()
        {
            adi = " ";
            cins = " ";
            fiyat = 0;
            KdvOrani = 0;
        }

        public Yiyecek(string a, string c, double f, double kdv)
        {
            adi = a;
            cins = c;
            fiyat = f;
            KdvOrani = kdv;
        }
        public override string ToString()
        {
            return $"{adi} - {cins} - {fiyat} TL - KDV: {KdvOrani}% ";
        }


    }
    class Meyve : Yiyecek
    {
        public double kalori;

        public Meyve()
        {
            kalori = 0;
        }

        public Meyve(string a, string c, double f, double kdv, double k)
            : base(a, c, f, kdv)
        {
            kalori = k;
        }

        public override string ToString()
        {
            return $"{adi} - {cins} - {fiyat} TL - KDV: {KdvOrani}% - {kalori} Kalori";
        }

    }

    class Tatli : Yiyecek
    {
        public double kalori;

        public Tatli()
        {
            kalori = 0;
        }

        public Tatli(string a, string c, double f, double kdv, double k)
            : base(a, c, f, kdv)
        {
            kalori = k;
        }

        public override string ToString()
        {
            return $"{adi} - {cins} - {fiyat} TL - KDV: {KdvOrani}% - {kalori} Kalori";
        }

    }


    class Salata : Yiyecek
    {
        public double kalori;

        public Salata()
        {
            kalori = 0;
        }

        public Salata(string a, string c, double f, double kdv, double k)
            : base(a, c, f, kdv)
        {
            kalori = k;
        }

        public override string ToString()
        {
            return $"{adi} - {cins} - {fiyat} TL - KDV: {KdvOrani}% - {kalori} Kalori";
        }

    }


    class İcecek : Yiyecek
    {
        public double kalori;

        public İcecek()
        {
            kalori = 0;
        }

        public İcecek(string a, string c, double f, double kdv, double k)
            : base(a, c, f, kdv)
        {
            kalori = k;
        }

        public override string ToString()
        {
            return $"{adi} - {cins} - {fiyat} TL - KDV: {KdvOrani}% - {kalori}";
        }

    }
}
