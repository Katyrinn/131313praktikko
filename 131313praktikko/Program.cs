using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _1313
{
    internal class Program
    {
        public class Employee
        {
            public string Name { get; set; }
            public string Dolgn { get; set; }
            public decimal Salary { get; set; }
            public DateTime Priem { get; set; }

            public Employee(string name, string dolgn, decimal salary, DateTime priem)
            {
                Name = name;
                Dolgn = dolgn;
                Salary = salary;
                Priem = priem;
            }

            public virtual void Work()
            {
                Console.WriteLine($"{Name} работает как {Dolgn}");
            }
        }

        // Менеджер
        public class Manager : Employee
        {
            public int TeamSize { get; set; }

            public Manager(string name, decimal salary, DateTime priem, int teamSize)
                : base(name, "Менеджер", salary, priem)
            {
                TeamSize = teamSize;
            }

            public void ConductMeeting()
            {
                Console.WriteLine($"Менеджер {Name} проводит собрание");
            }

            public override void Work()
            {
                Console.WriteLine($"{Name} управляет командой из {TeamSize} человек");
            }
        }

        // Разработчик
        public class Developer : Employee
        {
            public string ProgrammingLanguage { get; set; }

            public Developer(string name, decimal salary, DateTime priem, string language)
                : base(name, "Разработчик", salary, priem)
            {
                ProgrammingLanguage = language;
            }

            public void WriteCode()
            {
                Console.WriteLine($"Разработчик {Name} пишет код на {ProgrammingLanguage}");
            }

            public override void Work()
            {
                Console.WriteLine($"{Name} создает программу на {ProgrammingLanguage}");
            }
        }

        // Директор
        public class Director : Employee
        {
            public string Department { get; set; }

            public Director(string name, decimal salary, DateTime priem, string department)
                : base(name, "Директор", salary, priem)
            {
                Department = department;
            }

            public void ApproveBudget()
            {
                Console.WriteLine($"Директор {Name} утверждает бюджет отдела {Department}");
            }

            public override void Work()
            {
                Console.WriteLine($"{Name} руководит отделом {Department}");
            }
        }

        static void Main(string[] args)
        {
            // Создаем разных сотрудников
            Manager manager = new Manager("Анна", 50000, new DateTime(2020, 5, 15), 5);
            Developer developer = new Developer("Иван", 80000, new DateTime(2022, 3, 10), "C#");
            Director director = new Director("Петр", 120000, new DateTime(2018, 1, 20), "IT");

            // ПОЛИМОРФИЗМ: одна команда Work() - разные действия!
            Employee[] employees = { manager, developer, director };

            foreach (Employee emp in employees)
            {
                emp.Work(); // Каждый работает по-своему!
            }

            Console.WriteLine(); // Пустая строка для разделения

            // А также специфичные методы:
            manager.ConductMeeting();
            developer.WriteCode();
            director.ApproveBudget();

            Console.ReadLine(); // Чтобы консоль не закрывалась
        }
    }
}