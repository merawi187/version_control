using System;

namespace SimpleSummator
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Программа запущена.");
            int num1 = 10;
            int num2 = 5;
            int result = Summator(num1, num2);
            Console.WriteLine($"Результат сложения {num1} и {num2} равен {result}");
        }

        public static int Summator(int a, int b)
        {
            return a + b;
        }
    }
}