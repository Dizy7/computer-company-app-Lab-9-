using System;
using System.Collections.Generic;

namespace ComputerCompanyApp
{
    // Класс, описывающий комплектующее на складе
    class Component
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Category { get; set; }
        public decimal Price { get; set; }
        public int Quantity { get; set; }

        public override string ToString()
        {
            return $"[{Id}] {Category}: {Name} — {Price} руб. (Остаток: {Quantity} шт.)";
        }
    }

    class Program
    {
        // Список для хранения товаров в памяти
        static List<Component> inventory = new List<Component>();
        static int nextId = 1;

        static void Main(string[] args)
        {
            // Добавляем тестовые данные при запуске
            SeedData();

            bool isRunning = true;
            while (isRunning)
            {
                Console.WriteLine("\n=== УЧЕТ КОМПЛЕКТУЮЩИХ: КОМПЬЮТЕРНАЯ КОМПАНИЯ ===");
                Console.WriteLine("1. Показать все товары на складе");
                Console.WriteLine("2. Добавить новый товар");
                Console.WriteLine("3. Рассчитать общую стоимость склада");
                Console.WriteLine("0. Выход");
                Console.Write("Выберите действие: ");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ShowInventory();
                        break;
                    case "2":
                        AddComponent();
                        break;
                    case "3":
                        CalculateTotalValue();
                        break;
                    case "0":
                        isRunning = false;
                        break;
                    default:
                        Console.WriteLine("Ошибка: выберите пункт от 0 до 3.");
                        break;
                }
            }
        }

        // Заполнение склада начальными позициями
        static void SeedData()
        {
            inventory.Add(new Component { Id = nextId++, Name = "Intel Core i5-13400F", Category = "Процессор", Price = 18500, Quantity = 5 });
            inventory.Add(new Component { Id = nextId++, Name = "NVIDIA RTX 4060", Category = "Видеокарта", Price = 34000, Quantity = 3 });
            inventory.Add(new Component { Id = nextId++, Name = "Kingston Fury 16GB", Category = "Оперативная память", Price = 4500, Quantity = 12 });
        }

        // Вывод списка всех комплектующих
        static void ShowInventory()
        {
            Console.WriteLine("\n--- Список товаров ---");
            if (inventory.Count == 0)
            {
                Console.WriteLine("Склад пуст.");
                return;
            }

            foreach (var item in inventory)
            {
                Console.WriteLine(item);
            }
        }

        // Добавление новой позиции с проверкой корректности ввода
        static void AddComponent()
        {
            try
            {
                Console.Write("Введите название комплектующего: ");
                string name = Console.ReadLine();

                Console.Write("Введите категорию (Процессор, ОЗУ и т.д.): ");
                string category = Console.ReadLine();

                Console.Write("Введите цену (руб.): ");
                decimal price = decimal.Parse(Console.ReadLine());

                Console.Write("Введите количество (шт.): ");
                int quantity = int.Parse(Console.ReadLine());

                if (price < 0 || quantity < 0)
                {
                    Console.WriteLine("Ошибка: цена и количество не могут быть отрицательными.");
                    return;
                }

                inventory.Add(new Component
                {
                    Id = nextId++,
                    Name = name,
                    Category = category,
                    Price = price,
                    Quantity = quantity
                });

                Console.WriteLine("Товар успешно добавлен!");
            }
            catch (FormatException)
            {
                Console.WriteLine("Ошибка ввода: цена и количество должны быть числами.");
            }
        }

        // Подсчет общей стоимости всех товаров
        static void CalculateTotalValue()
        {
            decimal total = 0;
            foreach (var item in inventory)
            {
                total += item.Price * item.Quantity;
            }
            Console.WriteLine($"\nОбщая стоимость товаров на складе: {total} руб.");
        }
    }
}
