using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    internal class TagService
    {
        public static void ManageTag(Menu menu)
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
                        AddTag();
                        continue;
                    case '2':
                        EditTag(menu);
                        continue;
                    case '3':
                        DeleteTag(menu);
                        continue;
                    case '4':
                        ShowAllTags("📋 СПИСОК УСІХ ТЕГІВ:");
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

        private static void AddTag()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("➕ СТВОРЕННЯ ТЕГУ:\n");
            Console.ResetColor();

            Console.Write("\nНовий тег: ");
            string name = Console.ReadLine()?.Trim() ?? "";
            name = name.ToLower();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("\n❌ Тег не може бути порожнім!");
                Thread.Sleep(1000);
                return;
            }

            if (TagList.Tags.Any(t => t.Name.Equals(name, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("\n⚠️ Такий тег вже існує!");
                Thread.Sleep(1000);
                return;
            }

            TagList.Tags.Add(new Tag(name));

            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"\n✅ Тег '{name}' успішно додано!");
            Console.ResetColor();

            Thread.Sleep(1000);
        }
        
        private static void EditTag(Menu menu)
        {
            if (!ShowAllTags("✏️ РЕДАГУВАННЯ ТЕГІВ:")) return;

            Console.Write("\nВведіть номер тега для редагування (або 0 для виходу): ");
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

            var tagToEdit = TagList.Tags[input - 1];

            Console.Write("\nНовий варіант тега: ");
            string newName = Console.ReadLine()?.Trim() ?? "";

            if (string.IsNullOrWhiteSpace(newName))
            {
                Console.WriteLine("\n❌ Тег не може бути порожнім!");
                Thread.Sleep(1000);
                return;
            }

            if (TagList.Tags.Any(t => t.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
            {
                Console.WriteLine("\n⚠️ Такий тег вже існує!");
                Thread.Sleep(1000);
                return;
            }

            Console.WriteLine($"\nЗмінити тег '{tagToEdit.Name}' на '{newName}'? (+/-)");
            var confirm = Console.ReadKey(true).KeyChar;

            if (confirm == '+' || confirm == '=')
            {
                string oldName = tagToEdit.Name;
                tagToEdit.Name = newName.ToLower();

                foreach (MenuItem item in menu.items)
                {
                    foreach (Tag tag in item.Tags)
                    {
                        if (tag.Id.Equals(tagToEdit.Id))
                        {
                            tag.Name = tagToEdit.Name;
                        }
                    }
                }

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✅ Тег '{oldName}' успішно змінено на '{newName.ToLower()}'!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("\n❌ Редагування скасовано.");
            }

            Thread.Sleep(1000);
        }

        private static void DeleteTag(Menu menu)
        {
            if (!ShowAllTags("🗑️ ВИДАЛЕННЯ ТЕГІВ:")) return;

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

            if (confirm == '+' || confirm == '=')
            {
                foreach (MenuItem item in menu.items)
                {
                    var tagsToDelete = item.Tags
                        .Where(t => t.Id.Equals(tagToRemove.Id))
                        .ToList();

                    foreach (var tag in tagsToDelete)
                        item.Tags.Remove(tag);
                }

                TagList.Tags.Remove(tagToRemove);

                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine($"\n✅ Тег '{tagToRemove.Name}' успішно видалено!");
                Console.ResetColor();
            }
            else
            {
                Console.WriteLine("\n❌ Видалення скасовано.");
            }

            Thread.Sleep(1000);
        }

        public static bool ShowAllTags(string title)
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
