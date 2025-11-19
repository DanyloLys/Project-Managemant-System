using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Presentation.Interfaces
{
    public interface ITagEditorUI
    {
        void AddTag();
        void EditTag(Menu menu);
        void DeleteTag(Menu menu);

    }
}
