using System;
using System.Text;
using System.Threading;
using Project_Managemant_System.Models;
using Project_Managemant_System.Services;
using Project_Managemant_System.Interfaces;
using Presentation.Interfaces;
using Presentation.Services;
using BusinessLogic.Interfaces;
using BusinessLogic.Services;

namespace Project_Managemant_System
{
    internal class Program
    {
        static Menu menu = new Menu();
        static Receipt currentReceipt = new Receipt();

        static void Main(string[] args)
        {
            IDataService dataService = new DataService();

            // Завантаження даних
            menu = dataService.Load<Menu>("../data/menu.json");
            currentReceipt = dataService.Load<Receipt>("../data/currentReceipt.json");
            ReceiptList.AllReceipts = dataService.Load<List<Receipt>>("../data/receiptList.json");
            UsersList.AllWaiters = dataService.Load<List<Waiter>>("../data/waiters.json");
            TagList.Tags = dataService.Load<List<Tag>>("../data/tags.json");

            Console.Title = "💠 Система управління замовленнями";
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;

            // Сервіси
            IOrderControl orderControl = new OrderControlService();
            IOrderManagementUI orderUI = new OrderManagementUIService(orderControl);

            IReceiptCalculator receiptCalc = new ReceiptCalculatorService();
            IReceiptViewer receiptViewer = new ReceiptViewerService(receiptCalc);
            IReceiptWaiter receiptWaiter = new ReceiptWaiterService(receiptCalc);
            IReceiptWaiterUI receiptWaiterUI = new ReceiptWaiterUIServices(receiptWaiter, receiptViewer, orderUI);

            IMenuViewer menuViewer = new MenuViewerService(receiptWaiter);
            ITagViewer tagViewer = new TagViewerService();
            IMenuEditor menuEditor = new MenuEditorService();

            IMenuEditorUI menuEditorUI = new MenuEditorUIService(menuEditor, menuViewer, tagViewer);
            IMenuManagementUI menuUI = new MenuManagementUIService(menuEditorUI);

            ITagEditor tagEditor = new TagEditorService();
            ITagEditorUI tagEditorUI = new TagEditorUIService(tagViewer, tagEditor);
            ITagManagementUI tagUI = new TagManagementUIService(tagViewer, tagEditorUI);

            IWaiterManagement waiterService = new WaiterAdminService();
            IWaiterAdminUI waiterUI = new WaiterAdminUIService(waiterService);

            IStatisticBase statBase = new StatisticBaseService();
            IStatisticBaseUI statBaseUI = new StatisticBaseUIService(statBase);

            IStatisticManagement statAdmin = new StatisticAdminService();
            IStatisticManagementUI statAdminUI = new StatisticAdminUIService(statBase, menuViewer, statAdmin, statBaseUI);

            IWaiterStatisticSelf statWaiter = new StatisticWaiterSelfService(statBaseUI);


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
                        receiptWaiterUI.ShowOrder(currentReceipt, "🧾 ПОТОЧНЕ ЗАМОВЛЕННЯ:");
                        break;
                    case "3":
                        if (receiptWaiterUI.CreateReceipt(currentReceipt, waiterUI.ChooseWaiterUI()))
                            currentReceipt = new Receipt();
                        break;
                    case "4":
                        receiptWaiterUI.EditReceipt();
                        break;
                    case "5":
                        receiptWaiterUI.ShowHistory();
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
                        statAdminUI.ShowStatistic(statBaseUI.ChousePeriod());
                        break;
                    case "9":
                        statAdminUI.ShowTableStatistic(statBaseUI.ChousePeriod());
                        break;
                    case "10":
                        statAdminUI.MenuItemStatistic(statBaseUI.ChousePeriod(), menu);
                        break;
                    case "11":
                        statBaseUI.WaiterStatisticUI(statBaseUI.ChousePeriod(), waiterUI.ChooseWaiterUI());
                        break;
                    case "12":
                        waiterUI.ActionsWithWaiters();
                        break;

                    case "0":
                        // Збереження даних
                        dataService.Save(menu, "../data/menu.json");
                        dataService.Save(currentReceipt, "../data/currentReceipt.json");
                        dataService.Save(ReceiptList.AllReceipts, "../data/receiptList.json");
                        dataService.Save(UsersList.AllWaiters, "../data/waiters.json");
                        dataService.Save(TagList.Tags, "../data/tags.json");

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
