using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Services;

namespace Project_Managemant_System.Models
{
    internal class Receipt
    {
        public Guid Id { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime ClosedAt { get; set; } = DateTime.Now;
        public bool Closed { get; set; } = false;
        public List<Order> Orders { get; set; } = new List<Order>();
        public int TableNumber { get; set; }
        public Waiter Waiter { get; set; }
        public decimal ActualPayment { get; set; }

        public Receipt() 
        { 
            Id = Guid.NewGuid();
        }
    }
}
