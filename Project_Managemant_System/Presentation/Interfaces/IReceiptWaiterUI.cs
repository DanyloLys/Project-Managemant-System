using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Presentation.Interfaces
{
    public interface IReceiptWaiterUI
    {
        bool CreateReceipt(Receipt receipt, Waiter waiter);
        void ShowOrder(Receipt receipt, string title);
        void EditReceipt();
        void ShowHistory();

    }
}
