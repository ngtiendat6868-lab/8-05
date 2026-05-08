using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class RX07
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap so thu nhat: ");
            int a = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap so thu hai: ");
            int b = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap so thu ba: ");
            int c = Convert.ToInt32(Console.ReadLine());

            int max = a;

            if (b > max) max = b;
            if (c > max) max = c;

            Console.WriteLine($"So lon nhat trong ba so la: {max}");
            Console.ReadKey();
        }
    }
}
