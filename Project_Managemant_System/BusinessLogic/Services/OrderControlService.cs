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
    public class OrderControlService : IOrderControl
    {
        public void UpdateStatus(Order order, Status newStatus) 
        {
            order.OrderStatus = newStatus;
            order.StatusHistory.Add((newStatus, DateTime.Now));
        }
        
    }

}
