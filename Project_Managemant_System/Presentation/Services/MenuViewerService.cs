using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    public class MenuViewerService : IMenuViewer
    {
        private readonly IReceiptWaiter _waiter;

        public MenuViewerService(IReceiptWaiter waiter)
        {
            _waiter = waiter;
        }

        public void ShowMenu(Menu menu, Receipt currentReceipt) 
        {
            if (menu.items.Count == 0)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("⚠️ Меню порожнє!");
                Console.ResetColor();
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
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
                        _waiter.AddOrder(new Order(selected, quantity), currentReceipt);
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
        public void ShowAllItems(Menu menu) 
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
    }

}
