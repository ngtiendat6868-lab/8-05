using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX08
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap toa do X: ");
            int x = Convert.ToInt32(Console.ReadLine());
            Console.Write("Nhap toa do Y: ");
            int y = Convert.ToInt32(Console.ReadLine());

            if (x > 0 && y > 0)
                Console.WriteLine($"Toa do ({x},{y}) nam o Goc phan tu thu I.");
            else if (x < 0 && y > 0)
                Console.WriteLine($"Toa do ({x},{y}) nam o Goc phan tu thu II.");
            else if (x < 0 && y < 0)
                Console.WriteLine($"Toa do ({x},{y}) nam o Goc phan tu thu III.");
            else if (x > 0 && y < 0)
                Console.WriteLine($"Toa do ({x},{y}) nam o Goc phan tu thu IV.");
            else if (x == 0 && y == 0)
                Console.WriteLine($"Toa do ({x},{y}) nam tai Goc toa do.");
            else
                Console.WriteLine($"Toa do ({x},{y}) nam tren truc toa do.");

            Console.ReadKey();
        }
    }
}
