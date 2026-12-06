using System;

namespace Lab5
{
    public abstract class Robot
    {
        public string Nazwa { get; }
        public int Energia { get; private set; }
        public int LiczbaAkcji { get; private set; }

        protected Robot(string nazwa, int energiaPoczatkowa)
        {
            if (nazwa == null || nazwa.Trim().Length < 2)
            {
                throw new ArgumentException("Nazwa musi miec co najmniej 2 znaki.");
            }
            if (energiaPoczatkowa < 0 || energiaPoczatkowa > 100)
            {
                throw new ArgumentOutOfRangeException("energiaPoczatkowa", "Energia musi byc od 0 do 100.");
            }

            Nazwa = nazwa.Trim();
            Energia = energiaPoczatkowa;
            LiczbaAkcji = 0;
        }

        public void Doladuj(int jednostki)
        {
            if (jednostki < 1 || jednostki > 100)
            {
                throw new ArgumentOutOfRangeException("jednostki", "Doladowanie musi byc od 1 do 100.");
            }

            Energia = Energia + jednostki;
            if (Energia > 100)
            {
                Energia = 100;
            }
        }

        protected bool SprobujWykonacAkcje(int koszt)
        {
            if (koszt <= 0)
            {
                throw new ArgumentOutOfRangeException("koszt", "Koszt musi byc wiekszy od zera.");
            }

            if (Energia < koszt)
            {
                return false;
            }

            Energia = Energia - koszt;
            LiczbaAkcji++;
            return true;
        }

        public abstract void WykonajAkcje();

        public virtual void WyswietlStan()
        {
            Console.WriteLine(Nazwa + " - energia: " + Energia + ", akcje: " + LiczbaAkcji);
        }
    }
}
