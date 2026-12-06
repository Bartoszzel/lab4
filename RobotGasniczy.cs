using System;

namespace Lab5
{
    public class RobotGasniczy : Robot, IUzupelnialnyWoda
    {
        public int ZapasWody { get; private set; }

        public RobotGasniczy(string nazwa, int energiaPoczatkowa, int zapasWody)
            : base(nazwa, energiaPoczatkowa)
        {
            if (zapasWody < 0)
            {
                throw new ArgumentOutOfRangeException("zapasWody", "Zapas wody nie moze byc ujemny.");
            }
            ZapasWody = zapasWody;
        }

        public override void WykonajAkcje()
        {
            if (ZapasWody < 10)
            {
                Console.WriteLine(Nazwa + ": brak wody.");
                return;
            }

            if (SprobujWykonacAkcje(20))
            {
                ZapasWody = ZapasWody - 10;
                Console.WriteLine(Nazwa + ": gaszenie pozaru.");
            }
            else
            {
                Console.WriteLine(Nazwa + ": za malo energii.");
            }
        }

        public void UzupelnijWode(int litry)
        {
            if (litry < 1 || litry > 20)
            {
                throw new ArgumentOutOfRangeException("litry", "Mozna uzupelnic od 1 do 20 litrow.");
            }
            ZapasWody = ZapasWody + litry;
        }

        public override void WyswietlStan()
        {
            base.WyswietlStan();
            Console.WriteLine("  woda: " + ZapasWody + " l");
        }
    }
}
