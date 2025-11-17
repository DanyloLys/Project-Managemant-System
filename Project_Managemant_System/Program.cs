using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using Project_Managemant_System.Data;
using Project_Managemant_System.Models;
using Project_Managemant_System.Services;

namespace Project_Managemant_System
{
    internal class Program // Раніше: Menu_Program
    {
        [DllImport("kernel32.dll", ExactSpelling = true)]
        private static extern IntPtr GetConsoleWindow();
        [DllImport("user32.dll", SetLastError = true)]
        private static extern int GetWindowLong(IntPtr hWnd, int nIndex);
        [DllImport("user32.dll")]
        private static extern int SetWindowLong(IntPtr hWnd, int nIndex, int dwNewLong);

        private const int GWL_STYLE = -16;
        private const int WS_SIZEBOX = 0x00040000;

        static void LockConsoleResize() // Заборона зміни розміру вікна  (Але воно чогось не працює потім зроблю)
        {
            IntPtr handle = GetConsoleWindow();
            int style = GetWindowLong(handle, GWL_STYLE);
            style &= ~WS_SIZEBOX;
            SetWindowLong(handle, GWL_STYLE, style);
        }

        // Об’єкти класів
        static Menu menu = new Menu();
        static Receipt currentReceipt = new Receipt();

        static void Main(string[] args)
        {
            menu = DataRepository.LoadFromJson<Menu>("data/menu.json");
            currentReceipt = DataRepository.LoadFromJson<Receipt>("data/currentReceipt.json");
            ReceiptList.AllReceipts = DataRepository.LoadFromJson<List<Receipt>>("data/receiptList.json");
            UsersList.AllWaiters = DataRepository.LoadFromJson<List<Waiter>>("data/waiters.json");
            TagList.Tags = DataRepository.LoadFromJson<List<Tag>>("data/tags.json");
            
            Console.Title = "💠 Система управління замовленнями";
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;
            LockConsoleResize();

            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔═══════════════════════════════════════════════════╗");
                Console.WriteLine("║       💠 СИСТЕМА УПРАВЛІННЯ ЗАМОВЛЕННЯМИ 💠       ║");
                Console.WriteLine("╠═══════════════════════════════════════════════════╣");
                Console.WriteLine("║   1. Меню                                         ║");
                Console.WriteLine("║   2. Поточне замовлення                           ║");
                Console.WriteLine("║   3. Історія чеків                                ║");
                Console.WriteLine("║   4. Редагувати чек                               ║");
                Console.WriteLine("║   5. Створити чек                                 ║");
                Console.WriteLine("║   6. Управління меню                              ║");
                Console.WriteLine("║   7. Статистика                                   ║");
                Console.WriteLine("║   8. Статистика по столикам                       ║");
                Console.WriteLine("║   9. Керування офіціантами                        ║");
                Console.WriteLine("║  10. Керування тегами меню                        ║");
                Console.WriteLine("║  11. Статистика по позиціям меню                  ║");
                Console.WriteLine("║  12. Статистика по офіціантам                     ║");
                Console.WriteLine("║   0. Вихід                                        ║");
                Console.WriteLine("╚═══════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.Write("\n👉 Оберіть пункт меню: ");
                string input = Console.ReadLine();

                Console.Clear();

                switch (input)
                {
                    case "1":
                        MenuManager.ShowMenu(menu, currentReceipt);
                        break;
                    case "2":
                        ReceiptService.ShowOrder(currentReceipt, "🧾 ПОТОЧНЕ ЗАМОВЛЕННЯ:");
                        break;
                    case "3":
                        ReceiptService.ShowHistory();
                        break;
                    case "4":
                        ReceiptService.EditReceipt();
                        break;
                    case "5":
                        if (ReceiptService.CreateReceipt(currentReceipt, WaiterService.ChooseWaiter())) currentReceipt = new Receipt();
                        break;
                    case "6":
                        MenuManager.ManageMenu(menu);
                        break;
                    case "7":
                        StatiscticService.ShowStatistic(StatiscticService.ChousePeriod());
                        break;
                    case "8":
                        StatiscticService.ShowTableStatistic(StatiscticService.ChousePeriod());
                        break;
                    case "9":
                        WaiterService.ActionsWithWaiters();
                        break;
                    case "10":
                        TagService.ManageTag(menu);
                        break;
                    case "11":
                        StatiscticService.MenuItemStatistic(StatiscticService.ChousePeriod(), menu);
                        break;
                    case "12":
                        StatiscticService.WaiterStatistic(StatiscticService.ChousePeriod(), WaiterService.ChooseWaiter());
                        break;
                    case "0":
                        DataRepository.SaveToJson(menu, "data/menu.json");
                        DataRepository.SaveToJson(currentReceipt, "data/currentReceipt.json");
                        DataRepository.SaveToJson(ReceiptList.AllReceipts, "data/receiptList.json");
                        DataRepository.SaveToJson(UsersList.AllWaiters, "data/waiters.json");
                        DataRepository.SaveToJson(TagList.Tags, "data/tags.json");

                        exit = true;
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("🔚 Вихід з програми...");
                        Console.ResetColor();
                        Thread.Sleep(1000);
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("❌ Невірний вибір. Спробуйте ще раз!");
                        Console.ResetColor();
                        Thread.Sleep(1500);
                        break;
                }
            }
        }
    }
}
