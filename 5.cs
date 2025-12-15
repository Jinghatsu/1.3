using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 5: Вычисление x^n ===");
        
        Console.Write("Введите основание (x): ");
        double x = double.Parse(Console.ReadLine());
        
        Console.Write("Введите степень (n): ");
        int n = int.Parse(Console.ReadLine());
        
        if (n < 0)
        {
            Console.WriteLine("Ошибка: степень должна быть неотрицательной!");
            return;
        }

        double result1 = Math.Pow(x, n);
        
        Console.WriteLine($"Результат({x}, {n}) = {result1}");
        
    }
    
    static double FastPower(double x, int n)
    {
        if (n == 0) return 1;
        if (n == 1) return x;
        
        double half = FastPower(x, n / 2);
        if (n % 2 == 0)
        {
            return half * half;
        }
        else
        {
            return half * half * x;
        }
    }
}