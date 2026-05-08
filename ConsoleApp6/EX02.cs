using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX02
    {
        static void Main(string[] args)
        {
            Console.WriteLine("y \t x = y^2 + 2y + 1");
            Console.WriteLine("-----------------------");

            for (int y = -5; y <= 5; y++)
            {
                int x = (y * y) + (2 * y) + 1;
                Console.WriteLine($"{y} \t {x}");
            }
            Console.ReadKey();
        }
    }
}
