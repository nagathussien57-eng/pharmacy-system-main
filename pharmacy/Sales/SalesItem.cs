using System;
using pharmacy_system; // عشان يشوف كلاس Medicine

namespace oop_project.Sales
{
    // هنا الوراثة: SalesItem بيورث من Medicine
    internal class SalesItem : Medicine
    {
        // دي حاجات زيادة بنزودها في المبيعات بس
        public int Quantity { get; set; }
        public double Discount { get; set; }

        // الميثود دي هتحسب السعر النهائي باستخدام SalePrice اللي جاية من Medicine
        public double CalculateFinalPrice()
        {
            // لاحظ إن SalePrice موروثة وجاهزة للاستخدام
            return (Quantity * SalePrice) - Discount;
        }
    }
}