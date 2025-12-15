using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Задание 6: Поиск счастливых билетов ===");
        
        List<string> luckyTickets = new List<string>();
        int count = 0;
        
        Console.WriteLine("Все шестизначные счастливые билеты:");
        
        for (int i = 0; i <= 999999; i++)
        {
            string ticket = i.ToString("D6"); 
            
            int sum1 = (ticket[0] - '0') + (ticket[1] - '0') + (ticket[2] - '0');
            int sum2 = (ticket[3] - '0') + (ticket[4] - '0') + (ticket[5] - '0');
            
            if (sum1 == sum2)
            {
                luckyTickets.Add(ticket);
                count++;

                if (count % 10 == 1 && count > 10)
                    Console.WriteLine();
                Console.Write(ticket + " ");
            }
        }
        
        Console.WriteLine($"\n\nВсего найдено счастливых билетов: {count}");

        Console.WriteLine("\nСтатистика по суммам:");
        int[] sumCount = new int[28];
        
        foreach (string ticket in luckyTickets)
        {
            int sum1 = (ticket[0] - '0') + (ticket[1] - '0') + (ticket[2] - '0');
            sumCount[sum1]++;
        }
        
        for (int i = 0; i <= 27; i++)
        {
            if (sumCount[i] > 0)
            {
                Console.WriteLine($"Сумма {i}: {sumCount[i]} билетов");
            }
        }
    }
}