using MyApp;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class DriversForm : Form
    {
        public DriversForm()
        {
            InitializeComponent();
            LoadSampleData();
        }

        private void LoadSampleData()
        {
            dataGridView1.Rows.Add("1", "Mohamed Ali", "01001234567", "Motorcycle", "ABC-123", "Active");
            dataGridView1.Rows.Add("2", "Hassan Nour", "01009876543", "Car", "XYZ-789", "Active");
            dataGridView1.Rows.Add("3", "Ahmed Samir", "01005551234", "Bicycle", "BIK-456", "Inactive");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            var addForm = new AddEditDriverForm();
            if (addForm.ShowDialog(this) == DialogResult.OK)
            {
                dataGridView1.Rows.Add(
                    (dataGridView1.Rows.Count + 1).ToString(),
                    addForm.DriverName,
                    addForm.PhoneNumber,
                    addForm.VehicleType,
                    addForm.LicenseNumber,
                    addForm.IsActive ? "Active" : "Inactive"
                );
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a driver first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var row = dataGridView1.SelectedRows[0];
            var editForm = new AddEditDriverForm();
            editForm.SetEditMode(true);
            editForm.DriverName = row.Cells[1].Value.ToString();
            editForm.PhoneNumber = row.Cells[2].Value.ToString();
            editForm.VehicleType = row.Cells[3].Value.ToString();
            editForm.LicenseNumber = row.Cells[4].Value.ToString();
            editForm.IsActive = row.Cells[5].Value.ToString() == "Active";

            if (editForm.ShowDialog(this) == DialogResult.OK)
            {
                row.Cells[1].Value = editForm.DriverName;
                row.Cells[2].Value = editForm.PhoneNumber;
                row.Cells[3].Value = editForm.VehicleType;
                row.Cells[4].Value = editForm.LicenseNumber;
                row.Cells[5].Value = editForm.IsActive ? "Active" : "Inactive";
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a driver first!", "Warning",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Delete this driver?", "Confirm",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                dataGridView1.Rows.Remove(dataGridView1.SelectedRows[0]);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            dataGridView1.Rows.Clear();
            LoadSampleData();
        }

        private void pictureBoxClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e) { }
    }
}