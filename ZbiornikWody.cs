using System;

namespace Lab5
{
    public class ZbiornikWody : IUzupelnialnyWoda
    {
        public int ZapasWody { get; private set; }

        public ZbiornikWody(int zapasPoczatkowy)
        {
            if (zapasPoczatkowy < 0)
            {
                throw new ArgumentOutOfRangeException("zapasPoczatkowy", "Zapas wody nie moze byc ujemny.");
            }
            ZapasWody = zapasPoczatkowy;
        }

        public void UzupelnijWode(int litry)
        {
            if (litry < 1 || litry > 20)
            {
                throw new ArgumentOutOfRangeException("litry", "Mozna uzupelnic od 1 do 20 litrow.");
            }
            ZapasWody = ZapasWody + litry;
        }
    }
}
