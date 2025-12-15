using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 1: Вычисление суммы ряда ===");
        Console.Write("Введите натуральное n: ");
        int n = int.Parse(Console.ReadLine());
        
        if (n <= 0)
        {
            Console.WriteLine("Ошибка: n должно быть натуральным числом!");
            return;
        }
        
        long sum = 0;
        
        for (int i = 1; i <= n; i++)
        {
            long product = 1;
            for (int j = i; j <= 2 * i; j++)
            {
                product *= j;
            }
            sum += product;
        }
        
        Console.WriteLine($"Результат: {sum}");
        
        Console.WriteLine("\nДетали вычислений:");
        for (int i = 1; i <= n; i++)
        {
            Console.Write($"{i}*({i+1})");
            for (int j = i+2; j <= 2*i; j++)
            {
                Console.Write($"*{j}");
            }
            Console.WriteLine();
        }
    }
}