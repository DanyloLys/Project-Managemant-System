using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models.enums;
using Project_Managemant_System.Models;
using Presentation.Interfaces;

namespace Presentation.Services
{
    public class StatisticBaseUIService : IStatisticBaseUI
    {
        private readonly IStatisticBase _logic;

        public StatisticBaseUIService(IStatisticBase logic)
        {
            _logic = logic;
        }

        public Period? ChousePeriod()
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

        public DateTime ReadEndDate()
        {
            Console.WriteLine("Введіть кінцеву дату:");
            Console.WriteLine("Можливі формати: РРРР-ММ-ДД | ДД-ММ-РРРР | РРРР.ММ.ДД | ДД.ММ.РРРР");
            Console.Write("\n👉 Ваша дата: ");

            DateTime endDate;
            while (!DateTime.TryParse(Console.ReadLine(), out endDate))
            {
                Console.WriteLine("❌ Невірний формат дати! Спробуйте ще раз (наприклад: 2025-11-02 або 02.11.2025): ");
            }

            return endDate;
        }

        public void WaiterStatisticUI(Period? period, Waiter? waiter)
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

            DateTime endDate = ReadEndDate();
            DateTime startDate = _logic.CalculateStartDate(period.Value, endDate);

            var stat = _logic.CalculateWaiterStatistic(waiter, startDate, endDate);

            Console.Clear();
            Console.WriteLine($"🤵 СТАТИСТИКА ПО ОФІЦІАНТУ '{waiter.Name}'");

            Console.WriteLine(period == Period.Day
                ? $"\n📆 За дату: {endDate:yyyy-MM-dd}"
                : $"\n📆 З {startDate:yyyy-MM-dd} по {endDate:yyyy-MM-dd}");

            Console.WriteLine($"\n{"Чеки:",-14} {stat.receiptCount}");
            Console.WriteLine($"{"Отримано:",-14} {stat.actualPayment} грн");
            Console.WriteLine($"{"Продажі:",-14} {stat.price} грн");
            Console.WriteLine($"{"Собівартість:",-14} {stat.costPrice} грн");
            Console.WriteLine($"{"Прибуток:",-14} {stat.price - stat.costPrice} грн");

            Console.ReadKey();
        }
    }
}
