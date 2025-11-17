using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;
using Project_Managemant_System.Models.enums;

namespace Project_Managemant_System.Interfaces
{
    public interface IStatisticBase
    {
        Period? ChousePeriod();
        void WaiterStatistic(Period? period, Waiter? waiter);
    }

}
