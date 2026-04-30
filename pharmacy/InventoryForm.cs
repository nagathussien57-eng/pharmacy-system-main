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
        public void load_data()
        {
            dgvinventory.Rows.Clear();

            if (File.Exists(filePath))
            {
                string[] lines = File.ReadAllLines(filePath);

                foreach (string line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    string[] data = line.Split('|');

                    // بنضيف السطر للجدول الأول
                    if (data.Length >= 8)
                    {
                        int rowIndex = dgvinventory.Rows.Add(
                            data[0], data[1], data[2], data[3],
                            data[4], data[5], data[6], data[7]
                        );

                        // --- هنا بقى كود التحذير الذكي جوه اللوب ---
                        DateTime expiry;
                        // بنجرب نقرأ التاريخ من العمود رقم 5 (Index 4)
                        if (DateTime.TryParseExact(
                           data[4],
                           new string[] { "dd/MM/yyyy", "d/M/yyyy", "yyyy-MM-dd", "MM/dd/yyyy" },
                           System.Globalization.CultureInfo.InvariantCulture,
                           System.Globalization.DateTimeStyles.None,
                            out expiry))
                        {
                            int daysLeft = (expiry.Date - DateTime.Now.Date).Days;

                            if (daysLeft < 0)
                            {
                                // منتهي الصلاحية -> أحمر
                                dgvinventory.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Red;
                                dgvinventory.Rows[rowIndex].DefaultCellStyle.ForeColor = Color.White;
                            }
                            else if (daysLeft <= 7)
                            {
                                // قرب ينتهي (أقل من أسبوع) -> برتقالي
                                dgvinventory.Rows[rowIndex].DefaultCellStyle.BackColor = Color.Orange;
                                // لو عايزة رسالة تنبيه لكل دواء قرب يخلص
                                // MessageBox.Show($"تنبيه: دواء ({data[1]}) هينتهي كمان {daysLeft} أيام!");
                            }
                        }
                    }
                }
            }
        }
        public void InventoryForm_Load(object sender, EventArgs e)
        {


            // بنادي على الميثود اللي بتجيب الداتا وتلونها
            load_data();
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
            try
            {
                // 1. مسار الملف
                string filePath = "medicine_data.txt";

                // 2. التأكد من اختيار سطر
                if (dgvinventory.CurrentRow != null)
                {
                    // --- تعريف المتغيرات في البداية لتجنب تكرار التعريف ---
                    string id = dgvinventory.CurrentRow.Cells[0].Value?.ToString() ?? "";
                    string name = dgvinventory.CurrentRow.Cells[1].Value?.ToString() ?? "";
                    string qty = dgvinventory.CurrentRow.Cells[2].Value?.ToString() ?? "";
                    string category = dgvinventory.CurrentRow.Cells[3].Value?.ToString() ?? "";
                    string expiry = dgvinventory.CurrentRow.Cells[4].Value?.ToString() ?? "";
                    string supplier = dgvinventory.CurrentRow.Cells[5].Value?.ToString() ?? "";
                    string shelf = dgvinventory.CurrentRow.Cells[6].Value?.ToString() ?? "";
                    string price = dgvinventory.CurrentRow.Cells[7].Value?.ToString() ?? "";

                    if (File.Exists(filePath))
                    {
                        // 3. قراءة الملف للبحث عن السطر وتعديله
                        List<string> allLines = File.ReadAllLines(filePath).ToList();
                        bool found = false;

                        for (int i = 0; i < allLines.Count; i++)
                        {
                            string[] data = allLines[i].Split('|');

                            // البحث عن السطر المطابق للـ ID
                            if (data.Length > 0 && data[0] == id)
                            {
                                // 4. تحديث السطر بالقيم الجديدة من الجدول
                                allLines[i] = $"{id}|{name}|{qty}|{category}|{expiry}|{supplier}|{shelf}|{price}";
                                found = true;
                                break;
                            }
                        }

                        if (found)
                        {
                            // 5. حفظ الملف بعد التعديل
                            File.WriteAllLines(filePath, allLines);
                            MessageBox.Show("تم تحديث بيانات الدواء في الملف بنجاح ✅", "تحديث");

                            // تحديث الألوان بعد التعديل (اختياري لضمان دقة التنبيه)
                            load_data();
                        }
                        else
                        {
                            MessageBox.Show("عذراً، لم يتم العثور على الكود (ID) في قاعدة البيانات.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("يرجى تحديد السطر المراد تعديله من الجدول أولاً.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("حدث خطأ غير متوقع: " + ex.Message);
            }
        }
    }
}
        

    
