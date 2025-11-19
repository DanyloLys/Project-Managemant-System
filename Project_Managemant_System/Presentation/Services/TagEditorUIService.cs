using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Presentation.Interfaces;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;
using Project_Managemant_System.Services;

namespace Presentation.Services
{
    public class TagEditorUIService : ITagEditorUI
    {
        private readonly ITagViewer _viewer;
        private readonly ITagEditor _editor;

        public TagEditorUIService(ITagViewer viewer, ITagEditor editor)
        {
            _viewer = viewer;
            _editor = editor;
        }

        public void AddTag()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("➕ СТВОРЕННЯ ТЕГУ:\n");
            Console.ResetColor();

            Console.Write("\nНовий тег: ");
            string name = Console.ReadLine() ?? "";

            bool success = _editor.TryAddTag(name, out string message);
            
            Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"\n{message}");
            Console.ResetColor();

            Thread.Sleep(1000);
        }

        public void EditTag(Menu menu)
        {
            if (!_viewer.ShowAllTags("✏️ РЕДАГУВАННЯ ТЕГІВ:"))
                return;

            Console.Write("\nВведіть номер тега для редагування (або 0 для виходу): ");
            if (!int.TryParse(Console.ReadLine(), out int input))
            {
                Console.WriteLine("\n❌ Некоректне введення!");
                Thread.Sleep(1000);
                return;
            }

            if (input == 0)
                return;

            Console.Write("\nНовий варіант тега: ");
            string newName = Console.ReadLine()?.Trim() ?? "";

            Console.WriteLine($"\nЗмінити тег на '{newName}'? (+/-)");
            char confirm = Console.ReadKey(true).KeyChar;

            if (!(confirm == '+' || confirm == '='))
            {
                Console.WriteLine("\n❌ Редагування скасовано.");
                Thread.Sleep(1000);
                return;
            }

            bool success = _editor.TryEditTag(input, newName, menu, out string message);

            Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"\n{message}");
            Console.ResetColor();

            Thread.Sleep(1000);
        }

        public void DeleteTag(Menu menu)
        {
            if (!_viewer.ShowAllTags("🗑️ ВИДАЛЕННЯ ТЕГІВ:"))
                return;

            Console.Write("\nВведіть номер тега для видалення (або 0 для виходу): ");
            if (!int.TryParse(Console.ReadLine(), out int input))
            {
                Console.WriteLine("\n❌ Некоректне введення!");
                Thread.Sleep(1000);
                return;
            }

            if (input == 0)
                return;

            if (input < 1 || input > TagList.Tags.Count)
            {
                Console.WriteLine("\n⚠️ Тегу з таким номером не існує!");
                Thread.Sleep(1000);
                return;
            }

            var tagToRemove = TagList.Tags[input - 1];

            Console.WriteLine($"\nВидалити тег '{tagToRemove.Name}'? (+/-)");
            var confirm = Console.ReadKey(true).KeyChar;

            if (!(confirm == '+' || confirm == '='))
            {
                Console.WriteLine("\n❌ Видалення скасовано.");
                Thread.Sleep(1000);
                return;
            }

            bool success = _editor.TryDeleteTag(input, menu, out string message);

            Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;
            Console.WriteLine($"\n{message}");
            Console.ResetColor();

            Thread.Sleep(1000);
        }
    }
}
