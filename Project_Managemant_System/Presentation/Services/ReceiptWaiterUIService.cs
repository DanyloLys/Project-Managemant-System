using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models.enums;
using Project_Managemant_System.Models;
using Project_Managemant_System.Services;
using Presentation.Interfaces;

namespace Presentation.Services
{
    public class ReceiptWaiterUIServices : IReceiptWaiterUI
    {
        private readonly IReceiptWaiter _service;
        private readonly IReceiptViewer _viewer;
        private readonly IOrderManagementUI _orderUI;

        public ReceiptWaiterUIServices(IReceiptWaiter service, IReceiptViewer viewer, IOrderManagementUI orderUI)
        {
            _service = service;
            _viewer = viewer;
            _orderUI = orderUI;
        }

        public bool CreateReceipt(Receipt receipt, Waiter waiter)
        {
            if (receipt.Orders.Count == 0)
            {
                Console.WriteLine("⚠️ Немає товарів для створення чеку!");
                Console.ReadKey();
                return false;
            }

            if (waiter == null)
            {
                Console.WriteLine("⚠️ Офіціант не обраний");
                Console.ReadKey();
                return false;
            }

            Console.WriteLine("🧾 Введіть №Столика (або 0 для замовлень з собою)");
            if (int.TryParse(Console.ReadLine(), out int tableNumber) && tableNumber > 0)
            {
                _service.AssignTableAndWaiter(receipt, waiter, tableNumber);
                Console.WriteLine("✅ Чек створено! Переглянути існуючі чеки можна в розділі 'Історії замовлень'.");
                Console.ReadKey();
                return true;
            }
            else
            {
                Console.WriteLine("⚠️ Некоректне введення столику!");
                Console.ReadKey();
                return false;
            }
        }

        public void ShowOrder(Receipt receipt, string title)
        {
            while (true)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine(title);
                Console.ResetColor();

                if (receipt.Orders.Count == 0)
                {
                    Console.WriteLine("⚠️ Замовлення порожнє!");
                    Console.WriteLine("\nНатисніть будь-яку клавішу...");
                    Console.ReadKey();
                    return;
                }

                decimal total = 0;
                int i = 0;
                foreach (var o in receipt.Orders)
                {
                    Console.WriteLine($"- {++i}. {o}");
                    if (o.OrderStatus != Status.Cancelled)
                        total += o.TotalPrice;
                }
                Console.WriteLine($"\n💰 Загальна сума: {total} грн");

                if (!_orderUI.ChangeOrderStatusUI(receipt))
                    break;
            }
        }

        public void EditReceipt()
        {
            _viewer.ShowAllReceipts("📜 УСІ ЗАМОВЛЕННЯ:");
            Console.Write("\nВведіть номер чеку, який бажаєте відредагувти (або 0 для виходу): ");
            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= ReceiptList.AllReceipts.Count)
            {
                var receipt = ReceiptList.AllReceipts[index - 1];
                if (!receipt.Closed)
                    ShowOrder(receipt, $"🧾 ЗАМОВЛЕННЯ №:{index}");
                else
                    Console.WriteLine("⚠️ Цей чек вже закрито, його неможливо редагувати!");

                Console.ReadKey();
            }
        }

        public void ShowHistory()
        {
            _viewer.ShowAllReceipts("📜 ІСТОРІЯ ЗАМОВЛЕНЬ:");
            Console.Write("\nВведіть номер чеку, щоб закрити його (або 0 для виходу): ");

            if (int.TryParse(Console.ReadLine(), out int index) && index > 0 && index <= ReceiptList.AllReceipts.Count)
            {
                var receipt = ReceiptList.AllReceipts[index - 1];
                if (!receipt.Closed)
                {
                    if (_service.CanCloseReceipt(receipt, out string message))
                    {
                        Console.Write("Закрити чек? (+/-): ");
                        var confirm = Console.ReadKey().KeyChar;
                        if (confirm == '+' || confirm == '=')
                        {
                            Console.WriteLine($"\nСума до сплати: {_service.CalculateTotal(receipt)} грн.");
                            Console.Write("Введіть фактичну оплату: ");

                            if (Decimal.TryParse(Console.ReadLine(), out decimal actualPayment))
                            {
                                if (actualPayment >= _service.CalculateTotal(receipt))
                                {
                                    _service.CloseReceipt(receipt, actualPayment);
                                    Console.WriteLine("✅ Чек закрито!");
                                }
                                else
                                    Console.WriteLine("❌ Фактична сума оплати не може бути меншою за суму до сплати!");
                            }
                            else
                                Console.WriteLine("❌ Некоректне введення!");
                        }
                    }
                    else
                    {
                        Console.WriteLine(message);
                    }
                }
                else
                {
                    Console.WriteLine("⚠️ Цей чек вже закрито!");
                }
                Console.ReadKey();
            }
        }
    }

}
