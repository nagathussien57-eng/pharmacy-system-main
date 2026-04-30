using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace purchas_Form
{
    public partial class frmPurchase : Form
    {
        string purchaseFile = "pharmacy_data.txt";
        string inventoryFile = "inventory_data.txt";

        public frmPurchase()
        {
            InitializeComponent();
        }

        private void CalculateTotal()
        {
            if (double.TryParse(txtQuantity.Text, out double qty) && double.TryParse(txtPrice.Text, out double price))
            {
                txtTotal.Text = (qty * price).ToString();
            }
            else
            {
                txtTotal.Text = "0";
            }
        }

        private void UpdateInventory(string medName, int qty)
        {
            List<string> inventoryLines = new List<string>();
            bool found = false;

            if (File.Exists(inventoryFile))
            {
                string[] lines = File.ReadAllLines(inventoryFile);
                foreach (string line in lines)
                {
                    string[] parts = line.Split('|');
                    if (parts.Length >= 2 && parts[0].Trim() == medName.Trim())
                    {
                        int currentQty = int.Parse(parts[1]);
                        inventoryLines.Add($"{parts[0]}|{currentQty + qty}");
                        found = true;
                    }
                    else { inventoryLines.Add(line); }
                }
            }

            if (!found) inventoryLines.Add($"{medName}|{qty}");
            File.WriteAllLines(inventoryFile, inventoryLines);
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbMedicine.Text == "" || txtQuantity.Text == "" || txtPrice.Text == "")
            {
                MessageBox.Show("Please fill all fields", "Missing Data", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (int.TryParse(txtQuantity.Text, out int q) && double.TryParse(txtPrice.Text, out double p))
            {
                string record = $"{cmbMedicine.Text}|{cmbSupplier.Text}|{q}|{p}|{txtTotal.Text}|{dateTimePicker1.Value.ToShortDateString()}";
                File.AppendAllText(purchaseFile, record + Environment.NewLine);

                UpdateInventory(cmbMedicine.Text, q);

                MessageBox.Show("Saved Successfully!", "Done", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataToGrid();
                ClearFields();
            }
            else
            {
                MessageBox.Show("Please enter valid numbers!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            if (File.Exists(purchaseFile))
                File.Delete(purchaseFile);

            dataGridView1.Rows.Clear();
        }

        private void LoadDataToGrid()
        {
            if (!File.Exists(purchaseFile)) return;
            string[] lines = File.ReadAllLines(purchaseFile);
            dataGridView1.Rows.Clear();
            int id = 1;
            foreach (string line in lines)
            {
                string[] parts = line.Split('|');
                if (parts.Length >= 6)
                    dataGridView1.Rows.Add(id++, parts[0], parts[2], parts[3], parts[4]);
            }
        }

        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {
            CalculateTotal();
        }

        private void ClearFields()
        {
            txtQuantity.Clear();
            txtPrice.Clear();
            txtTotal.Clear();
            cmbMedicine.SelectedIndex = -1;
            cmbSupplier.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
            cmbMedicine.Focus();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void frmPurchase_Load(object sender, EventArgs e)
        {
            LoadDataToGrid();
        }
    }
}