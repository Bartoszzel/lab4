using System;

namespace Lab5
{
    public class RobotPoszukiwawczy : Robot
    {
        public int ZasiegSkanera { get; }

        public RobotPoszukiwawczy(string nazwa, int energiaPoczatkowa, int zasiegSkanera)
            : base(nazwa, energiaPoczatkowa)
        {
            if (zasiegSkanera <= 0)
            {
                throw new ArgumentOutOfRangeException("zasiegSkanera", "Zasieg musi byc wiekszy od zera.");
            }
            ZasiegSkanera = zasiegSkanera;
        }

        public override void WykonajAkcje()
        {
            if (SprobujWykonacAkcje(15))
            {
                Console.WriteLine(Nazwa + ": skanowanie w zasiegu " + ZasiegSkanera + " m.");
            }
            else
            {
                Console.WriteLine(Nazwa + ": za malo energii.");
            }
        }

        public override void WyswietlStan()
        {
            base.WyswietlStan();
            Console.WriteLine("  zasieg skanera: " + ZasiegSkanera + " m");
        }
    }
}
