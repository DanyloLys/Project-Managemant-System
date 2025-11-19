using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Interfaces
{
    public interface IOrderManagementUI
    {
        bool ChangeOrderStatusUI(Receipt receipt);
        void PrintStatusHistory(Order order);
    }

}
