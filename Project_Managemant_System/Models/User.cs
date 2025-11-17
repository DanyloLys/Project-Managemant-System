using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project_Managemant_System.Models
{
    public enum Role // На майбутнє, можливо треба буде змінити реалізацію, для 6го етапу
    {
        Waiter,
        Administrator,
        Cook
    }

    internal class User
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Password { get; set; } // На майбутнє, треба буде змінити реалізацію
        public Role Role { get; set; } // Поки не працює, для 6го етапу

        public User() { Role = Role.Administrator; } // Поки не працює, для 6го етапу
    }
}
