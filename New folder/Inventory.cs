using System;

namespace pharmacy_system
{
    public class Inventory : Medicine
    {
        public int Quantity { get; set; }
        public string ShelfNumber { get; set; }
        public int MinQuantity { get; set; }

        public double TotalPrice => Quantity * SalePrice;

        public string Status
        {
            get
            {
                if (Quantity <= MinQuantity) return "Low Stock";

                if (DateTime.TryParse(ExpiryDate, out DateTime expDate))
                {
                    if (expDate <= DateTime.Now.AddMonths(1)) return "Expiring Soon";
                }
                return "Available";
            }
        }
    }
}