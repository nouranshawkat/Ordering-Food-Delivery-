using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Menu : Form
    {
        private DataGridView dgvMenu;

        public Menu()
        {
            InitializeComponent();

            dgvMenu = new DataGridView
            {
                Dock = DockStyle.Fill,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = true,
                ReadOnly = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                MultiSelect = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            // Define columns (matching your sample data)
            dgvMenu.Columns.Add("Id", "ID");
            dgvMenu.Columns.Add("Name", "Name");
            dgvMenu.Columns.Add("Category", "Category");
            dgvMenu.Columns.Add("Price", "Price");
            dgvMenu.Columns.Add("Description", "Description");
            dgvMenu.Columns.Add("Available", "Available");

            // Add the DataGridView to the form's Controls
            Controls.Add(dgvMenu);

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
            MessageBox.Show("Add Menu Item dialog coming soon!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvMenu.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an item first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            MessageBox.Show("Edit Menu Item dialog coming soon!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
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
    }
}