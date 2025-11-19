using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;
using Project_Managemant_System.Models.enums;

namespace Project_Managemant_System.Services
{
    public class ReceiptWaiterService : IReceiptWaiter
    {
        private readonly IReceiptCalculator _calc;

        public ReceiptWaiterService(IReceiptCalculator calc)
        {
            _calc = calc;
        }

        public bool AddOrder(Order order, Receipt receipt)
        {
            if (receipt.Closed)
                return false;

            receipt.Orders.Add(order);
            return true;
        }

        public bool CanCloseReceipt(Receipt receipt, out string message)
        {
            foreach (var order in receipt.Orders)
            {
                if (order.OrderStatus == Status.Ordered || order.OrderStatus == Status.Preparing)
                {
                    message = "⚠️ Чек неможливо закрити, не всі замовлення готові!";
                    return false;
                }
            }
            message = string.Empty;
            return true;
        }

        public decimal CalculateTotal(Receipt receipt)
        {
            return _calc.TotalSum(receipt);
        }

        public void CloseReceipt(Receipt receipt, decimal actualPayment)
        {
            receipt.ActualPayment = actualPayment;
            receipt.Closed = true;
            receipt.ClosedAt = DateTime.Now;
        }

        public void AssignTableAndWaiter(Receipt receipt, Waiter waiter, int tableNumber)
        {
            receipt.TableNumber = tableNumber;
            receipt.Waiter = waiter;
            ReceiptList.AllReceipts.Add(receipt);
            receipt.ClosedAt = DateTime.Now;
        }
    }
}
