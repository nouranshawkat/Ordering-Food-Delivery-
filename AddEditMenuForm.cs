using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class AddEditMenuForm : Form
    {
        private bool _isEditMode;

        public AddEditMenuForm()
        {
            InitializeComponent();

            // Populate availability options
            cboAvailable.Items.AddRange(new object[] { "Yes", "No" });
            cboAvailable.SelectedIndex = 0;

            // Sensible defaults
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        // Switch title at runtime to Edit/Add
        public void SetEditMode(bool isEdit)
        {
            _isEditMode = isEdit;
            this.Text = isEdit ? "Edit Menu Item" : "Add Menu Item";
            btnSave.Text = isEdit ? "Update" : "Save";
        }

        // Expose the entered values
        public string ItemName
        {
            get => txtName.Text.Trim();
            set => txtName.Text = value;
        }

        public string Category
        {
            get => txtCategory.Text.Trim();
            set => txtCategory.Text = value;
        }

        public string Price
        {
            get => txtPrice.Text.Trim();
            set => txtPrice.Text = value;
        }

        public string Description
        {
            get => txtDescription.Text.Trim();
            set => txtDescription.Text = value;
        }

        public string Available
        {
            get => cboAvailable.SelectedItem?.ToString() ?? "Yes";
            set
            {
                if (value == null) return;
                if (!cboAvailable.Items.Contains(value))
                    cboAvailable.Items.Add(value);
                cboAvailable.SelectedItem = value;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields marked with *
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Item Name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Price is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrice.Focus();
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