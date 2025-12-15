using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 7: N-е число Фибоначчи ===");
        
        Console.Write("Введите номер числа Фибоначчи (n >= 1): ");
        int n = int.Parse(Console.ReadLine());
        
        if (n <= 0)
        {
            Console.WriteLine("Ошибка: n должно быть натуральным числом!");
            return;
        }

        long fib1 = GetFibonacciIterative(n);
        
        Console.WriteLine($"\nПоследовательность Фибоначчи до {n}-го числа:");
        for (int i = 1; i <= n; i++)
        {
            Console.Write($"{GetFibonacciIterative(i)} ");
        }
        Console.WriteLine();
    }
    
    static long GetFibonacciIterative(int n)
    {
        if (n <= 2) return 1;
        
        long a = 1, b = 1, c = 0;
        
        for (int i = 3; i <= n; i++)
        {
            c = a + b;
            a = b;
            b = c;
        }
        
        return c;
    }
    
    static long GetFibonacciRecursive(int n)
    {
        if (n <= 2) return 1;
        return GetFibonacciRecursive(n - 1) + GetFibonacciRecursive(n - 2);
    }
    
    static double GetFibonacciBinet(int n)
    {
        double sqrt5 = Math.Sqrt(5);
        double phi = (1 + sqrt5) / 2;
        double psi = (1 - sqrt5) / 2;
        
        return (Math.Pow(phi, n) - Math.Pow(psi, n)) / sqrt5;
    }
}