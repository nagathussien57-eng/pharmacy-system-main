using System;

namespace pharmacy_system
{
    public enum StockStatus { Available, LowStock, ExpiringSoon } //enmu
    public class Inventory : Medicine
    {
        public int MinQuantity { get; set; } = 10;

        // ده السطر اللي هيخلي الرف هو أول حرف من الاسم تلقائياً
        public string ShelfNumber => !string.IsNullOrEmpty(MedicineName) ? MedicineName.Substring(0, 1).ToUpper() : "N/A";

        public double TotalPrice => Quantity * SalePrice;

        public StockStatus Status
        {
            get
            {
                if (Quantity <= MinQuantity) return StockStatus.LowStock;

                if (DateTime.TryParse(ExpiryDate, out DateTime expDate))
                {
                    // برتقالي لو فاضل شهر (أو أسبوع حسب رغبتك)
                    if (expDate <= DateTime.Now.AddMonths(1)) return StockStatus.ExpiringSoon;
                }
                return StockStatus.Available;
            }
        }
    }
}