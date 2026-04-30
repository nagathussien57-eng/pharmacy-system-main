
// nagat Code
// Base Class


namespace pharmacy_system
{
    public class Medicine
    {
        public int MedicineID { get; set; }

        public string MedicineName { get; set; }

        public string Category { get; set; }

        public double PurchasePrice { get; set; }

        public double SalePrice { get; set; }

        public string ExpiryDate { get; set; }

        public int SupplierID { get; set; }
    
    public string ShelfNumber
        {
            get
            {
                if (!string.IsNullOrEmpty(MedicineName))
                    return MedicineName.Trim().Substring(0, 1).ToUpper();
                return "";
            }
        }
    }
}