using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    internal class OrderService
    {
        public static void UpdateStatus(Order order, Status newStatus)
        {
            order.OrderStatus = newStatus;
            order.StatusHistory.Add((newStatus, DateTime.Now));
        }

        public static void PrintStatusHistory(Order order)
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

        public static void PrintOrder(Order order)
        {
            Console.WriteLine($"{order.Item.Name} × {order.Quantity} = {order.TotalPrice} грн | [{order.OrderStatus switch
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
