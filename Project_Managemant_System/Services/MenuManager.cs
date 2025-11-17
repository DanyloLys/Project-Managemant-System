using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Xml.Linq;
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

                List<MenuItem> priorityItems = new List<MenuItem>(); ;

                foreach (MenuItem item in menu.items)
                {
                    if (item.IsPriority && !item.IsBlocked)
                        priorityItems.Add(item);
                }

                foreach (MenuItem item in menu.items)
                {
                    if (!item.IsPriority && !item.IsBlocked)
                        priorityItems.Add(item);
                }

                for (int i = 0; i < priorityItems.Count; i++)
                {
                    var item = priorityItems[i];

                    string tags = "↪  🏷️ ";
                    if (item.Tags != null)
                    {
                        foreach (Tag tag in item.Tags)
                        {
                            tags += tag.ToString() + " ";
                        }
                    }

                    if (priorityItems[i].IsPriority)
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine($"{i + 1}. ⭐ {priorityItems[i]}" +
                            $"{(tags == "↪  🏷️ " ? "" : $"\n{tags}")}");
                        Console.ResetColor();
                    }
                    else
                    {
                        Console.WriteLine($"{i + 1}. {priorityItems[i]}" +
                            $"{(tags == "↪  🏷️ " ? "" : $"\n{tags}")}");
                    }
                        
                }

                Console.WriteLine("\nВведіть номер позиції або 0 для виходу:");
                Console.Write("👉 Ваш вибір: ");
                string choice = Console.ReadLine();

                if (choice == "0")
                    break;

                if (int.TryParse(choice, out int index) && index > 0 && index <= priorityItems.Count)
                {
                    var selected = priorityItems[index - 1];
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
                Console.WriteLine("4. Змінити статус позиції");
                Console.WriteLine("5. Тодати тег для позиції");
                Console.WriteLine("6. Видалити тег з позиції");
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
                    case "4":
                        ChangeStatus(menu);
                        break;
                    case "5":
                        AddTagToItem(menu);
                        break;
                    case "6":
                        DeleteTagFromItem(menu);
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
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("➕ ДОДАВАННЯ ПОЗИЦІЇ\n");
            Console.ResetColor();

            Console.Write("Назва: ");
            string name = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("❌ Назва не може бути порожньою!");
                Pause();
                return;
            }

            if (menu.items.Exists(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("❌ Позиція з такою назвою вже існує!");
                Pause();
                return;
            }

            Console.Write("Ціна (грн): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
            {
                Console.WriteLine("❌ Невірна ціна!");
                Pause();
                return;
            }

            Console.Write("Собівартість (грн): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal costPrice) || costPrice < 0)
            {
                Console.WriteLine("❌ Невірна собівартість!");
                Pause();
                return;
            }

            menu.items.Add(new MenuItem(name, price, costPrice));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ Позицію '{name}' успішно додано!");
            Console.ResetColor();
            Pause();
        }

        private static void EditItem(Menu menu)
        {
            ShowAllItems(menu);
            if (menu.items.Count == 0) { Pause(); return; }

            Console.Write("Введіть номер позиції для редагування: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index <= 0 || index > menu.items.Count)
            {
                Console.WriteLine("❌ Невірний номер!");
                Pause();
                return;
            }

            var item = menu.items[index - 1];
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"✏️ РЕДАГУВАННЯ: {item.Name}\n");
            Console.ResetColor();
            
            Console.WriteLine("1. Назва" +
                "\n2. Ціна" +
                "\n3. Собівартість" +
                "\n0. Назад");
            Console.Write("\n👉 Ваш вибір: ");
            var choice = Console.ReadKey().KeyChar;

            switch (choice)
            {
                case '1':
                    Console.Write("\nНова назва: ");
                    string newName = Console.ReadLine()?.Trim() ?? "";
                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        item.Name = newName;
                        Console.WriteLine("✅ Назву оновлено!");
                    }
                    else
                        Console.WriteLine("❌ Назва не може бути порожньою!");
                    break;
                case '2':
                    Console.Write("\nНова ціна: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newPrice) && newPrice > 0)
                    {
                        item.Price = newPrice;
                        Console.WriteLine("✅ Ціну оновлено!");
                    }
                    else
                        Console.WriteLine("❌ Невірна ціна!");
                    break;
                case '3':
                    Console.Write("\nНова собівартість: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newCost) && newCost >= 0)
                    {
                        item.CostPrice = newCost;
                        Console.WriteLine("✅ Собівартість оновлено!");
                    }
                    else
                        Console.WriteLine("❌ Невірна собівартість!");
                    break;
                case '0':
                    return;

                default:
                    Console.WriteLine("❌ Невірний вибір!");
                    break;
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

        public static void ShowAllItems(Menu menu)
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
                var item = menu.items[i];

                string tags = "↪  🏷️ ";
                if (item.Tags != null)
                {
                    foreach (Tag tag in item.Tags)
                    {
                        tags += tag.ToString() + " ";
                    }
                }

                Console.WriteLine($"{i + 1}.{(item.IsBlocked ? "🚫 " : "")}" +
                    $"{(item.IsPriority ? "⭐ " : "")}" +
                    $"{item}, Собівартість: {item.CostPrice}" +
                    $"{(tags == "↪  🏷️ " ? "" : $"\n{tags}")}");
                    
            }
            Console.WriteLine();
        }

        private static void ChangeStatus(Menu menu) 
        {
            ShowAllItems(menu);
            if (menu.items.Count == 0) { Pause(); return; }

            Console.Write("Введіть номер позиції для зміни статусу: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index <= 0 || index > menu.items.Count)
            {
                Console.WriteLine("❌ Невірний номер!");
                Pause();
                return;
            }

            var item = menu.items[index - 1];
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"✏️ ЗМІНА СТАТУСУ: {item.Name}\n");
            Console.ResetColor();

            Console.WriteLine($"1. {(item.IsBlocked ? "Розблокувати" : "Заблокувати")} позицію" +
                $"\n2. {(item.IsPriority ? "Прибрати пріоритет з позиції" : "Зробити пріоритетною позицію")}" +
                "\n0. Назад"
            );

            Console.Write("\n👉 Ваш вибір: ");
            var choice = Console.ReadKey().KeyChar;

            switch (choice)
            {
                case '1':
                    item.IsBlocked = !item.IsBlocked;
                    Console.WriteLine(item.IsBlocked ? "\n🚫 Позицію заблоковано." : "\n✅ Позицію розблоковано.");
                    break;
                case '2':
                    item.IsPriority = !item.IsPriority;
                    Console.WriteLine(item.IsPriority ? "\n⭐ Позицію зроблено пріоритетною." : "\n⚪ Пріоритет знято.");
                    break;
                case '0':
                    return;
                default:
                    Console.WriteLine("\n❌ Невірний вибір!");
                    break;
            }
            Pause();
        }

        private static void AddTagToItem(Menu menu)
        {
            ShowAllItems(menu);
            if (menu.items.Count == 0) { Pause(); return; }

            Console.Write("Введіть номер позиції для додавання тегу (або 0 для виходу): ");

            var inputIndex = Console.ReadLine();

            if (!int.TryParse(inputIndex, out int index))
            {
                Console.WriteLine("❌ Невірний номер!");
                Pause();
                return;
            }

            if (index == 0)
                return;

            if (index < 1 || index > menu.items.Count)
            {
                Console.WriteLine("❌ Невірний номер!");
                Pause();
                return;
            }

            var item = menu.items[index - 1];

            while (true)
            {
                Console.Clear();
                TagService.ShowAllTags($"🏷️ ДОДАВАННЯ ТЕГІВ ДО {item.Name}");

                Console.Write("\nВведіть номер тегу: ");
                if (!int.TryParse(Console.ReadLine(), out int tagIndex) ||
                    tagIndex <= 0 || tagIndex > TagList.Tags.Count)
                {
                    Console.WriteLine("❌ Невірний номер!");
                    Pause();
                    continue;
                }

                var tag = TagList.Tags[tagIndex - 1];
                
                if (!item.Tags.Any(t => t.Id == tag.Id))
                {
                    item.Tags.Add(tag);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"➕ Тег '{tag}' додано!");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"⚠️ Тег '{tag}' вже додано!");
                }

                Console.Write("\nДодати ще один тег? (+/-).");
                var input = Console.ReadKey(true).KeyChar;

                if (input != '+' && input != '=')
                    return;
            }
        }

        private static void DeleteTagFromItem(Menu menu)
        {
            ShowAllItems(menu);
            if (menu.items.Count == 0) { Pause(); return; }

            Console.Write("Введіть номер позиції для видалення тегу (або 0 для виходу): ");

            var inputIndex = Console.ReadLine();

            if (!int.TryParse(inputIndex, out int index))
            {
                Console.WriteLine("❌ Невірний номер!");
                Pause();
                return;
            }

            if (index == 0)
                return;

            if (index < 1 || index > menu.items.Count)
            {
                Console.WriteLine("❌ Невірний номер!");
                Pause();
                return;
            }

            var item = menu.items[index - 1];

            if (item.Tags.Count == 0)
            {
                Console.WriteLine($"⚠️ '{item.Name}' не має тегів.");
                Pause();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"🏷️ Теги для '{item.Name}':");
                for (int i = 0; i < item.Tags.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {item.Tags[i]}");
                }

                Console.Write("\nВведіть номер тегу для видалення (або 0 для виходу): ");
                if (!int.TryParse(Console.ReadLine(), out int tagIndex) || tagIndex < 0 || tagIndex > item.Tags.Count)
                {
                    Console.WriteLine("❌ Невірний номер!");
                    Pause();
                    continue;
                }

                if (tagIndex == 0)
                    return;

                var tag = item.Tags[tagIndex - 1];

                Console.Write($"\nВи впевнені, що хочете видалити тег '{tag}'? (+/-): ");
                var confirm = Console.ReadKey(true).KeyChar;
                if (confirm == '+' || confirm == '=')
                {
                    item.Tags.Remove(tag);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n✅ Тег '{tag}' видалено!");
                    Console.ResetColor();
                }

                if (item.Tags.Count == 0)
                {
                    Console.WriteLine("\n⚠️ Теги закінчилися.");
                    Pause();
                    return;
                }

                Console.Write("\nВидалити ще один тег? (+/-): ");
                var input = Console.ReadKey(true).KeyChar;
                if (input != '+' && input != '=')
                    return;
            }
        }

        private static void Pause()
        {
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
    }
}
