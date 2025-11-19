using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BusinessLogic.Interfaces;
using Presentation.Interfaces;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;
using Project_Managemant_System.Models.enums;

namespace Project_Managemant_System.Services
{
    public class StatisticAdminUIService : IStatisticManagementUI
    {
        private readonly IStatisticBase _base;
        private readonly IStatisticBaseUI _baseUI;


        private readonly IMenuViewer _viewer;

        private readonly IStatisticManagement _service;

        public StatisticAdminUIService(
            IStatisticBase baseService, IMenuViewer viewer, 
            IStatisticManagement service, IStatisticBaseUI baseUI)
        {
            _base = baseService;
            _viewer = viewer;
            _service = service;
            _baseUI = baseUI;
        }

        public Period? ChousePeriod()
            => _baseUI.ChousePeriod();
        public DateTime ReadEndDate()
            => _baseUI.ReadEndDate();
        public void WaiterStatisticUI(Period? period, Waiter? waiter)
            => _baseUI.WaiterStatisticUI(period, waiter);

        public void ShowStatistic(Period? period)
        {
            if (period == null)
            {
                Console.WriteLine("Дія не може бути виконана через некоректний період");
                Console.ReadKey();
                return;
            }

            DateTime endDate = ReadEndDate();
            DateTime startDate = _base.CalculateStartDate(period.Value, endDate);

            var (income, priceReceipt, costPriceReceipt, closedReceipts) =
                _service.CalculateIncomeStatistic(startDate, endDate);

            Console.WriteLine(period == Period.Day ? $"\nСтатистика за {endDate:yyyy-MM-dd}" :
                                                     $"\nСтатистика від {startDate:yyyy-MM-dd} до {endDate:yyyy-MM-dd}");
            Console.WriteLine($"{"Закрито замовлень:",-24} {closedReceipts}");
            Console.WriteLine($"{"Отримана сума:",-24} {priceReceipt} грн.");
            Console.WriteLine($"{"Чайові офіціантів:",-24} {priceReceipt - income} грн.");
            Console.WriteLine($"{"Собівартість замовлень:",-24} {costPriceReceipt} грн.");
            Console.WriteLine($"{"Заробіток становить:",-24} {income - costPriceReceipt} грн.");
            Console.ReadKey();
        }

        public void ShowTableStatistic(Period? period)
        {
            if (period == null)
            {
                Console.WriteLine("Дія не може бути виконана через некоректний період");
                Console.ReadKey();
                return;
            }

            DateTime endDate = ReadEndDate();
            DateTime startDate = _base.CalculateStartDate(period.Value, endDate);

            var tables = _service.CalculateTableStatistic(startDate, endDate);

            if (tables.Count > 0)
            {
                Console.WriteLine(period == Period.Day ? $"Статистика за {endDate:yyyy-MM-dd}" :
                                                         $"Статистика від {startDate:yyyy-MM-dd} до {endDate:yyyy-MM-dd}");

                foreach (var table in tables)
                {
                    Console.WriteLine($"№ {table.Key,-3} | Замовлень: {table.Value.count,-3} | Загальна зайнятість: {table.Value.TotalHours.TotalHours,8:F2} год");
                }
            }
            else
            {
                Console.WriteLine("Статистика по столиках відсутня!");
            }
            Console.ReadKey();
        }

        public void MenuItemStatistic(Period? period, Menu menu)
        {
            if (period == null)
            {
                Console.WriteLine("Дія не може бути виконана через некоректний період");
                Thread.Sleep(1000);
                return;
            }

            DateTime endDate = ReadEndDate();
            DateTime startDate = _base.CalculateStartDate(period.Value, endDate);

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

            var (itemCount, price, costPrice) = _service.CalculateMenuItemStatistic(startDate, endDate, item);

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
