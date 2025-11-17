using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    internal class ReceiptService
    {
        public static void AddOrder(Order order, Receipt receipt)
        {
            if (receipt.Closed)
            {
                Console.WriteLine("⚠️ Чек вже закрито!");
                return;
            }
            receipt.Orders.Add(order);
        }

        public static bool CreateReceipt(Receipt receipt, Waiter waiter)
        {
            if (receipt.Orders.Count == 0)
            {
                Console.WriteLine("⚠️ Немає товарів для створення чеку!");
                Console.ReadKey();
                return false;
            }

            if (waiter == null)
            {
                Console.WriteLine("⚠️ Офіціант не обраний");
                Console.ReadKey();
                return false;
            }

            Console.WriteLine("🧾 Введіть №Столика (або 0 для замовлень з собою)");
            if (int.TryParse(Console.ReadLine(), out int tableNumber) && tableNumber > 0)
            {
                receipt.TableNumber = tableNumber;
                receipt.Waiter = waiter;
                ReceiptList.AllReceipts.Add(receipt);
                receipt.ClosedAt = DateTime.Now;
                Console.WriteLine("✅ Чек створено! Переглянути існуючі чеки можна в розділі 'Історії замовлень'.");
                Console.ReadKey();
                return true;
            }
            else
            {
                Console.WriteLine("⚠️ Некоректне введення столику!");
                Console.ReadKey();
                Console.ReadKey();
                return false;
            }
        }

        public static void ShowOrder(Receipt receipt, string title)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(title);
                Console.ResetColor();

                if (receipt.Orders.Count == 0)
                {
                    Console.WriteLine("⚠️ Замовлення порожнє!");
                    Console.WriteLine("\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();
                    return;
                }

                decimal total = 0;
                int i = 0;
                foreach (var o in receipt.Orders)
                {
                    Console.WriteLine($"- {++i}. {o}");
                    if (o.OrderStatus != Status.Cancelled)
                        total += o.TotalPrice;
                }
                Console.WriteLine($"\n💰 Загальна сума: {total} грн");

                if (!ChangeOrderStatus(receipt)) break;
            }
        }

        private static bool ChangeOrderStatus(Receipt receipt)
        {
            Console.Write("\nВведіть номер замовлення, щоб змінити його статус або переглянути історію (0 для виходу): ");

            if (int.TryParse(Console.ReadLine(), out int index) && index >= 0 && index <= receipt.Orders.Count)
            {
                if (index == 0) return false;

                Console.Write("\nВведіть номер статусу:\n 1. Готується\n 2. Подано\n 3. Скасовано");
                Console.Write("\nАбо оберіть дію:\n 4. Вивести історію змін статусу\n 0. Відмінити\nВаш вибір: ");

                if (int.TryParse(Console.ReadLine(), out int statusIndex))
                {
                    switch (statusIndex)
                    {
                        case 1: OrderService.UpdateStatus(receipt.Orders[index - 1], Status.Preparing); break;
                        case 2: OrderService.UpdateStatus(receipt.Orders[index - 1], Status.Submitted); break;
                        case 3: OrderService.UpdateStatus(receipt.Orders[index - 1], Status.Cancelled); break;
                        case 4: Console.WriteLine(); OrderService.PrintStatusHistory(receipt.Orders[index - 1]); Console.ReadKey(); break;
                        default: break;
                    }
                }
            }
            else
            {
                Console.WriteLine("⚠️ Помилка введення!");
                Console.ReadKey();
            }

            return true;
        }

        public static void ShowAllReceipts(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(title);
            Console.ResetColor();

            if (ReceiptList.AllReceipts.Count == 0)
            {
                Console.WriteLine("📭 Історія порожня!");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < ReceiptList.AllReceipts.Count; i++)
            {
                var r = ReceiptList.AllReceipts[i];

                Console.WriteLine(
                    $"{i + 1}. {r.CreatedAt:g} — " +
                    $"{(r.TableNumber == 0 ? "Замовлення з собою" : "Столик №:" + r.TableNumber)} — " +
                    $"{(r.Closed ? $"✅ Закрито об {r.ClosedAt}" : "🕓 Відкрито")} — " +
                    $"Замовлення: {TotalSum(r)} грн. " +
                    $"{(r.Closed ? $"Чайові: {r.ActualPayment - TotalSum(r)} грн." : "")}"
                );
            }
        }

        public static void ShowHistory()
        {
            ShowAllReceipts("📜 ІСТОРІЯ ЗАМОВЛЕНЬ:");

            Console.Write("\nВведіть номер чеку, щоб закрити його (або 0 для виходу): ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int index) && index > 0 && index <= ReceiptList.AllReceipts.Count)
            {
                var receipt = ReceiptList.AllReceipts[index - 1];
                if (!receipt.Closed)
                {
                    bool canClose = true;
                    foreach (Order order in receipt.Orders)
                    {
                        if (order.OrderStatus == Status.Ordered || order.OrderStatus == Status.Preparing)
                        {
                            canClose = false;
                            Console.WriteLine("⚠️ Чек неможливо закрити, не всі замовлення готові!");
                        }
                    }

                    if (canClose)
                    {
                        Console.Write("Закрити чек? (+/-): ");
                        var confirm = Console.ReadKey().KeyChar;
                        if (confirm == '+' || confirm == '=')
                        {
                            Console.WriteLine($"\nСума до сплати: {TotalSum(receipt)} грн.");
                            Console.Write("Введіть фактичну оплату: ");

                            if (Decimal.TryParse(Console.ReadLine(), out decimal actualPayment))
                            {
                                if (actualPayment >= TotalSum(receipt))
                                {
                                    receipt.ActualPayment = actualPayment;
                                    receipt.Closed = true;
                                    Console.WriteLine("✅ Чек закрито!");
                                }
                                else
                                {
                                    Console.WriteLine("❌ Фактична сума оплати не може бути меншою за суму до сплати!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("❌ Некоректне введення!");
                            }
                        }
                    }
                }
                else
                {
                    Console.WriteLine("⚠️ Цей чек вже закрито!");
                }
                Console.ReadKey();
            }
        }

        public static void EditReceipt()
        {
            ShowAllReceipts("📜 УСІ ЗАМОВЛЕННЯ:");

            Console.Write("\nВведіть номер чеку, який бажаєте відредагувти (або 0 для виходу): ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int index) && index > 0 && index <= ReceiptList.AllReceipts.Count)
            {
                var receipt = ReceiptList.AllReceipts[index - 1];
                if (!receipt.Closed)
                {
                    ShowOrder(receipt, $"🧾 ЗАМОВЛЕННЯ №:{index}");
                }
                else
                {
                    Console.WriteLine("⚠️ Цей чек вже закрито, його неможливо редагувати!");
                }
                Console.ReadKey();
            }
        }

        public static decimal TotalSum(Receipt receipt)
        {
            decimal sum = 0;
            foreach (var o in receipt.Orders)
                if (o.OrderStatus == Status.Submitted)
                    sum += o.TotalPrice;
            return sum;
        }

    }
}
