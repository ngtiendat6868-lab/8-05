using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX05
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap mot ky tu: ");
            char ch = char.ToLower(Convert.ToChar(Console.ReadLine()));

            if (char.IsDigit(ch))
            {
                Console.WriteLine("Day la mot chu so.");
            }
            else if ("aeiou".Contains(ch))
            {
                Console.WriteLine("Day la mot nguyen am.");
            }
            else
            {
                Console.WriteLine("Day la ky tu khac (hoac phu am).");
            }
            Console.ReadKey();
        }
    }
}
