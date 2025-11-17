using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Project_Managemant_System.Models
{
    internal class Waiter
    {
        [JsonInclude]
        public Guid Id { get; private set; }
        public string Name { get; set; }

        public Waiter(string name)
        {
            Name = name;
            Id = Guid.NewGuid();
        }
    }
}
