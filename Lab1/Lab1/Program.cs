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

                case 2:
                    Console.Write("Введите n: ");
                    if (!int.TryParse(Console.ReadLine(), out int a) || a < 0)
                    {
                        Console.WriteLine("Ошибка: нужно целое число от 0.");
                        return;
                    }

                    System.Numerics.BigInteger[] m = fibo(a);
                    Console.WriteLine(string.Join(", ", m));
                    break;

                case 3:
                    Console.Write("Введите n: ");
                    if (!double.TryParse(Console.ReadLine(), out double b))
                    {
                        Console.WriteLine("Ошибка: нужно число.");
                        return;
                    }

                    try
                    {
                        Console.WriteLine($"A = {f(b)}");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"Ошибка: {ex.Message}");
                    }
                    break;
            }

            System.Numerics.BigInteger Factorial(int n)
            {
                System.Numerics.BigInteger result = 1;
                for (int i = 2; i <= n; i++)
                    result *= i;
                return result;
            }

            System.Numerics.BigInteger[] fibo(int n)
            {
                System.Numerics.BigInteger[] result = new System.Numerics.BigInteger[n];
                System.Numerics.BigInteger a = 0, b = 1, c;
                for (int i = 0; i < n; i++)
                {
                    result[i] = a;
                    c = a + b;
                    a = b;
                    b = c;
                }
                return result;
            }

            double f(double x)
            {
                if (x > -10 && x < -9) throw new ArgumentException("отрицательное число под корнем.");
                else if (x <= -10) throw new ArgumentException("логарифм не определен.");
                return (Math.Exp(x) - Math.Exp(-x)) / (x * x + 4) + Math.Sqrt(Math.Log(x + 10));
            }
        }
    }
}