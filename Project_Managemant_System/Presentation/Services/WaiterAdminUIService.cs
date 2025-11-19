using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    public class WaiterAdminUIService : IWaiterAdminUI
    {
        private readonly IWaiterManagement _service;

        public WaiterAdminUIService(IWaiterManagement service)
        {
            _service = service;
        }

        public bool PrintAllWaiters()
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
        public void ActionsWithWaiters()
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("🤵 КЕРУВАННЯ ОФІЦІАНТАМИ:");
                Console.ResetColor();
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
                            CreateWaiterUI();
                            break;
                        case 2:
                            EditWaiterUI();
                            break;
                        case 3:
                            DeleteWaiterUI();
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
        public void CreateWaiterUI()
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

                    try
                    {
                        var waiter = _service.CreateWaiter(name!);
                        Console.WriteLine($"\n✅ Офіціанта '{waiter.Name}' успішно додано!");
                    }
                    catch (ArgumentException ex)
                    {
                        Console.WriteLine($"\n❌ {ex.Message}");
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
        public Waiter? ChooseWaiterUI()
        {
            while (true)
            {
                Console.Clear();
                var waiters = _service.GetAllWaiters();
                if (waiters.Count == 0)
                {
                    Console.WriteLine("❌ В цьому закладі немає офіціантів.");
                    Console.ReadKey();
                    return null;
                }

                Console.WriteLine("Оберіть офіціанта (або 0 для виходу):\n");

                for (int i = 0; i < waiters.Count; i++)
                    Console.WriteLine($"{i + 1}. {waiters[i].Name}");

                Console.Write("\n👉 Ваш вибір: ");
                if (int.TryParse(Console.ReadLine(), out int input))
                {
                    if (input == 0)
                        return null;

                    var waiter = _service.GetWaiter(input - 1);
                    if (waiter != null)
                        return waiter;

                    Console.WriteLine("❌ Офіціанта з таким номером не існує.");
                    Console.ReadKey();
                }
                else
                {
                    Console.WriteLine("❌ Некоректне введення. Спробуйте ще раз.");
                    Console.ReadKey();
                }
            }
        }
        public void EditWaiterUI()
        {
            if (!PrintAllWaiters())
                return;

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

                var waiterIndex = input - 1;

                Console.WriteLine($"\nВведіть нове ім’я для офіціанта '{UsersList.AllWaiters[waiterIndex].Name}':");
                string? name = Console.ReadLine();

                if (!_service.EditWaiter(waiterIndex, name))
                {
                    Console.WriteLine("\n❌ Помилка: некоректне ім’я.");
                    Console.ReadKey();
                    continue;
                }

                Console.WriteLine($"\n✅ Ім’я оновлено: {UsersList.AllWaiters[waiterIndex].Name}");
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
        public void DeleteWaiterUI()
        {
            if (!PrintAllWaiters())
                return;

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

                int waiterIndex = input - 1;
                var selected = UsersList.AllWaiters[waiterIndex];

                Console.WriteLine($"\nВи впевнені, що хочете видалити офіціанта '{selected.Name}'? (+/-)");

                char choice = Console.ReadKey(true).KeyChar;

                if (choice != '+' && choice != '=')
                {
                    Console.WriteLine("\n❎ Видалення скасовано.");
                    Console.ReadKey();
                    break;
                }

                if (_service.DeleteWaiter(waiterIndex))
                {
                    Console.WriteLine($"\n✅ Офіціанта '{selected.Name}' видалено!");
                }
                else
                {
                    Console.WriteLine("\n❌ Помилка видалення.");
                }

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

    }
}
