using System;

namespace _1313
{
    class Program
    {
        class LibraryItem
        {
            public string Title;
            public string Author;
            public int Year;
            public bool IsAvailable;

            public LibraryItem(string title, string author, int year)
            {
                Title = title;
                Author = author;
                Year = year;
                IsAvailable = true;
            }

            public virtual void DisplayInfo()
            {
                Console.WriteLine($"Название: {Title}");
            }
        }

        class Book : LibraryItem
        {
            public int PageCount;
            public string ISBN;

            public Book(string title, string author, int year, int pageCount, string isbn)
                : base(title, author, year)
            {
                PageCount = pageCount;
                ISBN = isbn;
            }

            public override void DisplayInfo()
            {
                Console.WriteLine($"Книга: {Title}, Страниц: {PageCount}");
            }
        }

        class Magazine : LibraryItem
        {
            public int IssueNumber;
            public string F;

            public Magazine(string title, string author, int year, int issueNumber, string frequency)
                : base(title, author, year)
            {
                IssueNumber = issueNumber;
                F = frequency;
            }

            public override void DisplayInfo()
            {
                Console.WriteLine($"Журнал: {Title}, Номер: {IssueNumber}");
            }
        }

        class DVD : LibraryItem
        {
            public int Duration;
            public string Rating;

            public DVD(string title, string author, int year, int duration, string rating)
                : base(title, author, year)
            {
                Duration = duration;
                Rating = rating;
            }

            public override void DisplayInfo()
            {
                Console.WriteLine($"DVD: {Title}, Длительность: {Duration} мин");
            }
        }

        static void Main(string[] args)
        {
            LibraryItem[] items = {
                new Book("Война и мир", "Толстой", 1869, 1225, "978-5-9"),
                new Magazine("Forbes", "Редакция", 2024, 3, "Ежемесячно"),
                new DVD("Ыколок", "Авколок", 2014, 69, "PG-17")
            };

            foreach (LibraryItem item in items)
            {
                item.DisplayInfo();
            }

            Console.ReadLine();
        }
    }
}