using GeometrikSekiller;
using System;

public class Program
{
    public static void Main(string[] args)
    {
        Kare k1 = new Kare(5.0);
        Daire d1 = new Daire(3.5);

        ISekil[] sekiller = new ISekil[] { k1, d1, new Kare(10) };

        Console.WriteLine("\n==================================");
        Console.WriteLine("Tüm Şekillerin Bilgilerini Yazdırma:");
        Console.WriteLine("==================================");

        foreach (ISekil sekil in sekiller)
        {
            sekil.BilgiYazdir();
        }

        Console.WriteLine("\nKare K1'in Alanı: " + k1.AlanHesapla());
        Console.WriteLine("Daire D1'in Çevresi: " + d1.CevreHesapla());

        Console.ReadKey();
    }
}
