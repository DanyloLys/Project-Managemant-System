using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Managemant_System.Models
{
    internal class MenuItem
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }
        public decimal CostPrice { get; set; }
        public List<Tag> Tags { get; set; }
        public bool IsBlocked { get; set; }
        public bool IsPriority { get; set; }

        public MenuItem(string name, decimal price, decimal costPrice)
        {
            Name = name;
            Price = price;
            CostPrice = costPrice;
            Tags = new List<Tag>();
            IsBlocked = false;
            IsPriority = false;
        }

        public override string ToString()
        {
            return $"{Name} — {Price} грн";
        }
    }
}
