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
    public class StatisticBaseService : IStatisticBase
    {
        public DateTime CalculateStartDate(Period period, DateTime endDate)
        {
            return period switch
            {
                Period.Day => endDate,
                Period.Week => endDate.AddDays(-7),
                Period.Month => endDate.AddMonths(-1),
                Period.Quarter => endDate.AddMonths(-3),
                Period.Year => endDate.AddYears(-1),
                _ => endDate
            };
        }

        public (int receiptCount, decimal actualPayment, decimal price, decimal costPrice)
        CalculateWaiterStatistic(Waiter waiter, DateTime startDate, DateTime endDate)
        {
            var stat = (receiptCount: 0, actualPayment: 0m, price: 0m, costPrice: 0m);

            foreach (var receipt in ReceiptList.AllReceipts)
            {
                if (receipt.Waiter.Id != waiter.Id)
                    continue;

                if (receipt.ClosedAt.Date < startDate.Date || receipt.ClosedAt.Date > endDate.Date)
                    continue;

                stat.receiptCount++;
                stat.actualPayment += receipt.ActualPayment;
                stat.price += receipt.Orders.Sum(o => o.TotalPrice);
                stat.costPrice += receipt.Orders.Sum(o => o.Item.CostPrice * o.Quantity);
            }

            return stat;
        }
    }
}
