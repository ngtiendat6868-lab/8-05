using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX13
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap so n: ");
            int n = Convert.ToInt32(Console.ReadLine());
            double s = 0.0;

            for (int i = 1; i <= n; i++)
            {
                Console.Write($"1/{i} " + (i < n ? "+ " : ""));
                s += 1.0 / i;
            }
            Console.WriteLine($"\nTong cua day la: {s}");
            Console.ReadKey();
        }
    }
}
