using System;
using System.Text;
using System.Threading;
using Project_Managemant_System.Models;
using Project_Managemant_System.Services;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Data;

namespace Project_Managemant_System
{
    internal class Program
    {
        static Menu menu = new Menu();
        static Receipt currentReceipt = new Receipt();

        static void Main(string[] args)
        {
            // Завантаження даних
            menu = DataRepository.LoadFromJson<Menu>("data/menu.json");
            currentReceipt = DataRepository.LoadFromJson<Receipt>("data/currentReceipt.json");
            ReceiptList.AllReceipts = DataRepository.LoadFromJson<List<Receipt>>("data/receiptList.json");
            UsersList.AllWaiters = DataRepository.LoadFromJson<List<Waiter>>("data/waiters.json");
            TagList.Tags = DataRepository.LoadFromJson<List<Tag>>("data/tags.json");

            Console.Title = "💠 Система управління замовленнями";
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;

            // Сервіси
            IOrderControl orderControl = new OrderControlService();
            IOrderManagementUI orderUI = new OrderManagementUIService(orderControl);
            IReceiptCalculator receiptCalc = new ReceiptCalculatorService();
            IReceiptViewer receiptViewer = new ReceiptViewerService(receiptCalc);
            IReceiptWaiter receiptWaiter = new ReceiptWaiterService(receiptViewer, receiptCalc, orderUI);

            IMenuViewer menuViewer = new MenuViewerService(receiptWaiter);
            ITagViewer tagViewer = new TagViewerService();
            IMenuEditor menuEditor = new MenuEditorService(menuViewer, tagViewer);
            IMenuManagementUI menuUI = new MenuManagementUIService(menuEditor, menuViewer);

            ITagEditor tagEditor = new TagEditorService(tagViewer);
            ITagManagementUI tagUI = new TagManagementUIService(tagViewer, tagEditor);

            IWaiterManagement waiterService = new WaiterAdminService();
            IWaiterAdminUI waiterUI = new WaiterAdminUIService(waiterService);

            IStatisticBase statBase = new StatisticBaseService();
            IStatisticManagement statAdmin = new StatisticAdminService(statBase, menuViewer);
            IWaiterStatisticSelf statWaiter = new StatisticWaiterSelfService(statBase);

            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════╗");
                Console.WriteLine("║     💠 СИСТЕМА УПРАВЛІННЯ ЗАМОВЛЕННЯМИ 💠    ║");
                Console.WriteLine("╠══════════════════════════════════════════════╣");
                Console.ResetColor();
                
                Console.ForegroundColor = ConsoleColor.DarkCyan;
                Console.WriteLine("║                                              ║");
                Console.WriteLine("╠══════════════════ ОФІЦІАНТ ══════════════════╣");
                Console.WriteLine("║                                              ║");
                Console.WriteLine("║ 1.  Зробити замовлення                       ║");
                Console.WriteLine("║ 2.  Поточне замовлення                       ║");
                Console.WriteLine("║ 3.  Створити чек                             ║");
                Console.WriteLine("║ 4.  Редагувати чек                           ║");
                Console.WriteLine("║ 5.  Історія чеків                            ║");
                Console.WriteLine("║                                              ║");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╠════════════════════ КУХАР ═══════════════════╣");
                Console.WriteLine("║                                              ║");
                Console.WriteLine("║ 6.  Управління меню                          ║");
                Console.WriteLine("║ 7.  Управління тегами                        ║");
                Console.WriteLine("║                                              ║");
                Console.ResetColor();

                Console.ForegroundColor = ConsoleColor.Blue;
                Console.WriteLine("╠════════════════ АДМІНІСТРАТОР ═══════════════╣");
                Console.WriteLine("║                                              ║");
                Console.WriteLine("║ 8.  Статистика загальна                      ║");
                Console.WriteLine("║ 9.  Статистика по столиках                   ║");
                Console.WriteLine("║ 10. Статистика по позиціям меню              ║");
                Console.WriteLine("║ 11. Статистика по офіціантах                 ║");
                Console.WriteLine("║ 12. Керування офіціантами                    ║");
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("║                                              ║");
                Console.WriteLine("║ 0. Вихід                                     ║");
                Console.WriteLine("╚══════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.Write("\n👉 Оберіть пункт меню: ");
                string input = Console.ReadLine();
                Console.Clear();

                switch (input)
                {
                    // Офіціант
                    case "1":
                        menuViewer.ShowMenu(menu, currentReceipt);
                        break;
                    case "2":
                        receiptWaiter.ShowOrder(currentReceipt, "🧾 ПОТОЧНЕ ЗАМОВЛЕННЯ:");
                        break;
                    case "3":
                        if (receiptWaiter.CreateReceipt(currentReceipt, waiterUI.ChooseWaiterUI()))
                            currentReceipt = new Receipt();
                        break;
                    case "4":
                        receiptWaiter.EditReceipt();
                        break;
                    case "5":
                        receiptWaiter.ShowHistory();
                        break;

                    // Кухар
                    case "6":
                        menuUI.ManageMenu(menu);
                        break;
                    case "7":
                        tagUI.ManageTags(menu);
                        break;

                    // Адміністратор
                    case "8":
                        statAdmin.ShowStatistic(statAdmin.ChousePeriod());
                        break;
                    case "9":
                        statAdmin.ShowTableStatistic(statAdmin.ChousePeriod());
                        break;
                    case "10":
                        statAdmin.MenuItemStatistic(statAdmin.ChousePeriod(), menu);
                        break;
                    case "11":
                        statAdmin.WaiterStatistic(statAdmin.ChousePeriod(), waiterUI.ChooseWaiterUI());
                        break;
                    case "12":
                        waiterUI.ActionsWithWaiters();
                        break;

                    case "0":
                        // Збереження даних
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
