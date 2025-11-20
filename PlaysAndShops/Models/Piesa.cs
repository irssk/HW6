using System;

namespace PlaysAndShops.Models
{
    public class Piesa : IDisposable
    {
        public string Name { get; set; }
        public string Author { get; set; }
        public string Genre { get; set; }
        public int Year { get; set; }

        private bool _disposed = false;

        public Piesa(string name, string author, string genre, int year)
        {
            Name = name;
            Author = author;
            Genre = genre;
            Year = year;

            Console.WriteLine("Створено об'єкт Piesa");
        }

        public void PrintInfo()
        {
            Console.WriteLine($"П'єса: {Name}, Автор: {Author}, Жанр: {Genre}, Рік: {Year}");
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                Console.WriteLine("Виклик Dispose() для Piesa");
                _disposed = true;
                GC.SuppressFinalize(this);
            }
        }

        ~Piesa()
        {
            Console.WriteLine("Викликано деструктор Piesa");
        }
    }
}
