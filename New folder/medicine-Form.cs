using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.IO; // ضروري للتعامل مع الملفات
using System.Linq; // ضروري لعمليات البحث والحذف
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
                // 1. سحب التاريخ من التقويم وتنسيقه (يوم/شهر/سنة)
                // ده السطر اللي هيخلي التاريخ يروح للمخزن صح
                string expiryDate = dateTimePicker1.Value.ToString("dd/MM/yyyy");

                // 2. تجميع السطر بالترتيب المتفق عليه لثمانية أعمدة
                // الترتيب: ID | Name | Qty | Category | Expiry | Supplier | Shelf | Price
                // لاحظي: وضعنا expiryDate مكان txtExpiry
                string record = $"{txtID.Text}|{txtName.Text}|0|{txtCategory.Text}|{expiryDate}|{txtSupplier.Text}| |{txtPrice.Text}";

                // 3. الحفظ في الملف
                File.AppendAllLines("medicine_data.txt", new[] { record });

                // 4. رسالة تأكيد وتنظيف الخانات (اختياري)
                MessageBox.Show("تم حفظ بيانات الدواء وتوجيهها للمخزن بنجاح ✅", "حفظ");

                // لو عايزة تفضي الخانات بعد الحفظ:
                txtID.Clear();
                txtName.Clear();
                txtPrice.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء الحفظ: " + ex.Message);
            }

        }
        
        // ده الزر بتاع البحث في شاشة medecine
        private void btnSearch_Click(object sender, EventArgs e)
        {
            // 1. إنشاء المربع الصغير برمجياً
            Form prompt = new Form()
            {
                Width = 350,
                Height = 160,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "بحث سريع",
                StartPosition = FormStartPosition.CenterParent,
                RightToLeft = RightToLeft.Yes, // عشان الكلام يبقى عربي مظبوط
                RightToLeftLayout = true
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = "اكتب اسم الدواء أو الكود:", Width = 250 };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 280 };

            // 2. تفعيل خاصية الاقتراحات (Auto-Complete)
            textBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;

            // هنا بتضيف الداتا اللي عايزها تظهر للمستخدم وهو بيكتب
            AutoCompleteStringCollection data = new AutoCompleteStringCollection();
            // مثال:
            data.AddRange(new string[] { "Panadol", "Brufen", "101", "102", "أدول" });
            textBox.AutoCompleteCustomSource = data;

            Button confirmation = new Button() { Text = "بحث", Left = 225, Width = 75, Top = 90, DialogResult = DialogResult.OK };

            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmation);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = confirmation;

            // 3. لما المستخدم يضغط بحث
            if (prompt.ShowDialog() == DialogResult.OK)
            {
                string result = textBox.Text;

                // هنا الكود اللي بيفلتر الجدول (DataGridView) بتاعك
                // مثلاً:
                // (dataGridView1.DataSource as DataTable).DefaultView.RowFilter = string.Format("Name LIKE '{0}%'", result);

                MessageBox.Show("جاري البحث عن: " + result);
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
                // 1. مسار ملف الأدوية (تأكدي من الاسم)
                string filePath = "medicines.txt";

                // 2. التأكد أن خانة الـ ID مش فاضية لأنها "المفتاح" اللي بندور بيه
                if (string.IsNullOrEmpty(txtID.Text))
                {
                    MessageBox.Show("يرجى إدخال Medicine ID للدواء المراد تعديله");
                    return;
                }

                if (File.Exists(filePath))
                {
                    // 3. قراءة كل الأدوية المخزنة في الملف
                    List<string> lines = File.ReadAllLines(filePath).ToList();
                    bool isFound = false;

                    for (int i = 0; i < lines.Count; i++)
                    {
                        string[] data = lines[i].Split(',');

                        // 4. لو لقينا السطر اللي فيه نفس الـ ID
                        if (data[0] == txtID.Text)
                        {
                            // نحدث السطر بالبيانات الجديدة من الـ TextBoxes اللي في الفورم
                            // الترتيب: ID, Name, Category, Supplier, SalePrice, ExpiryDate
                            lines[i] = $"{txtID.Text},{txtName.Text},{txtCategory.Text},{txtSupplier.Text},{txtPrice.Text},{txtDate.Text}";
                            isFound = true;
                            break;
                        }
                    }

                    if (isFound)
                    {
                        // 5. حفظ التعديلات في الملف فوراً (عشان لما تقفلي وتفتحي تلاقيها)
                        File.WriteAllLines(filePath, lines);

                        // 6. الرسالة اللي طلبتيها
                        MessageBox.Show("تم تحديث بيانات الدواء بنجاح!", "تحديث البيانات", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("عذراً، هذا الـ ID غير مسجل لدينا.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ أثناء التحديث: " + ex.Message);
            }
        }
    }
    
}
