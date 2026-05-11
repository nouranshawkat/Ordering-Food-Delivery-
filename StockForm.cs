using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class StockForm : Form
    {
        public StockForm()
        {
            InitializeComponent();
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            dgvStock.Rows.Add("1", "Tomato Sauce", "Ingredients", "50", "kg", "10", "OK");
            dgvStock.Rows.Add("2", "Cheese Mozzarella", "Ingredients", "30", "kg", "5", "OK");
            dgvStock.Rows.Add("3", "Pizza Boxes", "Packaging", "200", "pcs", "50", "OK");
            dgvStock.Rows.Add("4", "Pepsi 1L", "Beverages", "12", "liters", "20", "LOW");
            dgvStock.Rows.Add("5", "Chicken Breast", "Ingredients", "8", "kg", "10", "LOW");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditStockForm();
            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                dgvStock.Rows.Add(
                    (dgvStock.Rows.Count + 1).ToString(),
                    addForm.ItemName,
                    addForm.Category,
                    addForm.Quantity,
                    addForm.Unit,
                    addForm.MinLevel,
                    "OK"
                );
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvStock.SelectedRows[0];
            var editForm = new AddEditStockForm();
            editForm.SetEditMode(true);
            editForm.ItemName = row.Cells[1].Value.ToString();
            editForm.Category = row.Cells[2].Value.ToString();
            editForm.Quantity = row.Cells[3].Value.ToString();
            editForm.Unit = row.Cells[4].Value.ToString();
            editForm.MinLevel = row.Cells[5].Value.ToString();

            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                row.Cells[1].Value = editForm.ItemName;
                row.Cells[2].Value = editForm.Category;
                row.Cells[3].Value = editForm.Quantity;
                row.Cells[4].Value = editForm.Unit;
                row.Cells[5].Value = editForm.MinLevel;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStock.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this item?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvStock.Rows.Remove(dgvStock.SelectedRows[0]);
            }
        }

        private void btnLowStock_Click(object sender, EventArgs e)
        {
            foreach (DataGridViewRow row in dgvStock.Rows)
            {
                row.DefaultCellStyle.BackColor = Color.White;
                if (row.Cells[6].Value?.ToString() == "LOW")
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 200, 200);
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvStock.Rows.Clear();
            LoadSampleData();
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvStock_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}