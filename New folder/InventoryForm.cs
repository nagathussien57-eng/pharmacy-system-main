using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace pharmacy_system
{
    public partial class InventoryForm : Form

    {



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
                // سحب البيانات من السطر المختار
                string id = dgvinventory.CurrentRow.Cells[0].Value.ToString();
                string name = dgvinventory.CurrentRow.Cells[1].Value.ToString();

                // تحديث الرف في الجدول فوراً
                string shelf = name.Length > 0 ? name.Trim().Substring(0, 1).ToUpper() : "";
                dgvinventory.CurrentRow.Cells[3].Value = shelf;

                if (File.Exists(filePath))
                {
                    string[] allLines = File.ReadAllLines(filePath);
                    for (int i = 0; i < allLines.Length; i++)
                    {
                        string[] data = allLines[i].Split('|');
                        if (data[0] == id)
                        {
                            // إعادة بناء السطر (تأكدي أن الترتيب هنا يطابق ملفك النصي)
                            allLines[i] = $"{id}|{name}|{dgvinventory.CurrentRow.Cells[2].Value}|" +
                                         $"{dgvinventory.CurrentRow.Cells[5].Value}|{dgvinventory.CurrentRow.Cells[4].Value}|" +
                                         $"{dgvinventory.CurrentRow.Cells[6].Value}|{shelf}|" +
                                         $"{dgvinventory.CurrentRow.Cells[7].Value}";
                            break;
                        }
                    }
                    File.WriteAllLines(filePath, allLines);
                    MessageBox.Show("تم التحديث بنجاح ✅");
                    load_data(); // إعادة التحميل للترتيب
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ في البيانات: " + ex.Message);
            }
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

        // 2. ميثود load_data مستقلة تماماً (خارج أقواس الميثود السابقة)
        public void load_data()
        {
            // مسح البيانات القديمة من الجدول
            dgvinventory.Rows.Clear();

            if (File.Exists(filePath))
            {
                try
                {
                    string[] lines = File.ReadAllLines(filePath);
                    List<Medicine> medicineList = new List<Medicine>();

                    foreach (string line in lines)
                    {
                        if (string.IsNullOrWhiteSpace(line)) continue;
                        string[] data = line.Split('|');

                        if (data.Length >= 8)
                        {
                            Medicine med = new Medicine();

                            int id;
                            int.TryParse(data[0], out id);
                            med.MedicineID = id;

                            med.MedicineName = data[1];
                            med.Category = data[3];
                            med.ExpiryDate = data[4];

                            double pPrice;
                            double.TryParse(data[5], out pPrice);
                            med.PurchasePrice = pPrice;

                            double sPrice;
                            double.TryParse(data[7], out sPrice);
                            med.SalePrice = sPrice;

                            medicineList.Add(med);
                        }
                    }

                    // ترتيب القائمة تصاعدياً حسب الـ ID
                    medicineList.Sort((x, y) => x.MedicineID.CompareTo(y.MedicineID));

                    // عرض البيانات في الجدول
                    foreach (Medicine med in medicineList)
                    {
                        int rowIndex = dgvinventory.Rows.Add(
                            med.MedicineID,
                            med.MedicineName,
                            "0",
                            med.ShelfNumber,
                            med.ExpiryDate,
                            med.Category,
                            med.PurchasePrice,
                            med.SalePrice
                        );

                        CheckExpiryColor(med.ExpiryDate, rowIndex);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("حدث خطأ أثناء تحميل البيانات: " + ex.Message);
                }
            }
        }

        // 3. ميثود التلوين مستقلة أيضاً
        private void CheckExpiryColor(string expiryDate, int rowIndex)
        {
          
            DateTime expiry;
            // تحديد التنسيقات المتوقعة للتاريخ عشان البرنامج ميتلخبطش
            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "MM/dd/yyyy" };

            // محاولة تحويل النص إلى تاريخ حقيقي
            bool isValidDate = DateTime.TryParseExact(expiryDate, formats,
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out expiry);

            if (isValidDate)
            {
                // حساب الفرق بالأيام بين تاريخ اليوم وتاريخ الصلاحية
                int daysLeft = (expiry.Date - DateTime.Now.Date).Days;

                if (daysLeft < 0)
                {
                    // منتهي الصلاحية (أحمر)
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.White;
                }
                else if (daysLeft <= 7)
                {
                    // باقي أسبوع أو أقل (برتقالي)
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Orange;
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
                else
                {
                    // صلاحية سليمة (أبيض - عشان لو عملتي تحديث اللون يرجع طبيعي)
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.BackColor = Color.White;
                    dgvinventory.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.Black;
                }
            }
        }
    }
}
