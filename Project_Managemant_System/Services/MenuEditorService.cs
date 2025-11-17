using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    class MenuEditorService : IMenuEditor
    {
        private readonly IMenuViewer _viewer;
        private readonly ITagViewer _tagViewer;

        public MenuEditorService(IMenuViewer viewer, ITagViewer tagViewer)
        {
            _viewer = viewer;
            _tagViewer = tagViewer;
        }

        public void AddItem(Menu menu) 
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("➕ ДОДАВАННЯ ПОЗИЦІЇ\n");
            Console.ResetColor();

            Console.Write("Назва: ");
            string name = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("❌ Назва не може бути порожньою!");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            if (menu.items.Exists(i => i.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("❌ Позиція з такою назвою вже існує!");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            Console.Write("Ціна (грн): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal price) || price <= 0)
            {
                Console.WriteLine("❌ Невірна ціна!");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            Console.Write("Собівартість (грн): ");
            if (!decimal.TryParse(Console.ReadLine(), out decimal costPrice) || costPrice < 0)
            {
                Console.WriteLine("❌ Невірна собівартість!");
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return;
            }

            menu.items.Add(new MenuItem(name, price, costPrice));
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ Позицію '{name}' успішно додано!");
            Console.ResetColor();
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        public void EditItem(Menu menu) 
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

            switch (choice)
            {
                case '1':
                    Console.Write("\nНова назва: ");
                    string newName = Console.ReadLine()?.Trim() ?? "";
                    if (!string.IsNullOrWhiteSpace(newName))
                    {
                        item.Name = newName;
                        Console.WriteLine("✅ Назву оновлено!");
                    }
                    else
                        Console.WriteLine("❌ Назва не може бути порожньою!");
                    break;
                case '2':
                    Console.Write("\nНова ціна: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newPrice) && newPrice > 0)
                    {
                        item.Price = newPrice;
                        Console.WriteLine("✅ Ціну оновлено!");
                    }
                    else
                        Console.WriteLine("❌ Невірна ціна!");
                    break;
                case '3':
                    Console.Write("\nНова собівартість: ");
                    if (decimal.TryParse(Console.ReadLine(), out decimal newCost) && newCost >= 0)
                    {
                        item.CostPrice = newCost;
                        Console.WriteLine("✅ Собівартість оновлено!");
                    }
                    else
                        Console.WriteLine("❌ Невірна собівартість!");
                    break;
                case '0':
                    return;

                default:
                    Console.WriteLine("❌ Невірний вибір!");
                    break;
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
        public void RemoveItem(Menu menu) 
        {
            _viewer.ShowAllItems(menu);
            if (menu.items.Count == 0) 
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return; 
            }

            Console.Write("Введіть номер позиції для видалення: ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= menu.items.Count)
            {
                menu.items.RemoveAt(index - 1);
                Console.WriteLine("🗑️ Позицію видалено!");
            }
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
        public void ChangeStatus(Menu menu) 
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
                Console.WriteLine("❌ Невірний номер!");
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
            var choice = Console.ReadKey().KeyChar;

            switch (choice)
            {
                case '1':
                    item.IsBlocked = !item.IsBlocked;
                    Console.WriteLine(item.IsBlocked ? "\n🚫 Позицію заблоковано." : "\n✅ Позицію розблоковано.");
                    break;
                case '2':
                    item.IsPriority = !item.IsPriority;
                    Console.WriteLine(item.IsPriority ? "\n⭐ Позицію зроблено пріоритетною." : "\n⚪ Пріоритет знято.");
                    break;
                case '0':
                    return;
                default:
                    Console.WriteLine("\n❌ Невірний вибір!");
                    break;
            }
            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }
        public void AddTagToItem(Menu menu) 
        {
            _viewer.ShowAllItems(menu);
            if (menu.items.Count == 0) 
            {
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return; 
            }

            Console.Write("Введіть номер позиції для додавання тегу (або 0 для виходу): ");

            var inputIndex = Console.ReadLine();

            if (!int.TryParse(inputIndex, out int index))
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

                if (!item.Tags.Any(t => t.Id == tag.Id))
                {
                    item.Tags.Add(tag);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"➕ Тег '{tag}' додано!");
                    Console.ResetColor();
                }
                else
                {
                    Console.WriteLine($"⚠️ Тег '{tag}' вже додано!");
                }

                Console.Write("\nДодати ще один тег? (+/-).");
                var input = Console.ReadKey(true).KeyChar;

                if (input != '+' && input != '=')
                    return;
            }
        }
        public void DeleteTagFromItem(Menu menu) 
        {
            _viewer.ShowAllItems(menu);
            if (menu.items.Count == 0) {
                Console.WriteLine("\nНатисніть будь-яку клавішу...");
                Console.ReadKey();
                return; 
            }

            Console.Write("Введіть номер позиції для видалення тегу (або 0 для виходу): ");

            var inputIndex = Console.ReadLine();

            if (!int.TryParse(inputIndex, out int index))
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
                    item.Tags.Remove(tag);
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.WriteLine($"\n✅ Тег '{tag}' видалено!");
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
