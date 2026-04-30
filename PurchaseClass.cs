using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pharmacy_System   
{
    public class PurchaseClass
    {


        public string Medicine { get; set; }
        public string Supplier { get; set; }
        public int Quantity { get; set; }
        public double UnitPrice { get; set; }
        public double Total { get; set; }
        public DateTime Date { get; set; }

        public string ToFileFormat()
        {
            return $"{Medicine}|{Supplier}|{Quantity}|{UnitPrice}|{Total}|{Date}";
        }
    }
}
