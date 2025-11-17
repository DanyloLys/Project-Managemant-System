using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Interfaces
{
    public interface IWaiterManagement // Admin
    {
        Waiter CreateWaiter(string name);
        bool EditWaiter(int waiterIndex, string newName);
        bool DeleteWaiter(int waiterIndex);
        Waiter? GetWaiter(int index);
        IReadOnlyList<Waiter> GetAllWaiters();
    }

}
