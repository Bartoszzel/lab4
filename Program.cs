using System;
using System.Collections.Generic;

namespace Lab5
{
    public class Program
    {
        public static void Main()
        {
            // Etap A + B - lista robotow konkretnych klas
            Console.WriteLine("=== Etap A/B: zespol na liscie ===");

            RobotPatrolowy patrol = new RobotPatrolowy("Patrol", 30);
            RobotGasniczy strazak = new RobotGasniczy("Strazak", 50, 20);
            RobotPoszukiwawczy szukacz = new RobotPoszukiwawczy("Szukacz", 40, 100);

            List<Robot> zespol = new List<Robot>();
            zespol.Add(patrol);
            zespol.Add(strazak);
            zespol.Add(szukacz);

            Run.WyswietlZespol(zespol);
            for (int i = 1; i <= 3; i++)
            {
                Run.UruchomRunde(zespol, i);
                Run.WyswietlZespol(zespol);
            }

            Run.Sprawdz("Patrol po 3 rundach: energia 0, 3 akcje",
                patrol.Energia == 0 && patrol.LiczbaAkcji == 3);
            Run.Sprawdz("Strazak po 3 rundach: energia 10, woda 0, 2 akcje",
                strazak.Energia == 10 && strazak.ZapasWody == 0 && strazak.LiczbaAkcji == 2);
            Run.Sprawdz("Szukacz po 3 rundach: energia 10, 2 akcje",
                szukacz.Energia == 10 && szukacz.LiczbaAkcji == 2);

            // Po trzeciej rundzie dolacza Rezerwa
            RobotPatrolowy rezerwa = new RobotPatrolowy("Rezerwa", 10);
            zespol.Add(rezerwa);

            Run.UruchomRunde(zespol, 4);
            Run.WyswietlZespol(zespol);
            Run.Sprawdz("Rezerwa po 4 rundzie: energia 0, 1 akcja",
                rezerwa.Energia == 0 && rezerwa.LiczbaAkcji == 1);
            Console.WriteLine();

            // Etap C - stacja serwisowa
            Console.WriteLine("=== Etap C/D: stacja serwisowa ===");

            ZbiornikWody zbiornik = new ZbiornikWody(20);
            Run.Sprawdz("przed serwisem: Strazak 0 l, zbiornik 20 l",
                strazak.ZapasWody == 0 && zbiornik.ZapasWody == 20);

            List<IUzupelnialnyWoda> stacja = new List<IUzupelnialnyWoda>();
            stacja.Add(strazak);   // ten sam obiekt co na liscie zespolu
            stacja.Add(zbiornik);
            // stacja.Add(patrol); // blad CS1503: nie mozna przekonwertowac RobotPatrolowy na IUzupelnialnyWoda

            foreach (IUzupelnialnyWoda element in stacja)
            {
                element.UzupelnijWode(5);
            }

            Console.WriteLine("Strazak: " + strazak.ZapasWody + " l, zbiornik: " + zbiornik.ZapasWody + " l");
            Run.Sprawdz("po serwisie: Strazak 5 l, zbiornik 25 l",
                strazak.ZapasWody == 5 && zbiornik.ZapasWody == 25);

            // Etap D - zle porcje wody
            Run.SprawdzZlePorcjeWody(strazak, zbiornik);
            Console.WriteLine();

            // Walidacja i przypadki brzegowe z poprzedniego laboratorium
            Run.SprawdzWalidacje();
            Run.SprawdzPrzypadkiBrzegowe();

            // Rozszerzenie - robot transportowy
            Console.WriteLine("=== Rozszerzenie ===");
            List<Robot> zespol2 = new List<Robot>();
            zespol2.Add(new RobotPatrolowy("Patrol", 30));
            zespol2.Add(new RobotGasniczy("Strazak", 50, 20));
            zespol2.Add(new RobotPoszukiwawczy("Szukacz", 40, 100));
            zespol2.Add(new RobotTransportowy("Tragarz", 60, 250));

            Run.WyswietlZespol(zespol2);
            for (int i = 1; i <= 3; i++)
            {
                Run.UruchomRunde(zespol2, i);
                Run.WyswietlZespol(zespol2);
            }
        }
    }
}
