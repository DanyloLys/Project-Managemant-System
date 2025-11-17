using System;
using System.Collections.Generic;
using System.Threading;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    internal class MenuManager // Раніше: Menu_Item
    {
        public static void ShowMenu(Menu menu, Receipt currentReceipt)
        {
            if (menu.items.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("⚠️ Меню порожнє!");
                Console.ResetColor();
                Pause();
                return;
            }

            bool continueOrdering = true;
            while (continueOrdering)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("📋 МЕНЮ:");
                Console.ResetColor();

                for (int i = 0; i < menu.items.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {menu.items[i]}");
                }

                Console.WriteLine("\nВведіть номер позиції або 0 для виходу:");
                Console.Write("👉 Ваш вибір: ");
                string choice = Console.ReadLine();

                if (choice == "0")
                    break;

                if (int.TryParse(choice, out int index) && index > 0 && index <= menu.items.Count)
                {
                    var selected = menu.items[index - 1];
                    Console.Write($"Скільки '{selected.Name}' додати?: ");
                    if (int.TryParse(Console.ReadLine(), out int quantity) && quantity > 0)
                    {
                        ReceiptService.AddOrder(new Order(selected, quantity), currentReceipt);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"✅ '{selected.Name}' ×{quantity} додано до замовлення!");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine("❌ Невірна кількість!");
                    }
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("❌ Невірний вибір!");
                    Console.ResetColor();
                }

                Console.Write("\nХочете обрати ще щось? (+/-): ");
                string again = Console.ReadLine();
                if (again != "+")
                    continueOrdering = false;
            }
        }

        //Управління меню
        public static void ManageMenu(Menu menu)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("⚙️ УПРАВЛІННЯ МЕНЮ:");
                Console.ResetColor();
                Console.WriteLine("1. Додати позицію");
                Console.WriteLine("2. Редагувати позицію");
                Console.WriteLine("3. Видалити позицію");
                Console.WriteLine("0. Назад");

                Console.Write("\n👉 Ваш вибір: ");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        AddItem(menu);
                        break;
                    case "2":
                        EditItem(menu);
                        break;
                    case "3":
                        RemoveItem(menu);
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("❌ Невірний вибір!");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }

        private static void AddItem(Menu menu)
        {
            Console.Write("Введіть назву позиції: ");
            string name = Console.ReadLine();
            Console.Write("Введіть ціну: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                menu.items.Add(new MenuItem(name, price));
                Console.WriteLine("✅ Позицію додано!");
            }
            else
                Console.WriteLine("❌ Невірна ціна!");
            Pause();
        }

        private static void EditItem(Menu menu)
        {
            ShowAllItems(menu);
            if (menu.items.Count == 0) { Pause(); return; }

            Console.Write("Введіть номер позиції для редагування: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= menu.items.Count)
            {
                Console.Write("Нова назва: ");
                string name = Console.ReadLine();
                Console.Write("Нова ціна: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal price))
                {
                    menu.items[index - 1] = new MenuItem(name, price);
                    Console.WriteLine("✅ Позицію оновлено!");
                }
            }
            Pause();
        }

        private static void RemoveItem(Menu menu)
        {
            ShowAllItems(menu);
            if (menu.items.Count == 0) { Pause(); return; }

            Console.Write("Введіть номер позиції для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= menu.items.Count)
            {
                menu.items.RemoveAt(index - 1);
                Console.WriteLine("🗑️ Позицію видалено!");
            }
            Pause();
        }

        private static void ShowAllItems(Menu menu)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("📋 ПОТОЧНЕ МЕНЮ:");
            Console.ResetColor();

            if (menu.items.Count == 0)
            {
                Console.WriteLine("Меню порожнє!");
                return;
            }

            for (int i = 0; i < menu.items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {menu.items[i]}");
            }
            Console.WriteLine();
        }

        private static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}
