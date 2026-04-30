using pharmacy_system;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace oop_project.Sales
{
    public partial class SalesForm : Form
    {
        public SalesForm()
        {
            InitializeComponent();
        }
        private void btnCalculate_Click(object sender, EventArgs e)
        {
            int qty;
            double disc;

            // التأكد من صحة إدخال الكمية والخصم
            if (int.TryParse(txtQuantity.Text, out qty) && double.TryParse(txtDiscount.Text, out disc))
            {
                string searchName = txtMedicineName.Text.Trim();
                double foundPrice = 0;
                bool isFound = false;

                string filePath = "med.txt"; // تأكدي إن الملف اسمه med.txt في فولدر الـ Debug

                if (File.Exists(filePath))
            //نشوف الكميه
            if (!int.TryParse(txtQuantity.Text, out int requestedQty))
                {
                    string[] lines = File.ReadAllLines(filePath);
                    foreach (string line in lines)
                    {
                        string[] data = line.Split(',');
                        if (data.Length >= 3 && data[1].Trim().ToLower() == searchName.ToLower())
                        {
                            foundPrice = double.Parse(data[2]);
                            isFound = true;
                            break;
                MessageBox.Show("برجاء إدخال رقم صحيح في الكمية");
                return;
                        }
                    }

                    if (isFound)
            // ندور ف الملف
            if (File.Exists(filePath))
                    {
                        // استدعاء الكلاس SalesItem اللي عاملة فيه الوراثة
                        SalesItem item = new SalesItem();
                        item.SalePrice = foundPrice;
                        item.Quantity = qty;
                        item.Discount = disc;

                        double finalPrice = item.CalculateFinalPrice();
                        lblTotalPrice.Text = "Total: " + finalPrice.ToString();
                    }
                    else
                string[] allLines = File.ReadAllLines(filePath);
                for (int i = 0; i < allLines.Length; i++)
                    {
                        MessageBox.Show("الدواء غير موجود");
                    }
                }
                else
                    string[] data = allLines[i].Split(',');
                    if (data.Length >= 4 && data[1].Trim().ToLower() == searchName)
                {
                    MessageBox.Show("ملف البيانات غير موجود");
                }
            }
        } // قفلة الميثود المظبوطة
                        double price = double.Parse(data[2]);
                        int currentStock = int.Parse(data[3]);

        private void SalesForm_Load(object sender, EventArgs e)
                        if (currentStock >= requestedQty)
        {
                            //نحسب السعر ونعرض على الشاشه

        }
                            lblTotalPrice.Text = "Total: " + (price * requestedQty);

        private void label4_Click(object sender, EventArgs e)
        {
                            //تحديث المخزن
                            data[3] = (currentStock - requestedQty).ToString();
                            allLines[i] = string.Join(",", data);
                            File.WriteAllLines(filePath, allLines);

                            MessageBox.Show("تمت العملية بنجاح");
                            return;
        }

        private void lblTotalPrice_Click(object sender, EventArgs e)
        {

                        MessageBox.Show("المخزن غير كافٍ");
                        return;
        }
    }
                MessageBox.Show("الدواء غير موجود");
                //
    }


        
    





        }

    }
}
