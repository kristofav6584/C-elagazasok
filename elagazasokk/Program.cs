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
            if (szam % 2 == 0) {
                Console.WriteLine("a szám páros");
            }
            else {
                Console.WriteLine("A szám páratlan");
                    }
        }
    }
}
