using System;
using System.Collections.Generic;

namespace Project_Managemant_Systeam
{
    internal class Receipt
    {
        private List<(List<(string, decimal)> Items, decimal Total, DateTime Date, bool Closed)> receipts = new List<(List<(string, decimal)>, decimal, DateTime, bool)>();

        public void CreateReceipt(Order_List orders)
        {
            if (orders.CurrentOrder.Count == 0)
            {
                Console.WriteLine("⚠️ Немає товарів для створення чеку!");
                Console.ReadKey();
                return;
            }

            decimal total = 0;
            foreach (var i in orders.CurrentOrder) total += i.Price;

            receipts.Add((new List<(string, decimal)>(orders.CurrentOrder), total, DateTime.Now, false));
            orders.ClearOrder();

            Console.WriteLine("✅ Чек створено! Переглянути iснуючi чеки можна в роздiділi 'Історії замовлень'.");
            Console.ReadKey();
        }

        public void ShowHistory(Order_List orders)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine("📜 ІСТОРІЯ ЗАМОВЛЕНЬ:");
            Console.ResetColor();

            if (receipts.Count == 0)
            {
                Console.WriteLine("📭 Історія порожня!");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < receipts.Count; i++)
            {
                var r = receipts[i];
                Console.WriteLine($"{i + 1}. {r.Date:g} — {r.Total} грн — {(r.Closed ? "✅ Закрито" : "🕓 Відкрито")}");
            }

            Console.Write("\nВведіть номер чеку, щоб закрити його (або 0 для виходу): ");
            string input = Console.ReadLine();
            if (int.TryParse(input, out int index) && index > 0 && index <= receipts.Count)
            {
                var receipt = receipts[index - 1];
                if (!receipt.Closed)
                {
                    Console.Write("Закрити чек? (+/-): ");
                    string confirm = Console.ReadLine();
                    if (confirm == "+")
                    {
                        receipts[index - 1] = (receipt.Items, receipt.Total, receipt.Date, true);
                        Console.WriteLine("✅ Чек закрито!");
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
