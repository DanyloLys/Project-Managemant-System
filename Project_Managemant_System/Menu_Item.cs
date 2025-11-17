using System;
using System.Collections.Generic;
using System.Threading;

namespace Project_Managemant_Systeam
{
    internal class Menu_Item
    {
        public List<(string Name, decimal Price)> items = new List<(string, decimal)>(); // тепер пустий список

        public void ShowMenu(Order_List orders)
        {
            if (items.Count == 0)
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

                for (int i = 0; i < items.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {items[i].Name} — {items[i].Price} грн");
                }

                Console.WriteLine("\nВведіть номер позиції або 0 для виходу:");
                Console.Write("👉 Ваш вибір: ");
                string choice = Console.ReadLine();

                if (choice == "0")
                    break;

                if (int.TryParse(choice, out int index) && index > 0 && index <= items.Count)
                {
                    var selected = items[index - 1];
                    Console.Write($"Додати '{selected.Name}' у замовлення? (+/-): ");
                    string confirm = Console.ReadLine();

                    if (confirm == "+")
                    {
                        orders.AddOrder(selected.Name, selected.Price);
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine($"✅ '{selected.Name}' додано до замовлення!");
                        Console.ResetColor();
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
        public void ManageMenu()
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
                        AddItem();
                        break;
                    case "2":
                        EditItem();
                        break;
                    case "3":
                        RemoveItem();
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

        private void AddItem()
        {
            Console.Write("Введіть назву позиції: ");
            string name = Console.ReadLine();
            Console.Write("Введіть ціну: ");
            if (decimal.TryParse(Console.ReadLine(), out decimal price))
            {
                items.Add((name, price));
                Console.WriteLine("✅ Позицію додано!");
            }
            else
                Console.WriteLine("❌ Невірна ціна!");
            Pause();
        }

        private void EditItem()
        {
            ShowAllItems();
            if (items.Count == 0) { Pause(); return; }

            Console.Write("Введіть номер позиції для редагування: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= items.Count)
            {
                Console.Write("Нова назва: ");
                string name = Console.ReadLine();
                Console.Write("Нова ціна: ");
                if (decimal.TryParse(Console.ReadLine(), out decimal price))
                {
                    items[index - 1] = (name, price);
                    Console.WriteLine("✅ Позицію оновлено!");
                }
            }
            Pause();
        }

        private void RemoveItem()
        {
            ShowAllItems();
            if (items.Count == 0) { Pause(); return; }

            Console.Write("Введіть номер позиції для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= items.Count)
            {
                items.RemoveAt(index - 1);
                Console.WriteLine("🗑️ Позицію видалено!");
            }
            Pause();
        }

        private void ShowAllItems()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("📋 ПОТОЧНЕ МЕНЮ:");
            Console.ResetColor();

            if (items.Count == 0)
            {
                Console.WriteLine("Меню порожнє!");
                return;
            }

            for (int i = 0; i < items.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {items[i].Name} — {items[i].Price} грн");
            }
            Console.WriteLine();
        }

        private void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}
