using System;
using System.Collections.Generic;

namespace Project_Managemant_Systeam
{
    internal class Order_List
    {
        public List<(string Name, decimal Price)> CurrentOrder { get; private set; } = new List<(string, decimal)>();
        public void AddOrder(string name, decimal price)
        {
            CurrentOrder.Add((name, price));
        }

        public void ShowOrders()
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("🛍️ ПОТОЧНЕ ЗАМОВЛЕННЯ:");
            Console.ResetColor();

            if (CurrentOrder.Count == 0)
            {
                Console.WriteLine("⚠️ Ви ще нічого не замовили!");
            }
            else
            {
                decimal total = 0;
                foreach (var item in CurrentOrder)
                {
                    Console.WriteLine($"- {item.Name} — {item.Price} грн");
                    total += item.Price;
                }
                Console.WriteLine($"\n💰 Загальна сума: {total} грн");
            }

            Console.WriteLine("\nНатисніть будь-яку клавішу...");
            Console.ReadKey();
        }

        public void ClearOrder()
        {
            CurrentOrder.Clear();
        }
    }
}
