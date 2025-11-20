using System;

namespace PlaysAndShops.Models
{
    public class Shop : IDisposable
    {
        public string Name { get; set; }
        public string Address { get; set; }
        public ShopType Type { get; set; }

        private bool _disposed = false;

        public Shop(string name, string address, ShopType type)
        {
            Name = name;
            Address = address;
            Type = type;

            Console.WriteLine("Створено об'єкт Shop");
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Магазин: {Name}, Адреса: {Address}, Тип: {Type}");
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                Console.WriteLine("Виклик Dispose() для Shop");
                _disposed = true;
                GC.SuppressFinalize(this);
            }
        }

        ~Shop()
        {
            Console.WriteLine("Викликано деструктор Shop");
        }
    }
}
