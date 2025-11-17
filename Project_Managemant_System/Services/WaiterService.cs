using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    internal class WaiterService
    {
        public static Waiter? ChooseWaiter() 
        {
            while (true)
            {
                Console.Clear();

                if (UsersList.AllWaiters.Count == 0)
                {
                    Console.WriteLine("❌ В цьому закладі немає офіціантів.");
                    Console.ReadKey();
                    return null;
                }

                Console.WriteLine("Оберіть офіціанта (або 0 для виходу):\n");

                int i = 1;
                foreach (Waiter waiter in UsersList.AllWaiters)
                { 
                    Console.WriteLine($"{i++}. {waiter.Name}");
                }

                Console.Write("\n👉 Ваш вибір: ");
                if (int.TryParse(Console.ReadLine(), out int input))
                {
                    if (input == 0)
                        return null;

                    if (input >= 1 && input <= UsersList.AllWaiters.Count)
                    {
                        return UsersList.AllWaiters[input - 1];
                    }
                    else
                    {
                        Console.WriteLine("❌ Офіціанта з таким номером не існує.");
                        Console.ReadKey();
                    }
                }
                else
                {
                    Console.WriteLine("❌ Некоректне введення. Спробуйте ще раз.");
                    Console.ReadKey();
                }
            }
        }

        public static void CreateWaiter()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("🤵 Додавання нового офіціанта\n" +
                    "1. Додати нового офіціанта\n" +
                    "0. Вихід\n");

                Console.Write("👉 Ваш вибір: ");
                var key = Console.ReadKey();

                if (key.KeyChar == '0')
                {
                    Console.WriteLine("\nНатисніть будь-яку клавішу, щоб вийти...");
                    Console.ReadKey();
                    break;
                }
                else if (key.KeyChar == '1')
                {
                    Console.Write("\nВведіть ім’я офіціанта: ");
                    string? name = Console.ReadLine();

                    if (!string.IsNullOrWhiteSpace(name))
                    {
                        UsersList.AllWaiters.Add(new Waiter(name.Trim()));
                        Console.WriteLine($"\n✅ Офіціанта '{name.Trim()}' успішно додано!");
                    }
                    else
                    {
                        Console.WriteLine("\n❌ Ім’я не може бути порожнім!");
                    }

                    Console.WriteLine("\nНатисніть будь-яку клавішу, щоб продовжити...");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("\n❌ Некоректний вибір. Використовуйте 1 або 0.");
                    Console.ReadKey();
                }
            }
        }

        private static bool PrintAllWaiters()
        {
            if (UsersList.AllWaiters.Count == 0)
            {
                Console.WriteLine("⚠️ У цьому закладі ще немає офіціантів.");
                Console.ReadKey();
                return false;
            }

            Console.Clear();
            int i = 0;
            foreach (Waiter waiter in UsersList.AllWaiters)
            {
                Console.WriteLine($"{++i}. {waiter.Name} (ID: {waiter.Id.ToString().Substring(0, 5)}...)");
            }
            return true;
        }

        public static void EditWaiter()
        {
            if (!PrintAllWaiters())
            {
                return;
            }

            while (true)
            {
                Console.WriteLine("\n✏️ Оберіть офіціанта для редагування (або 0 для виходу):");
                Console.Write("\n👉 Ваш вибір: ");

                if (!int.TryParse(Console.ReadLine(), out int input))
                {
                    Console.WriteLine("\n❌ Некоректний вибір.");
                    Console.ReadKey();
                    continue;
                }

                if (input == 0)
                {
                    Console.WriteLine("\n🔙 Натисніть будь-яку клавішу, щоб вийти...");
                    Console.ReadKey();
                    break;
                }

                if (input < 1 || input > UsersList.AllWaiters.Count)
                {
                    Console.WriteLine("\n❌ Немає офіціанта з таким номером.");
                    Console.ReadKey();
                    continue;
                }
                
                var selectedWaiter = UsersList.AllWaiters[input - 1];
                Console.WriteLine($"\nВведіть нове ім’я для офіціанта '{selectedWaiter.Name}':");
                string? name = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(name))
                {
                    Console.WriteLine("\n❌ Ім’я не може бути порожнім!");
                    Console.ReadKey();
                    continue;
                }

                selectedWaiter.Name = name.Trim();
                Console.WriteLine($"\n✅ Ім’я оновлено: {selectedWaiter.Name}");
                Console.ReadKey();

                Console.WriteLine("\nВідредагувати ще одного офіціанта? (+/-)");
                char choice = Console.ReadKey(true).KeyChar;

                if (choice == '+' || choice == '=')
                {
                    Console.Clear();
                    if (!PrintAllWaiters())
                        break;
                    continue;
                }

                break;
            }
        }

        public static void DeleteWaiter()
        {
            if (!PrintAllWaiters())
            {
                return;
            }

            while (true)
            {
                Console.WriteLine("\n✏️ Оберіть офіціанта для видалення (або 0 для виходу):");
                Console.Write("\n👉 Ваш вибір: ");

                if (!int.TryParse(Console.ReadLine(), out int input))
                {
                    Console.WriteLine("\n❌ Некоректний вибір.");
                    Console.ReadKey();
                    continue;
                }

                if (input == 0)
                {
                    Console.WriteLine("\n🔙 Натисніть будь-яку клавішу, щоб вийти...");
                    Console.ReadKey();
                    break;
                }

                if (input < 1 || input > UsersList.AllWaiters.Count)
                {
                    Console.WriteLine("\n❌ Немає офіціанта з таким номером.");
                    Console.ReadKey();
                    continue;
                }

                var selectedWaiter = UsersList.AllWaiters[input - 1];

                Console.WriteLine($"\nВи впевнені, що хочете видалити офіціанта '{selectedWaiter.Name}'? (+/-)");

                char choice = Console.ReadKey(true).KeyChar;

                if (choice != '+' && choice != '=')
                {
                    Console.WriteLine("\n❎ Видалення скасовано.");
                    Console.ReadKey();
                    break;
                }

                UsersList.AllWaiters.Remove(selectedWaiter);
                Console.WriteLine($"\n✅ Офіціанта '{selectedWaiter.Name}' видалено!");
                Console.ReadKey();

                Console.WriteLine("\nВидалити ще одного офіціанта? (+/-)");
                choice = Console.ReadKey(true).KeyChar;

                if (choice == '+' || choice == '=')
                {
                    Console.Clear();
                    if (!PrintAllWaiters())
                        break;
                    continue;
                }

                break;
            }
        }

        public static void ActionsWithWaiters()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("🤵 КЕРУВАННЯ ОФІЦІАНТАМИ:");
                Console.WriteLine("Оберіть дію:\n" +
                    "1. Додати нового офіціанта.\n" +
                    "2. Редагувати офіціанта.\n" +
                    "3. Видалити офіціанта.\n" +
                    "0. Вихід.\n");
                Console.Write("\n👉 Ваш вибір: ");

                if (int.TryParse(Console.ReadLine(), out int input))
                {
                    switch (input)
                    {
                        case 1:
                            CreateWaiter();
                            break;
                        case 2:
                            EditWaiter();
                            break;
                        case 3:
                            DeleteWaiter();
                            break;
                        case 0:
                            return;
                        default:
                            Console.WriteLine("\n❌ Некоректний вибір!");
                            Console.ReadKey();
                            break;
                    }
                }
                else
                {
                    Console.WriteLine("\n❌ Некоректний вибір! Введіть число.");
                    Console.ReadKey();
                }
            }
        }



    }
}
