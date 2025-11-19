using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Interfaces
{
    public interface IWaiterAdminUI
    {
        bool PrintAllWaiters();
        void ActionsWithWaiters();
        void CreateWaiterUI();
        Waiter? ChooseWaiterUI();
        void EditWaiterUI();
        void DeleteWaiterUI();
    }

}
