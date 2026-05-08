using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX06
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap vao mot so nguyen: ");
            int n = Convert.ToInt32(Console.ReadLine());

            if (n % 2 == 0)
            {
                Console.WriteLine($"{n} la so chan.");
            }
            else
            {
                Console.WriteLine($"{n} la so le.");
            }
            Console.ReadKey();
        }
    }
}
