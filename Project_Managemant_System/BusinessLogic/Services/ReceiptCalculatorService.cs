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
    public class ReceiptCalculatorService : IReceiptCalculator
    {
        public decimal TotalSum(Receipt receipt)
        {
            decimal sum = 0;
            foreach (var o in receipt.Orders)
                if (o.OrderStatus == Status.Submitted)
                    sum += o.TotalPrice;
            return sum;
        }
    }
}
