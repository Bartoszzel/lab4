using System;

namespace Lab5
{
    public class RobotTransportowy : Robot
    {
        public int Ladownosc { get; }

        public RobotTransportowy(string nazwa, int energiaPoczatkowa, int ladownosc)
            : base(nazwa, energiaPoczatkowa)
        {
            if (ladownosc <= 0)
            {
                throw new ArgumentOutOfRangeException("ladownosc", "Ladownosc musi byc wieksza od zera.");
            }
            Ladownosc = ladownosc;
        }

        public override void WykonajAkcje()
        {
            if (SprobujWykonacAkcje(25))
            {
                Console.WriteLine(Nazwa + ": przewieziono ladunek " + Ladownosc + " kg.");
            }
            else
            {
                Console.WriteLine(Nazwa + ": za malo energii.");
            }
        }

        public override void WyswietlStan()
        {
            base.WyswietlStan();
            Console.WriteLine("  ladownosc: " + Ladownosc + " kg");
        }
    }
}
