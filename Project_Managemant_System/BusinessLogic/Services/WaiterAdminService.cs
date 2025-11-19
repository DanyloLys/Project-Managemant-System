using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    public class WaiterAdminService : IWaiterManagement
    {
        public Waiter CreateWaiter(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Ім’я не може бути порожнім.", nameof(name));

            var waiter = new Waiter(name.Trim());
            UsersList.AllWaiters.Add(waiter);
            return waiter;
        }

        public bool EditWaiter(int waiterIndex, string newName)
        {
            if (waiterIndex < 0 || waiterIndex >= UsersList.AllWaiters.Count)
                return false;

            if (string.IsNullOrWhiteSpace(newName))
                return false;

            UsersList.AllWaiters[waiterIndex].Name = newName.Trim();
            return true;
        }

        public bool DeleteWaiter(int waiterIndex)
        {
            if (waiterIndex < 0 || waiterIndex >= UsersList.AllWaiters.Count)
                return false;

            UsersList.AllWaiters.RemoveAt(waiterIndex);
            return true;
        }

        public Waiter? GetWaiter(int index)
        {
            if (index < 0 || index >= UsersList.AllWaiters.Count)
                return null;

            return UsersList.AllWaiters[index];
        }

        public IReadOnlyList<Waiter> GetAllWaiters() => UsersList.AllWaiters.AsReadOnly();
        
    }
}
