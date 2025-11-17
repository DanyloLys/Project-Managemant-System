using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Managemant_System.Models
{
    internal class Tag
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;

        public Tag(string name)
        {
            Name = name.Trim().ToLower();
        }

        public override string ToString()
        {
            return Name;
        }
    }
}
