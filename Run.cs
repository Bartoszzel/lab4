using System;
using System.Collections.Generic;

namespace Lab5
{
    public static class Run
    {
        public static void Sprawdz(string opis, bool warunek)
        {
            if (warunek)
            {
                Console.WriteLine("[OK] " + opis);
            }
            else
            {
                Console.WriteLine("[BLAD] " + opis);
            }
        }

        public static void WyswietlZespol(List<Robot> zespol)
        {
            foreach (Robot robot in zespol)
            {
                robot.WyswietlStan();
            }
        }

        public static void UruchomRunde(List<Robot> zespol, int numer)
        {
            Console.WriteLine("--- Runda " + numer + " ---");
            foreach (Robot robot in zespol)
            {
                robot.WykonajAkcje(); // polimorfizm - wersja metody zalezy od typu obiektu
            }
        }

        public static void SprawdzWalidacje()
        {
            Console.WriteLine("=== Walidacja: zle argumenty ===");

            try
            {
                Robot r = new RobotPatrolowy(null!, 50);
                Sprawdz("nazwa null", false);
            }
            catch (ArgumentException)
            {
                Sprawdz("nazwa null", true);
            }

            try
            {
                Robot r = new RobotPatrolowy(" A ", 50);
                Sprawdz("nazwa 1 znak", false);
            }
            catch (ArgumentException)
            {
                Sprawdz("nazwa 1 znak", true);
            }

            try
            {
                Robot r = new RobotPatrolowy("Test", -1);
                Sprawdz("energia -1", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Sprawdz("energia -1", true);
            }

            try
            {
                Robot r = new RobotPatrolowy("Test", 101);
                Sprawdz("energia 101", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Sprawdz("energia 101", true);
            }

            Robot test = new RobotPatrolowy("Test", 50);
            try
            {
                test.Doladuj(0);
                Sprawdz("Doladuj(0)", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Sprawdz("Doladuj(0)", true);
            }

            try
            {
                test.Doladuj(101);
                Sprawdz("Doladuj(101)", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Sprawdz("Doladuj(101)", true);
            }

            try
            {
                RobotGasniczy g = new RobotGasniczy("Strazak", 50, -1);
                Sprawdz("woda -1", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Sprawdz("woda -1", true);
            }

            try
            {
                RobotPoszukiwawczy p = new RobotPoszukiwawczy("Szukacz", 40, 0);
                Sprawdz("zasieg 0", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Sprawdz("zasieg 0", true);
            }

            try
            {
                RobotTransportowy t = new RobotTransportowy("Tragarz", 60, 0);
                Sprawdz("ladownosc 0", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Sprawdz("ladownosc 0", true);
            }

            try
            {
                ZbiornikWody z = new ZbiornikWody(-1);
                Sprawdz("zbiornik -1", false);
            }
            catch (ArgumentOutOfRangeException)
            {
                Sprawdz("zbiornik -1", true);
            }

            Console.WriteLine();
        }

        public static void SprawdzPrzypadkiBrzegowe()
        {
            Console.WriteLine("=== Przypadki brzegowe ===");

            RobotGasniczy g1 = new RobotGasniczy("Strazak A", 15, 30);
            g1.WykonajAkcje();
            Sprawdz("jest woda, za malo energii - woda nie ubywa", g1.ZapasWody == 30 && g1.LiczbaAkcji == 0);

            RobotGasniczy g2 = new RobotGasniczy("Strazak B", 50, 5);
            g2.WykonajAkcje();
            Sprawdz("jest energia, za malo wody - energia nie ubywa", g2.Energia == 50 && g2.LiczbaAkcji == 0);

            Robot r = new RobotPatrolowy("Dokladny", 10);
            r.WykonajAkcje();
            Sprawdz("energia rowna kosztowi - akcja wykonana", r.Energia == 0 && r.LiczbaAkcji == 1);

            r.WykonajAkcje();
            Sprawdz("nieudana akcja nie zwieksza licznika", r.LiczbaAkcji == 1);

            Robot l = new RobotPatrolowy("Ladowany", 90);
            l.Doladuj(20);
            Sprawdz("doladowanie nie przekracza 100", l.Energia == 100);

            // r.Energia = 100;           // blad kompilacji - private set
            // r.LiczbaAkcji = 5;         // blad kompilacji - private set
            // r.SprobujWykonacAkcje(10); // blad kompilacji - metoda protected
            // Robot x = new Robot("X", 50); // blad kompilacji - klasa abstrakcyjna

            Console.WriteLine();
        }

        // Etap D - zle porcje wody: wyjatek i brak zmiany zapasu
        public static void SprawdzZlePorcjeWody(RobotGasniczy strazak, ZbiornikWody zbiornik)
        {
            int[] zleWartosci = { 0, 21 };

            foreach (int litry in zleWartosci)
            {
                int przed = strazak.ZapasWody;
                bool wyjatek = false;
                try
                {
                    strazak.UzupelnijWode(litry);
                }
                catch (ArgumentOutOfRangeException)
                {
                    wyjatek = true;
                }
                Sprawdz("Strazak UzupelnijWode(" + litry + ") - wyjatek, zapas bez zmian",
                    wyjatek && strazak.ZapasWody == przed);
            }

            foreach (int litry in zleWartosci)
            {
                int przed = zbiornik.ZapasWody;
                bool wyjatek = false;
                try
                {
                    zbiornik.UzupelnijWode(litry);
                }
                catch (ArgumentOutOfRangeException)
                {
                    wyjatek = true;
                }
                Sprawdz("Zbiornik UzupelnijWode(" + litry + ") - wyjatek, zapas bez zmian",
                    wyjatek && zbiornik.ZapasWody == przed);
            }
        }
    }
}
