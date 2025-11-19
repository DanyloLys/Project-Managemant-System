using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Presentation.Interfaces;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    public class TagManagementUIService : ITagManagementUI
    {
        private readonly ITagViewer _viewer;
        private readonly ITagEditorUI _editor;

        public TagManagementUIService(ITagViewer viewer, ITagEditorUI editor)
        {
            _viewer = viewer;
            _editor = editor;
        }

        public void ManageTags(Menu menu)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("🏷️ УПРАВЛІННЯ ТЕГАМИ:");
                Console.ResetColor();
                Console.WriteLine("1. Створити тег" +
                    "\n2. Редагувати тег" +
                    "\n3. Видалити тег" +
                    "\n4. Переглянути теги" +
                    "\n0. Назад");

                Console.Write("\n👉 Ваш вибір: ");
                var input = Console.ReadKey().KeyChar;

                switch (input)
                {
                    case '1':
                        _editor.AddTag();
                        continue;
                    case '2':
                        _editor.EditTag(menu);
                        continue;
                    case '3':
                        _editor.DeleteTag(menu);
                        continue;
                    case '4':
                        _viewer.ShowAllTags("📋 СПИСОК УСІХ ТЕГІВ:");
                        Console.WriteLine("\nНатисніть будь-яку клавішу, щоб повернутись...");
                        Console.ReadKey();
                        continue;
                    case '0':
                        return;
                    default:
                        Console.WriteLine("❌ Невірний вибір!");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }

    }
}
