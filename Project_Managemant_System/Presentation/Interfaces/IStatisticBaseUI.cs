using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;
using Project_Managemant_System.Models.enums;

namespace Presentation.Interfaces
{
    public interface IStatisticBaseUI
    {
        Period? ChousePeriod();
        DateTime ReadEndDate();
        void WaiterStatisticUI(Period? period, Waiter? waiter);
    }
}
