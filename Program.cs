using System;

namespace GeometrikSekiller
{
    // 1. Arayüz (Interface) Tanımı
    public interface ISekil
    {
        double AlanHesapla();
        double CevreHesapla();
        void BilgiYazdir();
    }

    // 2. Soyut (Abstract) Temel Sınıf
    public abstract class TemelSekil : ISekil
    {
        public string SekilAdi { get; protected set; }

        public abstract double AlanHesapla();
        public abstract double CevreHesapla();

        public TemelSekil(string ad)
        {
            this.SekilAdi = ad;
            Console.WriteLine($"\n[{SekilAdi}] nesnesi oluşturuluyor...");
        }

        public virtual void BilgiYazdir()
        {
            Console.WriteLine($"*** Şekil Tipi: {SekilAdi} ***");
            Console.WriteLine($"Alan: {AlanHesapla():F2}");
            Console.WriteLine($"Çevre: {CevreHesapla():F2}");
        }
    }
}
