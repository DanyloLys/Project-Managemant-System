using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Interfaces;
using Project_Managemant_System.Models;

namespace Project_Managemant_System.Services
{
    public class ReceiptViewerService : IReceiptViewer
    {
        private readonly IReceiptCalculator _calc;

        public ReceiptViewerService(IReceiptCalculator calc)
        {
            _calc = calc;
        }

        public void ShowAllReceipts(string title)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Blue;
            Console.WriteLine(title);
            Console.ResetColor();

            if (ReceiptList.AllReceipts.Count == 0)
            {
                Console.WriteLine("📭 Історія порожня!");
                Console.ReadKey();
                return;
            }

            for (int i = 0; i < ReceiptList.AllReceipts.Count; i++)
            {
                var r = ReceiptList.AllReceipts[i];

                Console.WriteLine(
                    $"{i + 1}. {r.CreatedAt:g} — " +
                    $"{(r.TableNumber == 0 ? "Замовлення з собою" : "Столик №:" + r.TableNumber)} — " +
                    $"{(r.Closed ? $"✅ Закрито об {r.ClosedAt}" : "🕓 Відкрито")} — " +
                    $"Замовлення: {_calc.TotalSum(r)} грн. " +
                    $"{(r.Closed ? $"Чайові: {r.ActualPayment - _calc.TotalSum(r)} грн." : "")}"
                );
            }
        }
    }
}
