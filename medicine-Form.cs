using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO; 
using System.Linq; 
using System.Net.NetworkInformation;
using System.Windows.Forms;

namespace pharmacy_system
{
    public partial class Medicine_Form : Form
    {
        TextBox lastFocusedTextBox;
        // اسم الملف اللي هنخزن فيه البيانات
        string filePath = "medicine_data.txt";
        public Medicine_Form()
        {
            InitializeComponent();
        }
        //  medecine ده الزر بتاع الاضافه في شاشة  
        private void btnadd_Click(object sender, EventArgs e)
        {
            try
            {
                string expiryDate = dateTimePicker1.Value.ToString("dd/MM/yyyy");
                // الترتيب الموحد: ID|Name|Qty|Category|Expiry|PurchasePrice|Supplier|SalePrice
                string record = $"{txtID.Text}|{txtName.Text}|{txtquantity.Text}|{txtCategory.Text}|{expiryDate}|{txtSupplier.Text}|{txtPrice.Text}";

                File.AppendAllLines("medicine_data.txt", new[] { record });
                MessageBox.Show("تم الحفظ بنجاح ✅");
            }
            catch (Exception ex) { MessageBox.Show("خطأ: " + ex.Message); }
            if (string.IsNullOrEmpty(txtID.Text) || string.IsNullOrEmpty(txtPrice.Text))
            {
                MessageBox.Show("من فضلك ادخلي الكود والسعر أولاً");
                return;
            }
        }
        
        // ده الزر بتاع البحث في شاشة medecine
        private void btnSearch_Click(object sender, EventArgs e)
        {
            Form prompt = new Form()
            {
                Width = 350,
                Height = 160,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "بحث سريع عن دواء",
                StartPosition = FormStartPosition.CenterParent,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = "اكتب الكود المراد البحث عنه:", Width = 250 };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 280 };
            Button confirmation = new Button() { Text = "بحث", Left = 225, Width = 75, Top = 90, DialogResult = DialogResult.OK };

            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            if (prompt.ShowDialog() == DialogResult.OK)
            {
                string searchId = textBox.Text.Trim();
                if (File.Exists(filePath))
                {
                    var lines = File.ReadAllLines(filePath);
                    var found = lines.FirstOrDefault(l => l.Split('|')[0] == searchId);

                    if (found != null)
                    {
                        string[] d = found.Split('|');
                        txtID.Text = d[0];
                        txtName.Text = d[1];
                        txtCategory.Text = d[3];
                        txtSupplier.Text = d[6];
                        txtPrice.Text = d[7];
                        MessageBox.Show("تم العثور على البيانات وعرضها.");
                    }
                    else { MessageBox.Show("هذا الكود غير موجود."); }
                }
            }
        }
        // ده الزر بتاع المسح 
        private void btnDelete_Click(object sender, EventArgs e)
        {
            // التأكد إن فيه TextBox إحنا كنا واقفين عليه
            if (lastFocusedTextBox != null)
            {
                string text = lastFocusedTextBox.Text;

                // تنفيذ شغل الـ Backspace: مسح آخر حرف فقط
                if (text.Length > 0)
                {
                    lastFocusedTextBox.Text = text.Substring(0, text.Length - 1);

                    // وضع المؤشر في آخر النص بعد الحذف عشان تكملي كتابة
                    lastFocusedTextBox.SelectionStart = lastFocusedTextBox.Text.Length;
                    lastFocusedTextBox.Focus();
                }
            }
            else
            {
                // لو مش واقفة على حاجة، ممكن نمسح الـ ID كحالة افتراضية أو متعمليش حاجة
                MessageBox.Show("يرجى الضغط داخل خانة أولاً للمسح منها.");
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            // السطر ده بينادي على فورم اسمها InventoryForm
            InventoryForm  inventoryForm = new InventoryForm();
            inventoryForm.Show(); //  بيظهر شاشة inventory 
            this.Hide(); //بيخفي شاشة medecine
        }

        private void RecordPosition(object sender, EventArgs e)
        {
            // بنقول للبرنامج: لو اللي عمل الفوكس ده TextBox، احفظه.. لو حاجة تانية فكك منها
            if (sender is TextBox)
            {
                lastFocusedTextBox = (TextBox)sender;
            }
        }

        private void txtID_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void txtDate_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtExpiry_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtSupplier_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtCategory_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {

        }

        private void Medicine_Form_Load(object sender, EventArgs e)
        {

        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(filePath))
                {
                    List<string> lines = File.ReadAllLines(filePath).ToList();
                    bool isFound = false;
                    for (int i = 0; i < lines.Count; i++)
                    {
                        string[] data = lines[i].Split('|');
                        if (data[0] == txtID.Text)
                        {
                            // تحديث السطر مع الحفاظ على الكمية (data[2]) وسعر الشراء (data[5])
                            lines[i] = $"{txtID.Text}|{txtName.Text}|{data[2]}|{txtCategory.Text}|{dateTimePicker1.Value:dd/MM/yyyy}|{data[5]}|{txtSupplier.Text}|{txtPrice.Text}";
                            isFound = true;
                            break;
                        }
                    }

                    if (isFound)
                    {
                        File.WriteAllLines(filePath, lines);
                        MessageBox.Show("تم تحديث البيانات بنجاح! ✅");
                    }
                    else { MessageBox.Show("عذراً، هذا الـ ID غير مسجل لدينا."); }
                }
            }
            catch (Exception ex) { MessageBox.Show("حدث خطأ أثناء التحديث: " + ex.Message); }
        }
        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
    
}

