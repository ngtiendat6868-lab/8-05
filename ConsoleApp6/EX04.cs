using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX04
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap ban kinh hinh cau: ");
            double r = Convert.ToDouble(Console.ReadLine());

            double surfaceArea = 4 * Math.PI * Math.Pow(r, 2);
            double volume = (4.0 / 3.0) * Math.PI * Math.Pow(r, 3);

            Console.WriteLine($"Dien tich be mat: {surfaceArea}");
            Console.WriteLine($"The tich: {volume}");
            Console.ReadKey();
        }
    }
}
