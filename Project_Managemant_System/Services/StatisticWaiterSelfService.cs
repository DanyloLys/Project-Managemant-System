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
    class StatisticWaiterSelfService : IWaiterStatisticSelf
    {
        private readonly IStatisticBase _base;

        public StatisticWaiterSelfService(IStatisticBase baseService)
        {
            _base = baseService;
        }
        
        public Period? ChousePeriod() => _base.ChousePeriod();

        public void WaiterStatistic(Period? period, Waiter? waiter)
            => _base.WaiterStatistic(period, waiter);
    }

}
