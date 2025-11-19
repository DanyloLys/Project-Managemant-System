using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Presentation.Interfaces;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;
using Project_Managemant_System.Models.enums;

namespace Project_Managemant_System.Services
{
    public class StatisticWaiterSelfService : IWaiterStatisticSelf
    {
        private readonly IStatisticBaseUI _baseUI;

        public StatisticWaiterSelfService(IStatisticBaseUI baseUI)
        {
            _baseUI = baseUI;
        }

        public Period? ChousePeriod()
            => _baseUI.ChousePeriod();

        public DateTime ReadEndDate()
            => _baseUI.ReadEndDate();

        public void WaiterStatisticUI(Period? period, Waiter? waiter)
            => _baseUI.WaiterStatisticUI(period, waiter);
    }
    
}
