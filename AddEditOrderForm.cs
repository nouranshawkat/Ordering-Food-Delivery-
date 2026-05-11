using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class AddEditOrderForm : Form
    {
        private bool _isEditMode;

        public AddEditOrderForm()
        {
            InitializeComponent();

            // Populate status options
            cboStatus.Items.AddRange(new object[] { "Pending", "Confirmed", "Preparing", "Out for Delivery", "Delivered", "Cancelled" });
            cboStatus.SelectedIndex = 0;

            // Populate driver options (could be loaded dynamically)
            cboDriver.Items.AddRange(new object[] { "-", "Mohamed Ali", "Hassan Nour", "Ahmed Samir" });
            cboDriver.SelectedIndex = 0;

            // Set date to today
            dtpDate.Value = DateTime.Now;

            // Sensible defaults
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        // Switch title at runtime to Edit/Add
        public void SetEditMode(bool isEdit)
        {
            _isEditMode = isEdit;
            this.Text = isEdit ? "Edit Order" : "New Order";
            btnSave.Text = isEdit ? "Update" : "Save";
        }

        // Expose the entered values
        public string OrderID
        {
            get => txtOrderID.Text.Trim();
            set => txtOrderID.Text = value;
        }

        public string CustomerName
        {
            get => txtCustomer.Text.Trim();
            set => txtCustomer.Text = value;
        }

        public string Phone
        {
            get => txtPhone.Text.Trim();
            set => txtPhone.Text = value;
        }

        public string Address
        {
            get => txtAddress.Text.Trim();
            set => txtAddress.Text = value;
        }

        public string Items
        {
            get => txtItems.Text.Trim();
            set => txtItems.Text = value;
        }

        public string Total
        {
            get => txtTotal.Text.Trim();
            set => txtTotal.Text = value;
        }

        public string Status
        {
            get => cboStatus.SelectedItem?.ToString() ?? "Pending";
            set
            {
                if (value == null) return;
                if (!cboStatus.Items.Contains(value))
                    cboStatus.Items.Add(value);
                cboStatus.SelectedItem = value;
            }
        }

        public string Driver
        {
            get => cboDriver.SelectedItem?.ToString() ?? "-";
            set
            {
                if (value == null) return;
                if (!cboDriver.Items.Contains(value))
                    cboDriver.Items.Add(value);
                cboDriver.SelectedItem = value;
            }
        }

        public string OrderDate
        {
            get => dtpDate.Value.ToShortDateString();
            set
            {
                if (DateTime.TryParse(value, out DateTime dt))
                    dtpDate.Value = dt;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields marked with *
            if (string.IsNullOrWhiteSpace(txtCustomer.Text))
            {
                MessageBox.Show("Customer Name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCustomer.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Phone Number is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Address is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAddress.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtItems.Text))
            {
                MessageBox.Show("Items are required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtItems.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTotal.Text))
            {
                MessageBox.Show("Total is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTotal.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}