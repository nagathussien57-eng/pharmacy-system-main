using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace pharmacy_system
{
    public partial class InventoryForm : Form

    {

        Inventory[] inventoryArray = new Inventory[1000];
        int count = 0;

        string filePath = "medicine_data.txt";
        public InventoryForm()
        {
            InitializeComponent(); // السطر ده هو اللي بيرسم الجدول والزراير
        }

        private void btnadd_Click(object sender, EventArgs e)
        {


            // بيرجعك لشاشة الأدوية بتاعتك
            Medicine_Form f1 = new Medicine_Form();
            f1.Show();
            this.Hide();
        }



        private void btndelete_Click(object sender, EventArgs e)
        {
            // 1. التأكد إن فيه سطر متم اختياره في الجدول
            if (dgvinventory.SelectedRows.Count > 0)
            {
                // رسالة تأكيد
                DialogResult result = MessageBox.Show("هل أنت متأكد من حذف هذا الدواء نهائياً؟", "تأكيد الحذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        // 2. الحصول على الـ ID بتاع الدواء المختار من الجدول
                        string medicineID = dgvinventory.SelectedRows[0].Cells[0].Value.ToString();
                        string filePath = "medicine_data.txt"; // تأكدي إن ده اسم ملفك

                        if (File.Exists(filePath))
                        {
                            // 3. قراءة كل السطور
                            List<string> allLines = File.ReadAllLines(filePath).ToList();

                            // 4. إنشاء قائمة جديدة (نضع فيها كل السطور ماعدا اللي عايزين نمسحه)
                            // الـ ID نفترض إنه أول كلمة في السطر قبل الفاصلة
                            List<string> updatedLines = allLines.Where(line => line.Split('|')[0] != medicineID).ToList();

                            // 5. حفظ القائمة الجديدة في الملف (كده السطر اتمسح للأبد)
                            File.WriteAllLines(filePath, updatedLines);

                            // 6. مسح السطر من الجدول اللي قدامك على الشاشة (UI)
                            dgvinventory.Rows.RemoveAt(dgvinventory.SelectedRows[0].Index);

                            MessageBox.Show("تم الحذف بنجاح من الملف.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("حدث خطأ أثناء الحذف من الملف: " + ex.Message);
                    }
                }
            }
            else
            {
                MessageBox.Show("يرجى اختيار صف كامل من الجدول أولاً (اضغطي على السهم الصغير بجانب الصف).");
            }

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void btnsearch_Click(object sender, EventArgs e)
        {
            // 1. تصميم نافذة البحث الصغيرة
            Form prompt = new Form()
            {
                Width = 400,
                Height = 180,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = "بحث متقدم (اسم الدواء أو الكود)",
                StartPosition = FormStartPosition.CenterParent,
                RightToLeft = RightToLeft.Yes,
                RightToLeftLayout = true
            };

            Label textLabel = new Label() { Left = 20, Top = 20, Text = "اكتب اسم الدواء أو الكود المطلوب:", Width = 300 };
            TextBox textBox = new TextBox() { Left = 20, Top = 50, Width = 340 };

            // 2. إعداد خاصية الاقتراحات التلقائية من واقع بيانات الجدول الحالية
            textBox.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            textBox.AutoCompleteSource = AutoCompleteSource.CustomSource;
            AutoCompleteStringCollection dataCollection = new AutoCompleteStringCollection();

            foreach (DataGridViewRow row in dgvinventory.Rows)
            {
                // إضافة الكود (العمود 0) والاسم (العمود 1) لقائمة الاقتراحات
                if (row.Cells[0].Value != null) dataCollection.Add(row.Cells[0].Value.ToString());
                if (row.Cells[1].Value != null) dataCollection.Add(row.Cells[1].Value.ToString());
            }
            textBox.AutoCompleteCustomSource = dataCollection;

            Button btnDoSearch = new Button() { Text = "إبدأ البحث", Left = 285, Width = 75, Top = 95, DialogResult = DialogResult.OK };
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(btnDoSearch);
            prompt.Controls.Add(textLabel);
            prompt.AcceptButton = btnDoSearch;

            // 3. تنفيذ عملية البحث عند الضغط على الزرار
            if (prompt.ShowDialog() == DialogResult.OK)
            {
                string searchText = textBox.Text.Trim().ToLower();
                bool found = false;

                if (string.IsNullOrEmpty(searchText)) return;

                // مسح أي تحديد قديم في الجدول
                dgvinventory.ClearSelection();

                foreach (DataGridViewRow row in dgvinventory.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[1].Value != null)
                    {
                        string id = row.Cells[0].Value.ToString().ToLower();
                        string name = row.Cells[1].Value.ToString().ToLower();

                        // البحث في الكود أو الاسم
                        if (id.Contains(searchText) || name.Contains(searchText))
                        {
                            row.Selected = true; // تلوين الصف المختار
                            dgvinventory.FirstDisplayedScrollingRowIndex = row.Index; // القفز لمكان الصف في الجدول
                            found = true;
                            break; // التوقف عند أول نتيجة صحيحة
                        }
                    }
                }

                if (!found)
                {
                    MessageBox.Show("عذراً، لم يتم العثور على دواء بهذا الاسم أو الكود في المخزن.", "نتيجة البحث");
                }
            }
        }

        private void dgvinventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnupdate_Click(object sender, EventArgs e)
        {

            if (dgvinventory.CurrentRow == null) return;
            try
            {
                string id = dgvinventory.CurrentRow.Cells[0].Value.ToString();
                string[] allLines = File.ReadAllLines(filePath);

                for (int i = 0; i < allLines.Length; i++)
                {
                    string[] data = allLines[i].Split('|');
                    if (data[0] == id)
                    {
                        // حفظ الكمية الجديدة اللي اتكتبت في الجدول
                        data[2] = dgvinventory.CurrentRow.Cells[2].Value.ToString();
                        allLines[i] = string.Join("|", data);
                        break;
                    }
                }
                File.WriteAllLines(filePath, allLines);
                MessageBox.Show("تم تحديث الكمية في المخزن ✅");
                load_data();
            }
            catch (Exception ex) { MessageBox.Show(ex.Message); }
        }

        // ميثود مساعدة للتلوين
        private void ApplyExpiryColor(string dateStr, int rowIndex)
        {
            DateTime expiry;
            if (DateTime.TryParse(dateStr, out expiry))
            {
                int daysLeft = (expiry.Date - DateTime.Now.Date).Days;
                if (daysLeft < 0)
                {
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (daysLeft <= 7)
                {
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Orange;
                }
            }
        }

        private void InventoryForm_Load(object sender, EventArgs e)
        {
            // هنا فقط نقوم بمناداة الميثود التي ستجلب البيانات
            load_data();
        }

        public void load_data()
        {

            // 1. مسح الجدول قبل التحميل لضمان عدم تكرار البيانات
            dgvinventory.Rows.Clear();

            // 👇 reset للـ array
            count = 0;

            // 2. التأكد من وجود الملف لتجنب توقف البرنامج
            if (!File.Exists(filePath)) return;

            try
            {
                // 3. قراءة كل السطور من ملف النص
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    // تخطي السطور الفارغة تماماً
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    // 4. تقسيم السطر بناءً على الفاصل |
                    string[] data = line.Split('|');

                    // 5. التحقق من أن السطر يحتوي على الحد الأدنى من البيانات
                    if (data.Length >= 6)
                    {
                        // استخراج البيانات حسب الترتيب المتفق عليه
                        string id = data[0];
                        string name = data[1];

                        int.TryParse(data[2], out int qty);

                        string category = data[3];
                        string expiry = data[4];

                        double.TryParse(data[data.Length - 1], out double salePrice);

                        // 👇 إنشاء object من Inventory
                        int.TryParse(id, out int medID);

                        Inventory inv = new Inventory()
                        {
                            MedicineID = medID,
                            MedicineName = name,
                            Quantity = qty,
                            Category = category,
                            ExpiryDate = expiry,
                            SalePrice = salePrice
                        };

                        // 👇 تخزينه في الـ Array
                        inventoryArray[count] = inv;
                        count++;

                        // حساب رقم الرف (زي ما هو)
                        string shelf = !string.IsNullOrEmpty(name) ? name.Substring(0, 1).ToUpper() : "N/A";

                        // حساب إجمالي السعر (زي ما هو)
                        double total = qty * salePrice;

                        // 6. إضافة الصف للجدول (زي ما هو بدون تغيير)
                        int rowIndex = dgvinventory.Rows.Add(id, name, qty, shelf, expiry, category, "Available", total);

                        // 7. تلوين الصف
                        CheckExpiryColor(expiry, rowIndex);
                    }
                }
            
         
        }
            catch (Exception ex)
            {
                // عرض رسالة واضحة في حال حدوث أي مشكلة تقنية أخرى
                MessageBox.Show("حدث خطأ أثناء تحميل البيانات: " + ex.Message);
            }
        }
        private void CheckExpiryColor(string expiryDate, int rowIndex)
        {
            DateTime expiry;
            // التنسيقات المتوقعة للتاريخ لضمان عدم حدوث خطأ في القراءة
            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "MM/dd/yyyy" };

            bool isValidDate = DateTime.TryParseExact(expiryDate, formats,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out expiry);

            if (isValidDate)
            {
                // حساب الفرق بين تاريخ اليوم وتاريخ انتهاء الدواء
                int daysLeft = (expiry.Date - DateTime.Now.Date).Days;

                if (daysLeft < 0)
                {
                    // الحالة: منتهي الصلاحية (أحمر)
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (daysLeft <= 7)
                {
                    // الحالة: سينتهي خلال أسبوع أو أقل (برتقالي)
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Orange;
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}