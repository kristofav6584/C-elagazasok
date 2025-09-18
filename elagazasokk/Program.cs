using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace elagazasokk
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //feladat1
            Console.WriteLine("Adj meg egy számot: ");
            int szam = int.Parse(Console.ReadLine());
            if (szam % 2 == 0)
            {
                Console.WriteLine("a szám páros");
            }
            else
            {
                Console.WriteLine("A szám páratlan");
            }
            //feladat2
            Console.Write("Adj meg egy számot: ");
            int szam2 = int.Parse(Console.ReadLine());

            if (szam2 > 0)
            {
                Console.WriteLine("A szám pozitív.");
            }
            else if (szam2 < 0)
            {
                Console.WriteLine("A szám negatív.");
            }
            else
            {
                Console.WriteLine("A szám nulla.");
            }
            //feladat3
            Console.Write("Adj meg egy hónapszámot (1-12): ");
            int honap = int.Parse(Console.ReadLine());

            if (honap >= 3 && honap <= 5)
                Console.WriteLine("Tavasz");
            else if (honap >= 6 && honap <= 8)
                Console.WriteLine("Nyár");
            else if (honap >= 9 && honap <= 11)
                Console.WriteLine("Ősz");
            else if (honap == 12 || honap == 1 || honap == 2)
                Console.WriteLine("Tél");
            //feladat4
            Console.Write("Add meg az életkorod: ");
            int eletkor = int.Parse(Console.ReadLine());

            if (eletkor >= 18)
                Console.WriteLine("Szavazhatsz.");
            else
                Console.WriteLine("Még nem szavazhatsz.");
            //feladat5
            Console.Write("Adj meg egy jegyet (1-5): ");
            int jegy = int.Parse(Console.ReadLine());

            if (jegy == 1 || jegy == 2)
                Console.WriteLine("Elégtelen");
            else if (jegy == 3)
                Console.WriteLine("Elégséges");
            else if (jegy == 4)
                Console.WriteLine("Jó");
            else if (jegy == 5)
                Console.WriteLine("Jeles");
            //feladat6
            int titkosSzam = 7;

            Console.Write("Találd ki a számot: ");
            int tipp = int.Parse(Console.ReadLine());

            if (tipp == titkosSzam)
                Console.WriteLine("Eltaláltad!");
            else
                Console.WriteLine("Nem találtad el. A szám a " + titkosSzam + " volt.");
            //feladat7
            Console.Write("Adj meg egy számot: ");
            int szam4 = int.Parse(Console.ReadLine());

            if (szam4 > 0 && szam4 % 2 == 0)
                Console.WriteLine("A szám pozitív és páros.");
            else
                Console.WriteLine("A szám nem pozitív páros.");
            //feladat9
            Console.Write("Adj meg egy karaktert: ");
            char ch = Console.ReadKey().KeyChar;
            Console.WriteLine();

            if (char.IsLetter(ch))
                Console.WriteLine("Betű.");
            else if (char.IsDigit(ch))
                Console.WriteLine("Szám.");
            else
                Console.WriteLine("Nem betű és nem szám.");
            //feladat10
            Console.Write("Add meg a jelszót: ");
            string jelszo = Console.ReadLine();

            if (jelszo == "titok123")
                Console.WriteLine("Hozzáférés engedélyezve.");
            else
                Console.WriteLine("Hibás jelszó.");
            //feladat11
            Console.Write("Add meg az első számot: ");
            int a = int.Parse(Console.ReadLine());

            Console.Write("Add meg a második számot: ");
            int b = int.Parse(Console.ReadLine());

            Console.Write("Add meg a harmadik számot: ");
            int c = int.Parse(Console.ReadLine());

            int max = a;

            if (b > max) max = b;
            if (c > max) max = c;

            Console.WriteLine("A legnagyobb szám: " + max);
        }
    }
}
