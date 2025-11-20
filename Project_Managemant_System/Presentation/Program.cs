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
using Presentation.Managers;
using System.Data;

namespace Project_Managemant_System
{
    internal class Program
    {
        static Menu menu = new Menu();
        static Receipt currentReceipt = new Receipt();

        static async Task Main(string[] args)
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

            // Авторизація Roles:
            // Cook, login: cook; password: c-pass
            // Waiter, login: waiter; password: w-pass
            // Manager, login: manager; password: m-pass
            // Admin login: admin; password: admin-pass
            var authService = new AuthService("https://localhost:7030/");
            var authUI = new AuthUIService(authService);

            while (true)
            {
                string token = null;
                string role = null;

                while (true)
                {
                    Console.Clear();
                    token = await authUI.LoginAsync();

                    if (token != null)
                    {
                        Console.ForegroundColor = ConsoleColor.Green;
                        Console.WriteLine("\n✅ Авторизація успішна!");
                        Thread.Sleep(1000);
                        Console.ResetColor();

                        role = authService.GetUserRole(token);
                        break;
                    }

                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.WriteLine("\n❌ Невдалий логін або пароль.");
                    Thread.Sleep(1000);
                    Console.ResetColor();

                    Console.Write("\nНатисніть будь-яку клавішу щоб спробувати ще раз (або 0 для виходу):");
                    var key = Console.ReadKey();

                    if (key.KeyChar == '0')
                    {
                        Console.WriteLine("\n🔚 Завершення програми...");
                        Thread.Sleep(1000);
                        return;
                    }

                    Console.WriteLine();
                }

                bool logout = false;

                bool CanSee(string requiredRole)
                {
                    if (role == "Admin") return true;
                    if (role == requiredRole) return true;
                    return false;
                }

                while (!logout)
                {
                    Console.Clear();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("╔══════════════════════════════════════════════╗");
                    Console.WriteLine("║     💠 СИСТЕМА УПРАВЛІННЯ ЗАМОВЛЕННЯМИ 💠    ║");
                    Console.WriteLine("╠══════════════════════════════════════════════╣");
                    Console.ResetColor();

                    Console.ForegroundColor = ConsoleColor.DarkCyan;
                    Console.WriteLine("║                                              ║");
                    Console.ResetColor();

                    bool waiter = CanSee("Waiter");
                    bool cook = CanSee("Cook");
                    bool manager = CanSee("Manager");
                    bool admin = CanSee("Admin");

                    if (waiter)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("╠══════════════════ ОФІЦІАНТ ══════════════════╣");
                        Console.WriteLine("║                                              ║");
                        Console.WriteLine("║ 1.  Зробити замовлення                       ║");
                        Console.WriteLine("║ 2.  Поточне замовлення                       ║");
                        Console.WriteLine("║ 3.  Створити чек                             ║");
                    }

                    if (waiter || cook)
                    {
                        Console.ForegroundColor = ConsoleColor.DarkCyan;
                        Console.WriteLine("║ 4.  Редагувати чек                           ║");
                        Console.ResetColor();
                    }

                    if (cook)
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("║                                              ║");
                        Console.WriteLine("╠════════════════════ КУХАР ═══════════════════╣");
                        Console.WriteLine("║                                              ║");
                        Console.WriteLine("║ 6.  Управління меню                          ║");
                        Console.WriteLine("║ 7.  Управління тегами                        ║");
                        Console.ResetColor();
                    }

                    if (manager)
                    {
                        Console.ForegroundColor = ConsoleColor.Blue;
                        Console.WriteLine("║                                              ║");
                        Console.WriteLine("╠════════════════ АДМІНІСТРАТОР ═══════════════╣");
                        Console.WriteLine("║                                              ║");
                        Console.WriteLine("║ 8.  Статистика загальна                      ║");
                        Console.WriteLine("║ 9.  Статистика по столиках                   ║");
                        Console.WriteLine("║ 10. Статистика по позиціям меню              ║");
                        Console.WriteLine("║ 11. Статистика по офіціантах                 ║");
                        Console.WriteLine("║ 12. Керування офіціантами                    ║");
                        Console.ResetColor();
                    }

                    if (role == "Admin")
                    {
                        Console.ForegroundColor = ConsoleColor.Cyan;
                        Console.WriteLine("║                                              ║");
                        Console.WriteLine("║ 13. Керування користувачами                  ║");
                        Console.ResetColor();
                    }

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
                            if (!waiter) { AccessDenied(); break; }
                            menuViewer.ShowMenu(menu, currentReceipt);
                            break;

                        case "2":
                            if (!waiter) { AccessDenied(); break; }
                            receiptWaiterUI.ShowOrder(currentReceipt, "🧾 ПОТОЧНЕ ЗАМОВЛЕННЯ:");
                            break;

                        case "3":
                            if (!waiter) { AccessDenied(); break; }
                            if (receiptWaiterUI.CreateReceipt(currentReceipt, waiterUI.ChooseWaiterUI()))
                                currentReceipt = new Receipt();
                            break;

                        // Офіціант і Кухар
                        case "4":
                            if (!waiter && !cook)
                            {
                                AccessDenied();
                                break;
                            }
                            receiptWaiterUI.EditReceipt();
                            break;

                        case "5":
                            if (!waiter) { AccessDenied(); break; }
                            receiptWaiterUI.ShowHistory();
                            break;

                        // Кухар
                        case "6":
                            if (!cook) { AccessDenied(); break; }
                            menuUI.ManageMenu(menu);
                            break;

                        case "7":
                            if (!cook) { AccessDenied(); break; }
                            tagUI.ManageTags(menu);
                            break;

                        // Менеджер
                        case "8":
                            if (!manager) { AccessDenied(); break; }
                            statAdminUI.ShowStatistic(statBaseUI.ChousePeriod());
                            break;

                        case "9":
                            if (!manager) { AccessDenied(); break; }
                            statAdminUI.ShowTableStatistic(statBaseUI.ChousePeriod());
                            break;

                        case "10":
                            if (!manager) { AccessDenied(); break; }
                            statAdminUI.MenuItemStatistic(statBaseUI.ChousePeriod(), menu);
                            break;

                        case "11":
                            if (!manager) { AccessDenied(); break; }
                            statBaseUI.WaiterStatisticUI(statBaseUI.ChousePeriod(), waiterUI.ChooseWaiterUI());
                            break;

                        case "12":
                            if (!manager) { AccessDenied(); break; }
                            waiterUI.ActionsWithWaiters();
                            break;

                        // Адмін
                        case "13":
                            if (!admin) { AccessDenied(); break; }
                            var userManager = new UserAsyncManager(authUI, token);
                            await userManager.RunAsync();
                            break;

                        case "0":
                            Console.Clear();
                            Console.WriteLine("Що ви хочете зробити?\n" +
                                "1 — Вийти з акаунта\n" +
                                "2 — Вийти з програми");

                            Console.Write("👉 Ваш вибір: ");
                            var choice = Console.ReadKey().KeyChar;

                            dataService.Save(menu, "../data/menu.json");
                            dataService.Save(currentReceipt, "../data/currentReceipt.json");
                            dataService.Save(ReceiptList.AllReceipts, "../data/receiptList.json");
                            dataService.Save(UsersList.AllWaiters, "../data/waiters.json");
                            dataService.Save(TagList.Tags, "../data/tags.json");

                            if (choice == '1')
                            {
                                Console.WriteLine("\n🔁 Ви вийшли з акаунта.");
                                Thread.Sleep(1000);

                                logout = true;
                            }
                            else if (choice == '2')
                            {
                                Console.WriteLine("\n🔚 Завершення програми...");
                                Thread.Sleep(1000);

                                return;
                            }
                            else
                            {
                                Console.WriteLine("\n❌ Невірний вибір.");
                                Thread.Sleep(1000);
                            }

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

            void AccessDenied()
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("❌ У вас немає прав для цього дії.");
                Console.ResetColor();
                Thread.Sleep(1500);
            }
        }
    }
}

