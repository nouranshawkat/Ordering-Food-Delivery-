using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Menu : Form
    {
        public Menu()
        {
            InitializeComponent();
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            dgvMenu.Rows.Add("1", "Margherita Pizza", "Pizza", "EGP 85", "Classic tomato and cheese", "Yes");
            dgvMenu.Rows.Add("2", "Pepperoni Pizza", "Pizza", "EGP 110", "Spicy pepperoni with mozzarella", "Yes");
            dgvMenu.Rows.Add("3", "Beef Burger", "Burgers", "EGP 75", "Grilled beef patty with fries", "Yes");
            dgvMenu.Rows.Add("4", "Chicken Wings", "Appetizers", "EGP 60", "Crispy fried wings (6 pcs)", "Yes");
            dgvMenu.Rows.Add("5", "Coca Cola", "Drinks", "EGP 15", "500ml bottle", "Yes");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditMenuForm();
            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                dgvMenu.Rows.Add(
                    (dgvMenu.Rows.Count + 1).ToString(),
                    addForm.ItemName,
                    addForm.Category,
                    addForm.Price,
                    addForm.Description,
                    addForm.Available
                );
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMenu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvMenu.SelectedRows[0];
            var editForm = new AddEditMenuForm();
            editForm.SetEditMode(true);
            editForm.ItemName = row.Cells[1].Value.ToString();
            editForm.Category = row.Cells[2].Value.ToString();
            editForm.Price = row.Cells[3].Value.ToString();
            editForm.Description = row.Cells[4].Value.ToString();
            editForm.Available = row.Cells[5].Value.ToString();

            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                row.Cells[1].Value = editForm.ItemName;
                row.Cells[2].Value = editForm.Category;
                row.Cells[3].Value = editForm.Price;
                row.Cells[4].Value = editForm.Description;
                row.Cells[5].Value = editForm.Available;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvMenu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this item?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvMenu.Rows.Remove(dgvMenu.SelectedRows[0]);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvMenu.Rows.Clear();
            LoadSampleData();
        }

        private void label1_Click(object sender, EventArgs e) { }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}