using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX09
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap canh thu nhat: ");
            int side1 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap canh thu hai: ");
            int side2 = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap canh thu ba: ");
            int side3 = Convert.ToInt32(Console.ReadLine());

            if (side1 == side2 && side2 == side3)
                Console.WriteLine("Day la tam giac deu (Equilateral).");
            else if (side1 == side2 || side1 == side3 || side2 == side3)
                Console.WriteLine("Day la tam giac can (Isosceles).");
            else
                Console.WriteLine("Day la tam giac thuong (Scalene).");

            Console.ReadKey();
        }
    }
}
