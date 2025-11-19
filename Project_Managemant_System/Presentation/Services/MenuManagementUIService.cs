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
    public class MenuManagementUIService : IMenuManagementUI
    {
        private readonly IMenuEditorUI _editorUI;

        public MenuManagementUIService(IMenuEditorUI editorUI)
        {
            _editorUI = editorUI;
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
                        _editorUI.AddItemUI(menu);
                        break;
                    case "2":
                        _editorUI.EditItemUI(menu);
                        break;
                    case "3":
                        _editorUI.RemoveItemUI(menu);
                        break;
                    case "4":
                        _editorUI.ChangeStatusUI(menu);
                        break;
                    case "5":
                        _editorUI.AddTagToItemUI(menu);
                        break;
                    case "6":
                        _editorUI.DeleteTagFromItemUI(menu);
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
