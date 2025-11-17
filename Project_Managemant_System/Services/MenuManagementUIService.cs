using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    public class MenuManagementUIService : IMenuManagementUI
    {
        private readonly IMenuEditor _editor;
        private readonly IMenuViewer _viewer;

        public MenuManagementUIService(IMenuEditor editor, IMenuViewer viewer)
        {
            _editor = editor;
            _viewer = viewer;
        }

        public void ManageMenu(Menu menu)
        {
            bool back = false;
            while (!back)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("⚙️ УПРАВЛІННЯ МЕНЮ:");
                Console.ResetColor();
                Console.WriteLine("1. Додати позицію");
                Console.WriteLine("2. Редагувати позицію");
                Console.WriteLine("3. Видалити позицію");
                Console.WriteLine("4. Змінити статус позиції");
                Console.WriteLine("5. Додати тег для позиції");
                Console.WriteLine("6. Видалити тег з позиції");
                Console.WriteLine("0. Назад");

                Console.Write("\n👉 Ваш вибір: ");
                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                        _editor.AddItem(menu);
                        break;
                    case "2":
                        _editor.EditItem(menu);
                        break;
                    case "3":
                        _editor.RemoveItem(menu);
                        break;
                    case "4":
                        _editor.ChangeStatus(menu);
                        break;
                    case "5":
                        _editor.AddTagToItem(menu);
                        break;
                    case "6":
                        _editor.DeleteTagFromItem(menu);
                        break;
                    case "0":
                        back = true;
                        break;
                    default:
                        Console.WriteLine("❌ Невірний вибір!");
                        Thread.Sleep(1000);
                        break;
                }
            }
        }
    }

}
