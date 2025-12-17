using SimpleClassLibrary;
using System;
using System.Collections.Generic;


class Program
{
    static void Main()
    {
        while (true)
        {
            Console.Clear();
            Console.WriteLine("=== ЛАБОРАТОРНА РОБОТА: КОЛЕКЦІЇ C# ===");
            Console.WriteLine("1 – Демонстрація Queue");
            Console.WriteLine("2 – Демонстрація Dictionary (Airplane)");
            Console.WriteLine("0 – Вихід");
            Console.Write("Ваш вибір: ");

            string choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    DemoQueue();
                    break;

                case "2":
                    DemoDictionary();
                    break;

                case "0":
                    return;

                default:
                    Console.WriteLine("Невірний вибір.");
                    break;
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }

    // ЗАВДАННЯ 1 – Queue
    static void DemoQueue()
    {
        Console.Clear();
        Console.WriteLine("=== Queue<string> ===");

        Queue<string> qStr = new Queue<string>();
        qStr.Enqueue("Kyiv");
        qStr.Enqueue("Lviv");
        qStr.Enqueue("Odessa");

        Console.WriteLine("Кількість: " + qStr.Count);
        Console.WriteLine("Містить 'Lviv': " + qStr.Contains("Lviv"));
        Console.WriteLine("Вилучено: " + qStr.Dequeue());
        Console.WriteLine("Кількість після Dequeue: " + qStr.Count);

        qStr.Clear();
        Console.WriteLine("Після Clear(): " + qStr.Count);

        Console.WriteLine("\n=== Queue<double> ===");

        Queue<double> qDouble = new Queue<double>();
        qDouble.Enqueue(12.5);
        qDouble.Enqueue(7.3);
        qDouble.Enqueue(100.1);

        Console.WriteLine("Кількість: " + qDouble.Count);
        Console.WriteLine("Вилучено: " + qDouble.Dequeue());
        Console.WriteLine("Кількість після Dequeue: " + qDouble.Count);

        Console.WriteLine("\n=== Queue<int> ===");

        Queue<int> qInt = new Queue<int>();
        qInt.Enqueue(10);
        qInt.Enqueue(20);
        qInt.Enqueue(30);

        Console.WriteLine("Кількість: " + qInt.Count);
        Console.WriteLine("Містить 20: " + qInt.Contains(20));

        qInt.Clear();
        Console.WriteLine("Після Clear(): " + qInt.Count);
    }

    // ЗАВДАННЯ 2 – Dictionary
    static void DemoDictionary()
    {
        Console.Clear();
        Console.WriteLine("=== Dictionary<string, Airplane> ===");

        Dictionary<string, Airplane> flights = new Dictionary<string, Airplane>();

        Airplane a1 = new Airplane(
            "Kyiv", "Paris",
            new Date(2025, 5, 10, 8, 30),
            new Date(2025, 5, 10, 11, 0),
            2000
        );

        Airplane a2 = new Airplane(
            "Lviv", "Berlin",
            new Date(2025, 6, 1, 9, 0),
            new Date(2025, 6, 1, 10, 30),
            900
        );

        flights.Add("PS101", a1);
        flights.Add("LH202", a2);

        Console.WriteLine("Кількість рейсів: " + flights.Count);

        if (flights.ContainsKey("PS101"))
        {
            Console.WriteLine("\nРейс PS101 знайдено:");
            Console.WriteLine(flights["PS101"]);
        }

        flights.Remove("LH202");
        Console.WriteLine("\nПісля Remove(): " + flights.Count);

        flights.Clear();
        Console.WriteLine("Після Clear(): " + flights.Count);
    }
}
