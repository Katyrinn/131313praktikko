using System;

namespace _1313
{
    class Program
    {
        class Course
        {
            public string Name;
            public string Info;
            public string Teacher;
            public decimal Cost;

            public Course(string name, string info, string teacher, decimal cost)
            {
                Name = name;
                Info = info;
                Teacher = teacher;
                Cost = cost;
            }

            public virtual void Start()
            {
                Console.WriteLine($"Начали курс: {Name}");
            }
        }

        class VideoCourse : Course
        {
            public int Videos;
            public int Minutes;

            public VideoCourse(string name, string info, string teacher, decimal cost,
                             int videos, int minutes)
                : base(name, info, teacher, cost)
            {
                Videos = videos;
                Minutes = minutes;
            }

            public override void Start()
            {
                Console.WriteLine($"Видеокурс: {Name}, {Videos} видео");
            }
        }

        class TextCourse : Course
        {
            public int Parts;
            public int Pages;

            public TextCourse(string name, string info, string teacher, decimal cost,
                            int parts, int pages)
                : base(name, info, teacher, cost)
            {
                Parts = parts;
                Pages = pages;
            }

            public override void Start()
            {
                Console.WriteLine($"Книга: {Name}, {Parts} частей");
            }
        }

        class InteractiveCourse : Course
        {
            public int Tasks;
            public bool Check;

            public InteractiveCourse(string name, string info, string teacher, decimal cost,
                                   int tasks, bool check)
                : base(name, info, teacher, cost)
            {
                Tasks = tasks;
                Check = check;
            }

            public override void Start()
            {
                Console.WriteLine($"Практика: {Name}, {Tasks} заданий");
            }
        }

        static void Main(string[] args)
        {
            Course[] courses = {
                    new VideoCourse("C# для профи", "Основы программирования", "Кокос", 5000, 45, 666),
        new TextCourse("Арабский язык", "Грамматика и лексика", "Аноно", 3000, 20, 350),
        new InteractiveCourse("С++", "ООП", "Федро", 7000, 80, true)
            };

            foreach (Course course in courses)
            {
                course.Start();
            }

            Console.ReadLine();
        }
    }
}
