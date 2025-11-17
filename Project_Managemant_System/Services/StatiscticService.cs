using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Project_Managemant_System.Services
{
    public enum Period
    {
        Day,
        Week,
        Month,
        Quarter,
        Year
    }

    internal class StatiscticService
    {
        public static Period? ChousePeriod()
        {
            while (true)
            {
                Console.WriteLine("Оберіть період підрахунку статистики:" +
                    "\n1. Статистика за день" +
                    "\n2. Статистика за тиждень" +
                    "\n3. Статистика за місяць" +
                    "\n4. Статистика за квартал" +
                    "\n5. Статистика за рік" +
                    "\n0. Назад");

                Console.Write("\n👉 Ваш вибір: ");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1": return Period.Day;
                    case "2": return Period.Week;
                    case "3": return Period.Month;
                    case "4": return Period.Quarter;
                    case "5": return Period.Year;
                    case "0": return null;
                    default:
                        Console.WriteLine("❌ Невірний вибір!");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }

        public static void ShowStatistic(Period? period)
        {
            if (period != null)
            {
                Console.WriteLine("Введіть кінцеву дату:");
                Console.WriteLine("Можливі формати: РРРР-ММ-ДД | ДД-ММ-РРРР | РРРР.ММ.ДД | ДД.ММ.РРРР");
                Console.Write("\n👉 Ваша дата: ");
                DateTime endDate;

                while (!DateTime.TryParse(Console.ReadLine(), out endDate))
                {
                    Console.WriteLine("❌ Невірний формат дати! Спробуйте ще раз (наприклад: 2025-11-02 або 02.11.2025): ");
                }

                DateTime startDate;

                switch (period)
                {
                    case Period.Day:
                        startDate = endDate;
                        break;
                    case Period.Week:
                        startDate = endDate.AddDays(-7);
                        break;
                    case Period.Month:
                        startDate = endDate.AddMonths(-1);
                        break;
                    case Period.Quarter:
                        startDate = endDate.AddMonths(-3);
                        break;
                    case Period.Year:
                        startDate = endDate.AddYears(-1);
                        break;
                    default:
                        startDate = endDate;
                        break;
                }

                decimal income = 0;
                decimal priceReceipt = 0;
                decimal costPriceReceipt = 0;
                int closedReceip = 0;
                foreach (Receipt receipt in ReceiptList.AllReceipts)
                {
                    if (receipt.Closed && receipt.ClosedAt.Date >= startDate.Date && receipt.ClosedAt.Date <= endDate.Date)
                    {
                        closedReceip++;

                        priceReceipt += receipt.ActualPayment;

                        foreach (Order order in receipt.Orders)
                        {
                            if (order.OrderStatus == Status.Submitted)
                            {
                                income += order.TotalPrice;
                                costPriceReceipt += order.Item.CostPrice * order.Quantity;
                            }

                        }
                    }
                }
                Console.WriteLine(period == Period.Day ? $"\nСтатистика за {endDate:yyyy-MM-dd}" : $"\nСтатистика від {startDate:yyyy-MM-dd} до {endDate:yyyy-MM-dd}");
                Console.WriteLine($"{"Закрито замовлень:",-24} {closedReceip}");
                Console.WriteLine($"{"Отримана сума:",-24} {priceReceipt} грн.");
                Console.WriteLine($"{"Чайові офіціантів:",-24} {priceReceipt - income} грн.");
                Console.WriteLine($"{"Собівартість замовлень:",-24} {costPriceReceipt} грн.");
                Console.WriteLine($"{"Заробіток становить:",-24} {income - costPriceReceipt} грн.");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Дія не може бути виконана через некоректний період");
                Console.ReadKey();
            }
        }

        public static void ShowTableStatistic(Period? period)
        {
            if (period != null)
            {
                Console.WriteLine("Введіть кінцеву дату:");
                Console.WriteLine("Можливі формати: РРРР-ММ-ДД | ДД-ММ-РРРР | РРРР.ММ.ДД | ДД.ММ.РРРР");
                Console.Write("\n👉 Ваша дата: ");
                DateTime endDate;

                while (!DateTime.TryParse(Console.ReadLine(), out endDate))
                {
                    Console.WriteLine("❌ Невірний формат дати! Спробуйте ще раз (наприклад: 2025-11-02 або 02.11.2025): ");
                }

                DateTime startDate;

                switch (period)
                {
                    case Period.Day:
                        startDate = endDate;
                        break;
                    case Period.Week:
                        startDate = endDate.AddDays(-7);
                        break;
                    case Period.Month:
                        startDate = endDate.AddMonths(-1);
                        break;
                    case Period.Quarter:
                        startDate = endDate.AddMonths(-3);
                        break;
                    case Period.Year:
                        startDate = endDate.AddYears(-1);
                        break;
                    default:
                        startDate = endDate;
                        break;
                }

                SortedDictionary<int, (int count, TimeSpan TotalHours)> tables = new();

                foreach (Receipt receipt in ReceiptList.AllReceipts)
                {
                    if (receipt.Closed && receipt.ClosedAt.Date >= startDate.Date && receipt.ClosedAt.Date <= endDate.Date)
                    {
                        int curentTable = receipt.TableNumber;

                        TimeSpan duration = receipt.ClosedAt - receipt.CreatedAt;

                        if (tables.ContainsKey(curentTable))
                        {
                            tables[curentTable] = (tables[curentTable].count + 1, tables[curentTable].TotalHours + duration);
                        }
                        else
                        {
                            tables[curentTable] = (1, duration);
                        }
                    }
                }

                if (tables.Count > 0)
                {
                    Console.WriteLine(period == Period.Day ? $"Статистика за {endDate:yyyy-MM-dd}" : $"Статистика від {startDate:yyyy-MM-dd} до {endDate:yyyy-MM-dd}");

                    foreach (var table in tables)
                    {
                        Console.WriteLine($"№ {table.Key,-3} | Замовлень: {table.Value.count,-3} | Загальна зайнятість: {table.Value.TotalHours.TotalHours,8:F2} год");
                    }
                }
                else
                    Console.WriteLine("Статистика по столиках відсутня!");
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("Дія не може бути виконана через некоректний період");
                Console.ReadKey();
            }
        }

        public static void MenuItemStatistic(Period? period, Menu menu)
        {
            if (period == null)
            {
                Console.WriteLine("Дія не може бути виконана через некоректний період");
                Thread.Sleep(1000);
                return;
            }

            Console.WriteLine("Введіть кінцеву дату:");
            Console.WriteLine("Можливі формати: РРРР-ММ-ДД | ДД-ММ-РРРР | РРРР.ММ.ДД | ДД.ММ.РРРР");
            Console.Write("\n👉 Ваша дата: ");

            DateTime endDate;
            while (!DateTime.TryParse(Console.ReadLine()?.Trim(), out endDate))
            {
                Console.WriteLine("❌ Невірний формат дати! Спробуйте ще раз (наприклад: 2025-11-02 або 02.11.2025): ");
            }

            DateTime startDate;

            switch (period)
            {
                case Period.Day:
                    startDate = endDate;
                    break;
                case Period.Week:
                    startDate = endDate.AddDays(-7);
                    break;
                case Period.Month:
                    startDate = endDate.AddMonths(-1);
                    break;
                case Period.Quarter:
                    startDate = endDate.AddMonths(-3);
                    break;
                case Period.Year:
                    startDate = endDate.AddYears(-1);
                    break;
                default:
                    startDate = endDate;
                    break;
            }

            MenuManager.ShowAllItems(menu);

            Console.Write("\nОберіть позицію для перегляду статистики (або 0 для виходу): ");

            if (!int.TryParse(Console.ReadLine(), out int index))
            {
                Console.WriteLine("\n❌ Негоректне введення позиції!");
                Thread.Sleep(1000);
                return;
            }

            if (index == 0)
            {
                Thread.Sleep(1000);
                return;
            }

            if (index < 1 || index > menu.items.Count)
            {
                Console.WriteLine("\n❌ Позиції з таким номером не існує!");
                Thread.Sleep(1000);
                return;
            }

            var item = menu.items[index - 1];

            decimal price = 0;
            decimal costPrice = 0;
            int itemCount = 0;

            foreach (Receipt receipt in ReceiptList.AllReceipts)
            {
                if (receipt == null) continue;

                if (receipt.ClosedAt.Date < startDate.Date || receipt.ClosedAt.Date > endDate.Date)
                    continue;

                foreach (Order order in receipt.Orders)
                {
                    if (order == null) continue;

                    if (order.Item.Name == item.Name)
                    {
                        itemCount += order.Quantity;
                        price += order.Item.Price * order.Quantity;
                        costPrice += order.Item.CostPrice * order.Quantity;
                    }
                }
            }

            Console.Clear();
            Console.WriteLine($"СТАТИСТИКА ПО ПОЗИЦІЇ '{item.Name}'");
            Console.WriteLine(period == Period.Day
                ? $"\nСтатистика за {endDate:yyyy-MM-dd}"
                : $"\nСтатистика від {startDate:yyyy-MM-dd} до {endDate:yyyy-MM-dd}");

            Console.WriteLine($"{"Продано:",-11} {itemCount} шт.");
            Console.WriteLine($"{"Отримано:",-11} {price} грн.");
            Console.WriteLine($"{"Зароблено:",-11} {price - costPrice} грн.");

            Console.ReadKey();
        }

        public static void WaiterStatistic (Period? period, Waiter? waiter)
        {
            if (waiter == null)
            {
                Console.WriteLine("❌ Офіціанта не обрано!");
                Thread.Sleep(1000);
                return;
            }

            if (period == null)
            {
                Console.WriteLine("❌ Дія не може бути виконана через некоректний період!");
                Thread.Sleep(1000);
                return;
            }

            Console.WriteLine("Введіть кінцеву дату:");
            Console.WriteLine("Можливі формати: РРРР-ММ-ДД | ДД-ММ-РРРР | РРРР.ММ.ДД | ДД.ММ.РРРР");
            Console.Write("\n👉 Ваша дата: ");

            DateTime endDate;
            while (!DateTime.TryParse(Console.ReadLine()?.Trim(), out endDate))
            {
                Console.WriteLine("❌ Невірний формат дати! Спробуйте ще раз (наприклад: 2025-11-02 або 02.11.2025): ");
            }

            DateTime startDate;

            switch (period)
            {
                case Period.Day:
                    startDate = endDate;
                    break;
                case Period.Week:
                    startDate = endDate.AddDays(-7);
                    break;
                case Period.Month:
                    startDate = endDate.AddMonths(-1);
                    break;
                case Period.Quarter:
                    startDate = endDate.AddMonths(-3);
                    break;
                case Period.Year:
                    startDate = endDate.AddYears(-1);
                    break;
                default:
                    startDate = endDate;
                    break;
            }

            var stat = (receiptCount: 0, actualPayment: 0m, price: 0m, costPrice: 0m);

            foreach (var receipt in ReceiptList.AllReceipts)
            {
                if (receipt.Waiter.Id != waiter.Id)
                    continue;

                if (receipt.ClosedAt.Date < startDate.Date || receipt.ClosedAt.Date > endDate.Date)
                    continue;

                stat.receiptCount++;
                stat.actualPayment += receipt.ActualPayment;
                stat.price += receipt.Orders.Sum(o => o.TotalPrice);
                stat.costPrice += receipt.Orders.Sum(o => o.Item.CostPrice * o.Quantity);
            }

            Console.Clear();
            Console.WriteLine($"🤵 СТАТИСТИКА ПО ОФІЦІАНТУ '{waiter.Name}'");

            Console.WriteLine(period == Period.Day
                ? $"\n📆 За дату: {endDate:yyyy-MM-dd}"
                : $"\n📆 З {startDate:yyyy-MM-dd} по {endDate:yyyy-MM-dd}");

            Console.WriteLine($"\n{"Чеки:", -14} {stat.receiptCount}");
            Console.WriteLine($"{"Отримано:", -14} {stat.actualPayment} грн");
            Console.WriteLine($"{"Продажі:", -14} {stat.price} грн");
            Console.WriteLine($"{"Собівартість:", -14} {stat.costPrice} грн");
            Console.WriteLine($"{"Прибуток:", -14} {stat.price - stat.costPrice} грн");

            Console.ReadKey();
        }

    }
}
