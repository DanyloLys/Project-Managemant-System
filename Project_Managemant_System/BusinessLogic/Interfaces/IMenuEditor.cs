using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Interfaces
{
    public interface IMenuEditor
    {
        bool TryAddItem(Menu menu, string name, decimal price, decimal costPrice, out string message);
        bool TryEditItem(MenuItem item, string? newName, decimal? newPrice, decimal? newCostPrice, out string message);
        bool TryRemoveItem(Menu menu, int index, out string message);
        bool TryChangeStatus(MenuItem item, int choice, out string message);
        bool TryAddTagToItem(MenuItem item, Tag tag, out string message);
        bool TryDeleteTagFromItem(MenuItem item, int tagIndex, out string message);
    }
}
