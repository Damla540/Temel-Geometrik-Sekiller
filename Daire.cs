using System;

namespace GeometrikSekiller
{
    public class Daire : TemelSekil
    {
        public double Yaricap { get; set; }

        public Daire(double yaricap) : base("Daire")
        {
            if (yaricap > 0)
            {
                this.Yaricap = yaricap;
            }
            else
            {
                Console.WriteLine("Hata: Yarıçap pozitif olmalıdır. Varsayılan 1 olarak ayarlandı.");
                this.Yaricap = 1;
            }
        }

        public override double AlanHesapla()
        {
            return Math.PI * Yaricap * Yaricap;
        }

        public override double CevreHesapla()
        {
            return 2 * Math.PI * Yaricap;
        }

        public override void BilgiYazdir()
        {
            base.BilgiYazdir();
            Console.WriteLine($"Yarıçap: {Yaricap:F2}");
        }
    }
}
