using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Presentation.Interfaces
{
    public interface IMenuEditorUI
    {
        void AddItemUI(Menu menu);
        void EditItemUI(Menu menu);
        void RemoveItemUI(Menu menu);
        void ChangeStatusUI(Menu menu);
        void AddTagToItemUI(Menu menu);
        void DeleteTagFromItemUI(Menu menu);
    }
}
