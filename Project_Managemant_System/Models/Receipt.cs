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
        public Guid Id { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public DateTime ClosedAt { get; set; } = DateTime.Now;
        public bool Closed { get; set; } = false;
        public List<Order> Orders { get; set; } = new List<Order>();
        public int TableNumber { get; set; }

    }
}
