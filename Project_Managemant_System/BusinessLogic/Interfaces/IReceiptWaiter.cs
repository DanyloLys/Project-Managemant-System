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
        bool AddOrder(Order order, Receipt receipt);
        bool CanCloseReceipt(Receipt receipt, out string message);
        decimal CalculateTotal(Receipt receipt);
        void CloseReceipt(Receipt receipt, decimal actualPayment);
        void AssignTableAndWaiter(Receipt receipt, Waiter waiter, int tableNumber);
    }

}
