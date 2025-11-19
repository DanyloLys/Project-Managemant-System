using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models.enums;
using Project_Managemant_System.Models;
using BusinessLogic.Interfaces;

namespace BusinessLogic.Services
{
    public class StatisticAdminService : IStatisticManagement
    {
        public (decimal income, decimal priceReceipt, decimal costPriceReceipt, int closedReceipts)
        CalculateIncomeStatistic(DateTime startDate, DateTime endDate)
        {
            decimal income = 0;
            decimal priceReceipt = 0;
            decimal costPriceReceipt = 0;
            int closedReceip = 0;

            foreach (Receipt receipt in ReceiptList.AllReceipts)
            {
                if (receipt.Closed && receipt.ClosedAt.Date >= startDate.Date && receipt.ClosedAt.Date <= endDate.Date)
                {
                    closedReceip++;
                    priceReceipt += receipt.ActualPayment;

                    foreach (Order order in receipt.Orders)
                    {
                        if (order.OrderStatus == Status.Submitted)
                        {
                            income += order.TotalPrice;
                            costPriceReceipt += order.Item.CostPrice * order.Quantity;
                        }
                    }
                }
            }

            return (income, priceReceipt, costPriceReceipt, closedReceip);
        }

        public SortedDictionary<int, (int count, TimeSpan TotalHours)> 
        CalculateTableStatistic(DateTime startDate, DateTime endDate)
        {
            SortedDictionary<int, (int count, TimeSpan TotalHours)> tables = new();

            foreach (Receipt receipt in ReceiptList.AllReceipts)
            {
                if (receipt.Closed && receipt.ClosedAt.Date >= startDate.Date && receipt.ClosedAt.Date <= endDate.Date)
                {
                    int curentTable = receipt.TableNumber;
                    TimeSpan duration = receipt.ClosedAt - receipt.CreatedAt;

                    if (tables.ContainsKey(curentTable))
                    {
                        tables[curentTable] = (tables[curentTable].count + 1, tables[curentTable].TotalHours + duration);
                    }
                    else
                    {
                        tables[curentTable] = (1, duration);
                    }
                }
            }

            return tables;
        }

        public (int itemCount, decimal price, decimal costPrice) 
        CalculateMenuItemStatistic(DateTime startDate, DateTime endDate, MenuItem item)
        {
            int itemCount = 0;
            decimal price = 0;
            decimal costPrice = 0;

            foreach (Receipt receipt in ReceiptList.AllReceipts)
            {
                if (receipt == null) continue;
                if (receipt.ClosedAt.Date < startDate.Date || receipt.ClosedAt.Date > endDate.Date) continue;

                foreach (Order order in receipt.Orders)
                {
                    if (order == null) continue;

                    if (order.Item.Name == item.Name)
                    {
                        itemCount += order.Quantity;
                        price += order.Item.Price * order.Quantity;
                        costPrice += order.Item.CostPrice * order.Quantity;
                    }
                }
            }

            return (itemCount, price, costPrice);
        }
    
    }
}
