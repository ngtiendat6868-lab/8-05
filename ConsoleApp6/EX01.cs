using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp6
{
    internal class EX01
    {
        static void Main(string[] args)
        {
            // Gọi hàm ex1 để chạy bài 1
            ex1();

            // Khi nào làm bài 2 thì bỏ comment dòng dưới
            // ex2(); 

            Console.WriteLine("\nNhan phim bat ky de thoat...");
            Console.ReadKey();
        }

        // Viết hàm ex1 ở đây (phía dưới hàm Main)
        static void ex1()
        {
            Console.WriteLine("--- BAI 1: MAY TINH CO BAN ---");

            Console.Write("Nhap so thu nhat: ");
            double num1 = Convert.ToDouble(Console.ReadLine());

            Console.Write("Nhap phep tinh (+, -, *, x, /): ");
            char op = Convert.ToChar(Console.ReadLine());

            Console.Write("Nhap so thu hai: ");
            double num2 = Convert.ToDouble(Console.ReadLine());

            switch (op)
            {
                case '+':
                    Console.WriteLine($"Ket qua: {num1} + {num2} = {num1 + num2}");
                    break;
                case '-':
                    Console.WriteLine($"Ket qua: {num1} - {num2} = {num1 - num2}");
                    break;
                case '*':
                case 'x':
                    Console.WriteLine($"Ket qua: {num1} * {num2} = {num1 * num2}");
                    break;
                case '/':
                    if (num2 != 0)
                        Console.WriteLine($"Ket qua: {num1} / {num2} = {num1 / num2}");
                    else
                        Console.WriteLine("Loi: Khong the chia cho 0!");
                    break;
                default:
                    Console.WriteLine("Phep tinh khong hop le.");
                    break;
            }
        }

        // Bạn có thể chuẩn bị sẵn khung cho bài 2 ở đây
        static void ex2()
        {
            // Code bài 2 sẽ nằm ở đây
        }
    }

}
