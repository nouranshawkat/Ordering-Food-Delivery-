using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class OrdersForm : Form
    {
        public OrdersForm()
        {
            InitializeComponent();
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            dgvOrders.Rows.Add("1001", "Ahmed Hassan", "01001234567", "Cairo, Nasr City", "Pizza x2, Pepsi x1", "EGP 250", "Delivered", "Mohamed Ali", "11/05/2026");
            dgvOrders.Rows.Add("1002", "Sara Mohammed", "01009876543", "Cairo, Maadi", "Burger x3", "EGP 180", "Preparing", "-", "11/05/2026");
            dgvOrders.Rows.Add("1003", "Omar Khaled", "01005551234", "Giza, Dokki", "Fried Chicken x1, Rice x2", "EGP 320", "Out for Delivery", "Hassan Nour", "11/05/2026");
            dgvOrders.Rows.Add("1004", "Laila Ahmed", "01003334444", "Cairo, Heliopolis", "Pasta x2", "EGP 150", "Pending", "-", "11/05/2026");
            dgvOrders.Rows.Add("1005", "Youssef Samir", "01007778888", "Giza, Mohandessin", "Kofta x1, Salad x1", "EGP 200", "Cancelled", "-", "10/05/2026");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditOrderForm();
            addForm.OrderID = (1000 + dgvOrders.Rows.Count + 1).ToString();
            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                dgvOrders.Rows.Add(
                    addForm.OrderID,
                    addForm.CustomerName,
                    addForm.Phone,
                    addForm.Address,
                    addForm.Items,
                    addForm.Total,
                    addForm.Status,
                    addForm.Driver,
                    addForm.OrderDate
                );
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an order first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dgvOrders.SelectedRows[0];
            var editForm = new AddEditOrderForm();
            editForm.SetEditMode(true);
            editForm.OrderID = row.Cells[0].Value.ToString();
            editForm.CustomerName = row.Cells[1].Value.ToString();
            editForm.Phone = row.Cells[2].Value.ToString();
            editForm.Address = row.Cells[3].Value.ToString();
            editForm.Items = row.Cells[4].Value.ToString();
            editForm.Total = row.Cells[5].Value.ToString();
            editForm.Status = row.Cells[6].Value.ToString();
            editForm.Driver = row.Cells[7].Value.ToString();
            editForm.OrderDate = row.Cells[8].Value.ToString();

            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                row.Cells[1].Value = editForm.CustomerName;
                row.Cells[2].Value = editForm.Phone;
                row.Cells[3].Value = editForm.Address;
                row.Cells[4].Value = editForm.Items;
                row.Cells[5].Value = editForm.Total;
                row.Cells[6].Value = editForm.Status;
                row.Cells[7].Value = editForm.Driver;
                row.Cells[8].Value = editForm.OrderDate;
                UpdateRowColor(row);
            }
        }

        private void btnStatus_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an order first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string[] statuses = { "Pending", "Confirmed", "Preparing", "Out for Delivery", "Delivered", "Cancelled" };
            var row = dgvOrders.SelectedRows[0];
            string currentStatus = row.Cells[6].Value.ToString();

            // Simple cycle through statuses
            int idx = Array.IndexOf(statuses, currentStatus);
            if (idx >= 0 && idx < statuses.Length - 1)
                row.Cells[6].Value = statuses[idx + 1];
            else
                row.Cells[6].Value = statuses[0];

            // Update color
            UpdateRowColor(row);
        }

        private void UpdateRowColor(DataGridViewRow row)
        {
            string status = row.Cells[6].Value.ToString();
            switch (status)
            {
                case "Delivered":
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 255, 220);
                    break;
                case "Cancelled":
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
                    break;
                case "Out for Delivery":
                    row.DefaultCellStyle.BackColor = Color.FromArgb(220, 240, 255);
                    break;
                default:
                    row.DefaultCellStyle.BackColor = Color.White;
                    break;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvOrders.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select an order first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Cancel this order?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dgvOrders.SelectedRows[0].Cells[6].Value = "Cancelled";
                UpdateRowColor(dgvOrders.SelectedRows[0]);
            }
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print receipt feature coming soon!", "Info",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dgvOrders.Rows.Clear();
            LoadSampleData();
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvOrders_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}