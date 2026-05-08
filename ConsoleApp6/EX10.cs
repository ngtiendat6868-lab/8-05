using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX10
    {
        static void Main(string[] args)
        {
            int sum = 0;
            Console.WriteLine("Nhap 10 so bat ky:");
            for (int i = 1; i <= 10; i++)
            {
                Console.Write($"So thu {i}: ");
                sum += Convert.ToInt32(Console.ReadLine());
            }

            double avg = sum / 10.0;
            Console.WriteLine($"Tong: {sum}");
            Console.WriteLine($"Trung binh cong: {avg}");
            Console.ReadKey();
        }
    }
}
