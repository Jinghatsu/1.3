using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 3: Поиск чисел Армстронга ===");
        
        Console.Write("Введите начало отрезка (a): ");
        int a = int.Parse(Console.ReadLine());
        Console.Write("Введите конец отрезка (b): ");
        int b = int.Parse(Console.ReadLine());
        
        if (a > b)
        {
            Console.WriteLine("Ошибка: a должно быть меньше или равно b!");
            return;
        }
        
        Console.WriteLine($"\nЧисла Армстронга в отрезке [{a}, {b}]:");
        List<int> armstrongNumbers = new List<int>();
        
        for (int num = a; num <= b; num++)
        {
            if (IsArmstrongNumber(num))
            {
                armstrongNumbers.Add(num);
            }
        }
        
        if (armstrongNumbers.Count == 0)
        {
            Console.WriteLine("Чисел Армстронга не найдено.");
        }
        else
        {
            foreach (int num in armstrongNumbers)
            {
                Console.Write($"{num} ");
            }
            Console.WriteLine();

            Console.WriteLine("\nПроверка чисел Армстронга:");
            foreach (int num in armstrongNumbers)
            {
                Console.WriteLine($"{num}: {GetArmstrongExplanation(num)}");
            }
        }
    }
    
    static bool IsArmstrongNumber(int n)
    {
        if (n < 0) return false;
        
        string digits = n.ToString();
        int power = digits.Length;
        long sum = 0;
        
        foreach (char digitChar in digits)
        {
            int digit = digitChar - '0';
            sum += (long)Math.Pow(digit, power);
        }
        
        return sum == n;
    }
    
    static string GetArmstrongExplanation(int n)
    {
        string digits = n.ToString();
        int power = digits.Length;
        string explanation = $"{n} = ";
        
        for (int i = 0; i < digits.Length; i++)
        {
            int digit = digits[i] - '0';
            explanation += $"{digit}^{power}";
            if (i < digits.Length - 1) explanation += " + ";
        }
        
        return explanation;
    }
}