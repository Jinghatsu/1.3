using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 4: Поиск дружественных чисел ===");
        
        Console.Write("Введите начало отрезка (a): ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите конец отрезка (b): ");
        int b = int.Parse(Console.ReadLine());
        
        if (a > b)
        {
            Console.WriteLine("Ошибка: a должно быть меньше или равно b!");
            return;
        }
        
        Console.WriteLine($"\nПары дружественных чисел в отрезке [{a}, {b}]:");
        List<string> friendlyPairs = new List<string>();
        
        for (int i = a; i <= b; i++)
        {
            for (int j = i + 1; j <= b; j++)
            {
                if (AreFriendlyNumbers(i, j))
                {
                    friendlyPairs.Add($"({i}, {j})");
                }
            }
        }
        
        if (friendlyPairs.Count == 0)
        {
            Console.WriteLine("Дружественных чисел не найдено.");
        }
        else
        {
            foreach (string pair in friendlyPairs)
            {
                Console.WriteLine(pair);
            }
            
            Console.WriteLine("\nПроверка дружественных чисел:");
            foreach (string pair in friendlyPairs)
            {
                string[] numbers = pair.Trim('(', ')').Split(',');
                int num1 = int.Parse(numbers[0].Trim());
                int num2 = int.Parse(numbers[1].Trim());
                
                Console.WriteLine($"{num1}: сумма делителей = {SumOfDivisors(num1)} = {num2}");
                Console.WriteLine($"{num2}: сумма делителей = {SumOfDivisors(num2)} = {num1}");
                Console.WriteLine();
            }
        }
    }
    
    static bool AreFriendlyNumbers(int a, int b)
    {
        return SumOfDivisors(a) == b && SumOfDivisors(b) == a;
    }
    
    static int SumOfDivisors(int n)
    {
        if (n <= 1) return 0;
        
        int sum = 1;
        
        for (int i = 2; i * i <= n; i++)
        {
            if (n % i == 0)
            {
                sum += i;
                if (i != n / i) 
                {
                    sum += n / i;
                }
            }
        }
        
        return sum;
    }
}