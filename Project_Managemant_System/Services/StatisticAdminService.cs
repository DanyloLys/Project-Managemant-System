using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;
using Project_Managemant_System.Models.enums;

namespace Project_Managemant_System.Services
{
    class StatisticAdminService : IStatisticManagement
    {
        private readonly IStatisticBase _base;
        private readonly IMenuViewer _viewer;

        public StatisticAdminService(IStatisticBase baseService, IMenuViewer viewer)
        {
            _base = baseService;
            _viewer = viewer;
        }

        public Period? ChousePeriod() => _base.ChousePeriod();

        public void WaiterStatistic(Period? period, Waiter? waiter)
            => _base.WaiterStatistic(period, waiter);

        public void ShowStatistic(Period? period)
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
        public void ShowTableStatistic(Period? period)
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
        public void MenuItemStatistic(Period? period, Menu menu)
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

            _viewer.ShowAllItems(menu);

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
       
    }
}
