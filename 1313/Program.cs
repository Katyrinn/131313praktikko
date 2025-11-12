using System;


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

        public class Manager : Employee
        {
            public int Team { get; set; }

            public Manager(string name, decimal salary, DateTime priem, int teamSize)
                : base(name, "Менеджер", salary, priem)
            {
                Team = teamSize;
            }

            public void sobr()
            {
                Console.WriteLine($"Менеджер {Name} проводит собрание");
            }

            public override void Work()
            {
                Console.WriteLine($"{Name} управляет командой из {Team} человек");
            }
        }

 
        public class Developer : Employee
        {
            public string Code { get; set; }

            public Developer(string name, decimal salary, DateTime priem, string language)
                : base(name, "Разработчик", salary, priem)
            {
                Code = language;
            }

            public void WriteCode()
            {
                Console.WriteLine($"Разработчик {Name} пишет код на {Code}");
            }

            public override void Work()
            {
                Console.WriteLine($"{Name} создает программу на {Code}");
            }
        }

       
        public class Director : Employee
        {
            public string Department { get; set; }

            public Director(string name, decimal salary, DateTime priem, string department)
                : base(name, "Директор", salary, priem)
            {
                Department = department;
            }

            public void dengi()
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
         
            Manager manager = new Manager("Анинана", 500000, new DateTime(1990, 5, 15), 5);
            Developer developer = new Developer("Ива", 180000, new DateTime(2024, 12, 10), "C++");
            Director director = new Director("Петроу", 1000, new DateTime(2008, 1, 1), "IT");

            Employee[] employees = { manager, developer, director };

            foreach (Employee emp in employees)
            {
                emp.Work(); 
            }

            Console.WriteLine(); 

         
            manager.sobr();
            developer.WriteCode();
            director.dengi();

            Console.ReadLine(); 
        }
    }
}