using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Services;

namespace Project_Managemant_System.Models
{
    public enum Status
    {
        Ordered,   // Замовлено
        Preparing, // Готується
        Submitted, // Подано
        Cancelled  // Скасовано
    }

    internal class Order
    {
        public MenuItem Item { get; set; }
        public int Quantity { get; set; }
        public Status OrderStatus { get; set; }
        public List<(Status status, DateTime date)> StatusHistory { get; private set; } = new List<(Status, DateTime)>();

        public decimal TotalPrice => Item.Price * Quantity;

        public Order(MenuItem item, int quantity)
        {
            Item = item;
            Quantity = quantity;
            OrderStatus = Status.Ordered;
            StatusHistory.Add((OrderStatus, DateTime.Now));
        }

        public override string ToString() 
        { 
            return $"{Item.Name} × {Quantity} = {TotalPrice} грн | [{OrderStatus switch { 
                Status.Ordered => "Замовлено", 
                Status.Preparing => "Готується", 
                Status.Submitted => "Подано", 
                Status.Cancelled => "Скасовано", 
                _ => "Невідомо" 
            }}]"; 
        }
    }
}
