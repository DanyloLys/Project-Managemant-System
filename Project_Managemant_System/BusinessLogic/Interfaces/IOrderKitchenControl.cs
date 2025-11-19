using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;
using Project_Managemant_System.Models.enums;

namespace Project_Managemant_System.Interfaces
{
    public interface IOrderKitchenControl : IOrderControl // Cook
    {
        // Видалиш інтерфейс, якщо не будеш змінювати методи для Офіціанта і Кухаря
    }

}
