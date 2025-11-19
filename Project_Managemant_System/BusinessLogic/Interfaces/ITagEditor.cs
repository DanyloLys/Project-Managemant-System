using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Interfaces
{
    public interface ITagEditor // Cook
    {
        bool TryAddTag(string name, out string message);
        bool TryEditTag(int index, string newName, Menu menu, out string message);
        bool TryDeleteTag(int index, Menu menu, out string message);
    }

}
