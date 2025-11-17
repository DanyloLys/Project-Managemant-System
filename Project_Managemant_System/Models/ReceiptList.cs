using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Project_Managemant_System.Services;

namespace Project_Managemant_System.Models
{
    internal class ReceiptList
    {
        public static List<Receipt> AllReceipts { get; set; } = new List<Receipt>();
    }
}
