using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Interfaces
{
    public interface IReceiptWaiter // Waiter
    {
        bool CreateReceipt(Receipt receipt, Waiter waiter);
        void AddOrder(Order order, Receipt receipt);
        void EditReceipt();
        void ShowOrder(Receipt receipt, string title);
        void ShowHistory();
    }

}
