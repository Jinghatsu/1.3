using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 2: Вычисление n!! (двойной факториал) ===");
        Console.Write("Введите натуральное n: ");
        int n = int.Parse(Console.ReadLine());
        
        if (n <= 0)
        {
            Console.WriteLine("Ошибка: n должно быть натуральным числом!");
            return;
        }
        
        long result = 1;
        
        if (n % 2 == 0)
        {
            for (int i = 2; i <= n; i += 2)
            {
                result *= i;
            }
            Console.WriteLine($"n = {n} (четное)");
            Console.Write("n!! = ");
            for (int i = 2; i <= n; i += 2)
            {
                Console.Write(i);
                if (i < n - 1) Console.Write(" * ");
            }
        }
        else
        {
            for (int i = 1; i <= n; i += 2)
            {
                result *= i;
            }
            Console.WriteLine($"n = {n} (нечетное)");
            Console.Write("n!! = ");
            for (int i = 1; i <= n; i += 2)
            {
                Console.Write(i);
                if (i < n - 1) Console.Write(" * ");
            }
        }
        
        Console.WriteLine($" = {result}");
    }
}