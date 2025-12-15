using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 8: Схема Горнера ===");
        
        Console.Write("Введите значение x: ");
        double x = double.Parse(Console.ReadLine());
        double resultHorner = CalculateHorner(x);
        
        Console.WriteLine($"\nВычисление для x = {x}:");
        Console.WriteLine("\nФормула для проверки:");
        Console.WriteLine("y = x^10 + 2x^9 + 3x^8 + 4x^7 + 5x^6 + 6x^5 + 7x^4 + 8x^3 + 9x^2 + 10x + 11");
        Console.WriteLine("\nТаблица значений:");
        Console.WriteLine("x\ty");
        Console.WriteLine("---------------");
        for (double testX = -2; testX <= 2; testX += 0.5)
        {
            double y = CalculateHorner(testX);
            Console.WriteLine($"{testX:F1}\t{y:F4}");
        }
    }
    
    static double CalculateHorner(double x)
    {
        double[] coefficients = {1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11};
        
        double result = coefficients[0]; 
        
        for (int i = 1; i < coefficients.Length; i++)
        {
            result = result * x + coefficients[i];
        }
        
        return result;
    }
    
    static double CalculateDirect(double x)
    {
        return Math.Pow(x, 10) + 2*Math.Pow(x, 9) + 3*Math.Pow(x, 8) + 4*Math.Pow(x, 7) + 
               5*Math.Pow(x, 6) + 6*Math.Pow(x, 5) + 7*Math.Pow(x, 4) + 8*Math.Pow(x, 3) + 
               9*Math.Pow(x, 2) + 10*x + 11;
    }
}