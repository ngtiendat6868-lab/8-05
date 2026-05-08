using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX03
    {
        static void Main(string[] args)
        {
            Console.Write("Nhap quang duong (met): ");
            float distance = Convert.ToSingle(Console.ReadLine());
            Console.Write("Nhap gio: ");
            float hours = Convert.ToSingle(Console.ReadLine());
            Console.Write("Nhap phut: ");
            float minutes = Convert.ToSingle(Console.ReadLine());
            Console.Write("Nhap giay: ");
            float seconds = Convert.ToSingle(Console.ReadLine());

            // Quy doi tat ca thoi gian ra gio
            float timeInHours = hours + (minutes / 60) + (seconds / 3600);

            float kph = (distance / 1000) / timeInHours;
            float mph = kph / 1.609f;

            Console.WriteLine($"Van toc km/h: {kph}");
            Console.WriteLine($"Van toc miles/h: {mph}");
            Console.ReadKey();
        }
    }
}
