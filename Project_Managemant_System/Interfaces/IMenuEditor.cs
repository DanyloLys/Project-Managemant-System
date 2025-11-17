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
        void AddItem(Menu menu);
        void EditItem(Menu menu);
        void RemoveItem(Menu menu);
        void ChangeStatus(Menu menu);
        void AddTagToItem(Menu menu);
        void DeleteTagFromItem(Menu menu);
    }
}
