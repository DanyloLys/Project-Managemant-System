using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;

namespace Project_Managemant_Systeam
{
    internal class Menu_Program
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
        static Menu_Item menu = new Menu_Item();
        static Order_List orders = new Order_List();
        static Receipt receipt = new Receipt();

        static void Main(string[] args)
        {
            Console.Title = "💠 Система управління замовленнями";
            Console.OutputEncoding = Encoding.UTF8;
            Console.CursorVisible = false;
            LockConsoleResize();

            bool exit = false;

            while (!exit)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Cyan;
                Console.WriteLine("╔══════════════════════════════════════════════════╗");
                Console.WriteLine("║           💠 СИСТЕМА УПРАВЛІННЯ ЗАМОВЛЕННЯМИ 💠  ║");
                Console.WriteLine("╠══════════════════════════════════════════════════╣");
                Console.WriteLine("║  1. Меню                                         ║");
                Console.WriteLine("║  2. Замовлення                                   ║");
                Console.WriteLine("║  3. Історія замовлень                            ║");
                Console.WriteLine("║  4. Створити чек                                 ║");
                Console.WriteLine("║  5. Управління меню                              ║");
                Console.WriteLine("║  6. Вихід                                        ║");
                Console.WriteLine("╚══════════════════════════════════════════════════╝");
                Console.ResetColor();
                Console.Write("\n👉 Оберіть пункт меню: ");
                string input = Console.ReadLine();

                Console.Clear();

                switch (input)
                {
                    case "1":
                        menu.ShowMenu(orders);
                        break;
                    case "2":
                        orders.ShowOrders();
                        break;
                    case "3":
                        receipt.ShowHistory(orders);
                        break;
                    case "4":
                        receipt.CreateReceipt(orders);
                        break;
                    case "5":
                        menu.ManageMenu();
                        break;
                    case "6":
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
