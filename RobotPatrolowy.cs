using System;

namespace Lab5
{
    public class RobotPatrolowy : Robot
    {
        public RobotPatrolowy(string nazwa, int energiaPoczatkowa)
            : base(nazwa, energiaPoczatkowa)
        {
        }

        public override void WykonajAkcje()
        {
            if (SprobujWykonacAkcje(10))
            {
                Console.WriteLine(Nazwa + ": patrol wykonany.");
            }
            else
            {
                Console.WriteLine(Nazwa + ": za malo energii.");
            }
        }
    }
}
