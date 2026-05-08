using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX15
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap so can kiem tra: ");
            int n = Convert.ToInt32(Console.ReadLine());
            int dem = 0;

            for (int i = 1; i <= n; i++)
            {
                if (n % i == 0) dem++;
            }

            if (dem == 2)
                Console.WriteLine($"{n} la so nguyen to.");
            else
                Console.WriteLine($"{n} khong phai la so nguyen to.");
            Console.ReadKey();
        }
    }
}
