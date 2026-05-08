using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX14
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap vao khoang ket thuc: ");
            int n = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine($"Cac so hoan hao tu 1 den {n}:");
            for (int j = 1; j <= n; j++)
            {
                int sum = 0;
                for (int i = 1; i < j; i++)
                {
                    if (j % i == 0) sum += i;
                }
                if (sum == j) Console.Write($"{j} ");
            }
            Console.ReadKey();
        }
    }
}
