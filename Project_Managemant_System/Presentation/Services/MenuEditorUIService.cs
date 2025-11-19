using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Presentation.Interfaces;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Presentation.Services
{
    public class MenuEditorUIService : IMenuEditorUI
    {
        private readonly IMenuEditor _editor;
        private readonly IMenuViewer _viewer;
        private readonly ITagViewer _tagViewer;

        public MenuEditorUIService(IMenuEditor editor, IMenuViewer viewer, ITagViewer tagViewer)
        {
            _editor = editor;
            _viewer = viewer;
            _tagViewer = tagViewer;
        }

        public void AddItemUI(Menu menu)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("➕ ДОДАВАННЯ ПОЗИЦІЇ\n");
            Console.ResetColor();

            Console.Write("Назва: ");
            string name = Console.ReadLine()?.Trim() ?? "";

            Console.Write("Ціна (грн): ");
            decimal.TryParse(Console.ReadLine(), out decimal price);

            Console.Write("Собівартість (грн): ");
            decimal.TryParse(Console.ReadLine(), out decimal costPrice);

            bool success = _editor.TryAddItem(menu, name, price, costPrice, out string message);

            Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;

            Console.WriteLine("\n" + message);
            Console.ResetColor();
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        public void EditItemUI(Menu menu)
        {
            _viewer.ShowAllItems(menu);
            if (menu.items.Count == 0)
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            Console.Write("Введіть номер позиції для редагування: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index <= 0 || index > menu.items.Count)
            {
                Console.WriteLine("❌ Невірний номер!");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            var item = menu.items[index - 1];
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"✏️ РЕДАГУВАННЯ: {item.Name}\n");
            Console.ResetColor();

            Console.WriteLine("1. Назва" +
                "\n2. Ціна" +
                "\n3. Собівартість" +
                "\n0. Назад");
            Console.Write("\n👉 Ваш вибір: ");
            var choice = Console.ReadKey().KeyChar;
            Console.WriteLine();

            string? newName = null;
            decimal? newPrice = null;
            decimal? newCostPrice = null;

            switch (choice)
            {
                case '1':
                    Console.Write("\nНова назва: ");
                    newName = Console.ReadLine()?.Trim() ?? "";
                    break;
                case '2':
                    Console.Write("\nНова ціна: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal price))
                        newPrice = price;
                    break;
                case '3':
                    Console.Write("\nНова собівартість: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal cost))
                        newCostPrice = cost;
                    break;
                case '0':
                    return;
                default:
                    Console.WriteLine("❌ Невірний вибір!");
                    Console.WriteLine("\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();
                    return;
            }

            bool success = _editor.TryEditItem(item, newName, newPrice, newCostPrice, out string message);

            Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;

            Console.WriteLine("\n" + message);
            Console.ResetColor();
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        public void RemoveItemUI(Menu menu)
        {
            _viewer.ShowAllItems(menu);
            if (menu.items.Count == 0)
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            Console.Write("Введіть номер позиції для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int index))
            {
                bool success = _editor.TryRemoveItem(menu, index, out string message);

                Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;

                Console.WriteLine("\n" + message);
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n❌ Невірний номер!");
            }

            Console.ResetColor();
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        public void ChangeStatusUI(Menu menu)
        {
            _viewer.ShowAllItems(menu);
            if (menu.items.Count == 0)
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            Console.Write("Введіть номер позиції для зміни статусу: ");
            if (!int.TryParse(Console.ReadLine(), out int index) || index <= 0 || index > menu.items.Count)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("\n❌ Невірний номер!");
                Console.ResetColor();
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            var item = menu.items[index - 1];
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"✏️ ЗМІНА СТАТУСУ: {item.Name}\n");
            Console.ResetColor();

            Console.WriteLine($"1. {(item.IsBlocked ? "Розблокувати" : "Заблокувати")} позицію" +
                $"\n2. {(item.IsPriority ? "Прибрати пріоритет з позиції" : "Зробити пріоритетною позицію")}" +
                "\n0. Назад"
            );

            Console.Write("\n👉 Ваш вибір: ");
            var choiceKey = Console.ReadKey().KeyChar;
            Console.WriteLine();

            if (choiceKey == '0')
                return;

            int choice = choiceKey - '0';
            bool success = _editor.TryChangeStatus(item, choice, out string message);

            Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;

            Console.WriteLine("\n" + message);
            Console.ResetColor();
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        public void AddTagToItemUI(Menu menu)
        {
            _viewer.ShowAllItems(menu);
            if (menu.items.Count == 0)
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            Console.Write("Введіть номер позиції для додавання тегу (або 0 для виходу): ");
            if (!int.TryParse(Console.ReadLine(), out int index))
            {
                Console.WriteLine("❌ Невірний номер!");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            if (index == 0)
                return;

            if (index < 1 || index > menu.items.Count)
            {
                Console.WriteLine("❌ Невірний номер!");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            var item = menu.items[index - 1];

            while (true)
            {
                Console.Clear();
                _tagViewer.ShowAllTags($"🏷️ ДОДАВАННЯ ТЕГІВ ДО {item.Name}");

                Console.Write("\nВведіть номер тегу: ");
                if (!int.TryParse(Console.ReadLine(), out int tagIndex) ||
                    tagIndex <= 0 || tagIndex > TagList.Tags.Count)
                {
                    Console.WriteLine("❌ Невірний номер!");
                    Console.WriteLine("\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();
                    continue;
                }

                var tag = TagList.Tags[tagIndex - 1];

                bool success = _editor.TryAddTagToItem(item, tag, out string message);

                Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;

                Console.WriteLine("\n" + message);
                Console.ResetColor();

                Console.Write("\nДодати ще один тег? (+/-): ");
                var input = Console.ReadKey(true).KeyChar;

                if (input != '+' && input != '=')
                    return;
            }
        }

        public void DeleteTagFromItemUI(Menu menu)
        {
            _viewer.ShowAllItems(menu);
            if (menu.items.Count == 0)
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            Console.Write("Введіть номер позиції для видалення тегу (або 0 для виходу): ");
            if (!int.TryParse(Console.ReadLine(), out int index))
            {
                Console.WriteLine("❌ Невірний номер!");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            if (index == 0)
                return;

            if (index < 1 || index > menu.items.Count)
            {
                Console.WriteLine("❌ Невірний номер!");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            var item = menu.items[index - 1];

            if (item.Tags.Count == 0)
            {
                Console.WriteLine($"⚠️ '{item.Name}' не має тегів.");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            while (true)
            {
                Console.Clear();
                Console.WriteLine($"🏷️ Теги для '{item.Name}':");
                for (int i = 0; i < item.Tags.Count; i++)
                {
                    Console.WriteLine($"{i + 1}. {item.Tags[i]}");
                }

                Console.Write("\nВведіть номер тегу для видалення (або 0 для виходу): ");
                if (!int.TryParse(Console.ReadLine(), out int tagIndex) || tagIndex < 0 || tagIndex > item.Tags.Count)
                {
                    Console.WriteLine("❌ Невірний номер!");
                    Console.WriteLine("\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();
                    continue;
                }

                if (tagIndex == 0)
                    return;

                var tag = item.Tags[tagIndex - 1];

                Console.Write($"\nВи впевнені, що хочете видалити тег '{tag}'? (+/-): ");
                var confirm = Console.ReadKey(true).KeyChar;

                if (confirm == '+' || confirm == '=')
                {
                    bool success = _editor.TryDeleteTagFromItem(item, tagIndex - 1, out string message);

                    Console.ForegroundColor = success ? ConsoleColor.Green : ConsoleColor.Red;
                    Console.WriteLine("\n" + message);
                    Console.ResetColor();
                }

                if (item.Tags.Count == 0)
                {
                    Console.WriteLine("\n⚠️ Теги закінчилися.");
                    Console.WriteLine("\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();
                    return;
                }

                Console.Write("\nВидалити ще один тег? (+/-): ");
                var input = Console.ReadKey(true).KeyChar;
                if (input != '+' && input != '=')
                    return;
            }
        }
    }
}
