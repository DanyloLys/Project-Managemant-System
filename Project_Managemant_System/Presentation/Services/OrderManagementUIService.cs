using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models.enums;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    public class OrderManagementUIService : IOrderManagementUI
    {
        private readonly IOrderControl _orderControl;

        public OrderManagementUIService(IOrderControl orderControl)
        {
            _orderControl = orderControl;
        }
        
        public bool ChangeOrderStatusUI(Receipt receipt)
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
                        case 1:
                            _orderControl.UpdateStatus(receipt.Orders[index - 1], Status.Preparing);
                            break;
                        case 2:
                            _orderControl.UpdateStatus(receipt.Orders[index - 1], Status.Submitted);
                            break;
                        case 3:
                            _orderControl.UpdateStatus(receipt.Orders[index - 1], Status.Cancelled);
                            break;
                        case 4:
                            Console.WriteLine();
                            PrintStatusHistory(receipt.Orders[index - 1]);
                            Console.ReadKey();
                            break;
                        default:
                            break;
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

        public void PrintStatusHistory(Order order)
        {
            int i = 1;
            foreach (var item in order.StatusHistory)
            {
                Console.WriteLine($"{i++} | {item.date} | [{item.status switch
                {
                    Status.Ordered => "Замовлено",
                    Status.Preparing => "Готується",
                    Status.Submitted => "Подано",
                    Status.Cancelled => "Скасовано",
                    _ => "Невідомо"
                }}]");
            }
        }
    }

}
