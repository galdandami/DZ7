using System;
using System.Collections.Generic;

namespace Dz7
{
    class Employee
    {
        public string Name;
        public string Position;
        public List<Employee> Bosses;

        public Employee(string name, string position)
        {
            Name = name;
            Position = position;
            Bosses = new List<Employee>();
        }
    }

    class WorkTask
    {
        public int Number;
        public string Title;
        public string Description;
        public string Target;
        public Employee Assigner;

        public WorkTask(int number, string title, string description, string target, Employee assigner)
        {
            Number = number;
            Title = title;
            Description = description;
            Target = target;
            Assigner = assigner;
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Employee timur = new Employee("Тимур", "Генеральный директор");
            Employee rashid = new Employee("Рашид", "Финансовый директор");
            Employee ilham = new Employee("О Ильхам", "Директор по автоматизации");
            Employee lukas = new Employee("Лукас", "Главный бухгалтер");
            Employee arkady = new Employee("Оркадий", "Начальник инф систем");
            Employee volodya = new Employee("Володя", "Зам. начальника инф систем");
            Employee ilshat = new Employee("Ильшат", "Главный сектора системщиков");
            Employee ivanych = new Employee("Иваныч", "Зам. главного сектора системщиков");
            Employee ilya = new Employee("Илья", "Системщик");
            Employee vitya = new Employee("Витя", "Системщик");
            Employee zhenya = new Employee("Женя", "Системщик");
            Employee sergey = new Employee("Сергей", "Главный сектора разработчиков");
            Employee lyaysan = new Employee("Ляйсан", "Зам. главного сектора разработчиков");
            Employee marat = new Employee("Марат", "Разработчик");
            Employee dina = new Employee("Дина", "Разработчик");
            Employee ildar = new Employee("Ильдар", "Разработчик");
            Employee anton = new Employee("Антон", "Разработчик");

            rashid.Bosses.Add(timur);
            ilham.Bosses.Add(timur);
            lukas.Bosses.Add(rashid);
            arkady.Bosses.Add(ilham);
            volodya.Bosses.Add(ilham);
            ilshat.Bosses.Add(arkady);
            ilshat.Bosses.Add(volodya);
            ivanych.Bosses.Add(ilshat);
            ilya.Bosses.Add(ivanych);
            vitya.Bosses.Add(ivanych);
            zhenya.Bosses.Add(ivanych);
            sergey.Bosses.Add(arkady);
            sergey.Bosses.Add(volodya);
            lyaysan.Bosses.Add(sergey);
            marat.Bosses.Add(lyaysan);
            dina.Bosses.Add(lyaysan);
            ildar.Bosses.Add(lyaysan);
            anton.Bosses.Add(lyaysan);

            List<Employee> systems = new List<Employee>();
            systems.Add(ilya);
            systems.Add(vitya);
            systems.Add(zhenya);

            List<Employee> developers = new List<Employee>();
            developers.Add(marat);
            developers.Add(dina);
            developers.Add(ildar);
            developers.Add(anton);

            List<Employee> management = new List<Employee>();
            management.Add(arkady);
            management.Add(volodya);

            List<WorkTask> tasks = new List<WorkTask>();
            tasks.Add(new WorkTask(1, "Настройка сети", "Проверить и настроить локальную сеть офиса", "системщики", ivanych));
            tasks.Add(new WorkTask(2, "Ремонт сервера", "Заменить неисправный блок питания сервера", "системщики", ilshat));
            tasks.Add(new WorkTask(3, "Модуль отчётов", "Разработать модуль отчётов для бухгалтерии", "разработчики", lyaysan));
            tasks.Add(new WorkTask(4, "Исправление ошибки", "Устранить ошибку в программе расчёта зарплаты", "разработчики", sergey));
            tasks.Add(new WorkTask(5, "План работ", "Составить план работ отдела на неделю", "начальство", ilham));
            tasks.Add(new WorkTask(6, "Проверка отчёта", "Проверить отчёт по автоматизации", "начальство", timur));

            int systemsIndex = 0;
            int developersIndex = 0;
            int managementIndex = 0;

            Console.WriteLine("Действия пользователя: не требуются.");
            Console.WriteLine();

            foreach (WorkTask task in tasks)
            {
                Employee assignee;

                if (task.Target == "системщики")
                {
                    assignee = systems[systemsIndex % systems.Count];
                    systemsIndex++;
                }
                else if (task.Target == "разработчики")
                {
                    assignee = developers[developersIndex % developers.Count];
                    developersIndex++;
                }
                else
                {
                    assignee = management[managementIndex % management.Count];
                    managementIndex++;
                }

                Console.WriteLine("Задача №" + task.Number);
                Console.WriteLine("Описание: " + task.Description);
                Console.WriteLine("От " + task.Assigner.Name + " даётся задача «" + task.Title + "» " + assignee.Name + ".");

                bool takes = false;
                foreach (Employee boss in assignee.Bosses)
                {
                    if (boss == task.Assigner)
                    {
                        takes = true;
                    }
                }

                if (takes)
                {
                    Console.WriteLine(assignee.Name + " задачу берет.");
                }
                else
                {
                    Console.WriteLine(assignee.Name + " задачу не берет.");
                }

                Console.WriteLine();
            }
        }
    }
}
