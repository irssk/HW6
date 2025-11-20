using PlaysAndShops.Models;
using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== Тестування Piesa ===");
        using (var p = new Piesa("Ревізор", "Микола Гоголь", "Комедія", 1836))
        {
            p.PrintInfo();
        }

        Console.WriteLine("\n=== Тестування Shop ===");
        using (var m = new Shop("Zara", "пр-т Свободи 45", ShopType.Footwear))
        {
            m.PrintInfo();
        }

        Console.WriteLine("\nКінець всіх тестів.");
    }
}
