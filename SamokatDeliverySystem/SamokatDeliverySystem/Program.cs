using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using CsvHelper;
using CsvHelper.Configuration;
using SamokatDeliverySystem;

class Program
{
    static void Main(string[] args)
    {
        // Пути к CSV-файлам (в папке Data)
        string dataPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Data");
        string restaurantsFile = Path.Combine(dataPath, "restaurants.csv");
        string menuFile = Path.Combine(dataPath, "menu.csv");

        // Загружаем данные из CSV
        var restaurants = LoadRestaurants(restaurantsFile);
        var menuItems = LoadMenuItems(menuFile);
        var order = new Order(); // Корзина

        while (true)
        {
            Console.WriteLine("\n--- Система доставки Самокат ---");
            Console.WriteLine("1. Просмотр меню");
            Console.WriteLine("2. Фильтрация по кухне");
            Console.WriteLine("3. Просмотр корзины");
            Console.WriteLine("4. Оформить заказ");
            Console.WriteLine("5. Выход");
            Console.Write("Ваш выбор: ");

            string choice = Console.ReadLine();
            switch (choice)
            {
                case "1":
                    ShowMenu(restaurants, menuItems, order);
                    break;
                case "2":
                    FilterByCuisine(restaurants, menuItems, order);
                    break;
                case "3":
                    ShowCart(order);
                    break;
                case "4":
                    Checkout(order);
                    break;
                case "5":
                    return;
                default:
                    Console.WriteLine("Неверный выбор. Попробуйте снова.");
                    break;
            }
        }
    }

    // Загрузка ресторанов из CSV
    static List<Restaurant> LoadRestaurants(string filePath)
    {
        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture));
        return csv.GetRecords<Restaurant>().ToList();
    }

    // Загрузка меню из CSV
    static List<MenuItem> LoadMenuItems(string filePath)
    {
        using var reader = new StreamReader(filePath);
        using var csv = new CsvReader(reader, new CsvConfiguration(System.Globalization.CultureInfo.InvariantCulture));
        return csv.GetRecords<MenuItem>().ToList();
    }

    // Функция 1: Просмотр меню (и добавление в корзину)
    static void ShowMenu(List<Restaurant> restaurants, List<MenuItem> menuItems, Order order)
    {
        foreach (var r in restaurants)
        {
            Console.WriteLine($"Ресторан: {r.Name} (Кухня: {r.Cuisine})");
            var items = menuItems.Where(m => m.RestaurantId == r.Id);
            foreach (var item in items)
            {
                Console.WriteLine($"  {item.Id}. {item.Name} - {item.Price} руб.");
            }
        }

        Console.Write("Введите ID блюда для добавления в корзину (или 0 для выхода): ");
        if (int.TryParse(Console.ReadLine(), out int itemId))
        {
            var item = menuItems.FirstOrDefault(m => m.Id == itemId);
            if (item != null)
            {
                order.Items.Add(item);
                Console.WriteLine($"Добавлено: {item.Name}");
            }
            else if (itemId != 0)
            {
                Console.WriteLine("Такое блюдо не найдено.");
            }
        }
    }

    // Функция 2: Фильтрация по кухне
    static void FilterByCuisine(List<Restaurant> restaurants, List<MenuItem> menuItems, Order order)
    {
        Console.Write("Введите кухню (Итальянская/Японская): ");
        string cuisine = Console.ReadLine();

        var filtered = restaurants.Where(r => r.Cuisine.Equals(cuisine, StringComparison.OrdinalIgnoreCase));
        ShowMenu(filtered.ToList(), menuItems, order);
    }

    // Функция 3: Просмотр корзины
    static void ShowCart(Order order)
    {
        if (order.Items.Count == 0)
            Console.WriteLine("Корзина пуста.");
        else
        {
            Console.WriteLine("Ваша корзина:");
            foreach (var item in order.Items)
            {
                Console.WriteLine($"  {item.Name} - {item.Price} руб.");
            }
            Console.WriteLine($"Итого: {order.TotalPrice} руб.");
        }
    }
    

    // Функция 4: Оформление заказа (доставка на самокате)
    static void Checkout(Order order)
    {
        if (order.Items.Count == 0)
        {
            Console.WriteLine("Корзина пуста. Добавьте товары.");
            return;
        }

        Random rnd = new Random();  // Создаем объект для генерации случайных чисел
        int deliveryTime = rnd.Next(5, 31);  // Next(5, 31) генерирует число от 5 до 30 (верхняя граница не включена, но +1 делает 31 эквивалентно 30)

        Console.WriteLine($"Заказ оформлен! Сумма: {order.TotalPrice} руб.");
        Console.WriteLine($"Доставка на самокате будет через {deliveryTime} минут.");
        // Очистка корзины после оформления (опционально, добавлено для логики)
        order.Items.Clear();
    }
    

}
