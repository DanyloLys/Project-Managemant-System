using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Presentation.Interfaces;
using Project_Managemant_System.Models;
using Project_Managemant_System.Models.enums;

namespace Project_Managemant_System.Interfaces
{
    public interface IStatisticManagementUI : IStatisticBaseUI // Admin
    {
        void ShowStatistic(Period? period);
        void ShowTableStatistic(Period? period);
        void MenuItemStatistic(Period? period, Menu menu);
    }

}
