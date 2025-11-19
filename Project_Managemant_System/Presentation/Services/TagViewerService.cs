using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    public class TagViewerService : ITagViewer
    {
        public bool ShowAllTags(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"\n{title}");
            Console.ResetColor();

            if (TagList.Tags.Count == 0)
            {
                Console.WriteLine("⚠️ Список тегів порожній!");
                Thread.Sleep(1000);
                return false;
            }

            int i = 0;
            foreach (var tag in TagList.Tags)
            {
                Console.WriteLine($"{++i}. {tag}");
            }

            return true;
        }

    }
}
