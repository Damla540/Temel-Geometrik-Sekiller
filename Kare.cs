using System;

namespace GeometrikSekiller
{
    public class Kare : TemelSekil
    {
        public double KenarUzunlugu { get; set; }

        public Kare(double kenar) : base("Kare")
        {
            if (kenar > 0)
            {
                this.KenarUzunlugu = kenar;
            }
            else
            {
                Console.WriteLine("Hata: Kenar uzunluğu pozitif olmalıdır. Varsayılan 1 olarak ayarlandı.");
                this.KenarUzunlugu = 1;
            }
        }

        public override double AlanHesapla()
        {
            return KenarUzunlugu * KenarUzunlugu;
        }

        public override double CevreHesapla()
        {
            return 4 * KenarUzunlugu;
        }
    }
}
