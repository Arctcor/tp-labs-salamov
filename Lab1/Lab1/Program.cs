using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Lab1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Номер задания(1-4): ");

            if (!int.TryParse(Console.ReadLine(), out int task) || task < 1 || task > 4)
            {
                Console.WriteLine("Ошибка: нужно целое число от 1 до 4.");
                return;
            }

            switch (task)
            {
                case 1:
                    Console.Write("Введите n: ");
                    if (!int.TryParse(Console.ReadLine(), out int n))
                    {
                        Console.WriteLine("Ошибка: нужно целое число.");
                        return;
                    }
                    Console.WriteLine($"{n}! = {Factorial(n)}");
                    break;
            }

            System.Numerics.BigInteger Factorial(int n)
            {
                System.Numerics.BigInteger result = 1;
                for (int i = 2; i <= n; i++)
                    result *= i;
                return result;
            }
        }
    }
}