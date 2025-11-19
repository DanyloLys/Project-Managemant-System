using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;
using Project_Managemant_System.Models.enums;

namespace BusinessLogic.Interfaces
{
    public interface IStatisticManagement
    {
        (decimal income, decimal priceReceipt, decimal costPriceReceipt, int closedReceipts)
            CalculateIncomeStatistic(DateTime startDate, DateTime endDate);

        SortedDictionary<int, (int count, TimeSpan TotalHours)>
            CalculateTableStatistic(DateTime startDate, DateTime endDate);

        (int itemCount, decimal price, decimal costPrice)
            CalculateMenuItemStatistic(DateTime startDate, DateTime endDate, MenuItem item);
    }
}
