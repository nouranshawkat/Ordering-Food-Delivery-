using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class AddEditStockForm : Form
    {
        private bool _isEditMode;

        public AddEditStockForm()
        {
            InitializeComponent();
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        public void SetEditMode(bool isEdit)
        {
            _isEditMode = isEdit;
            this.Text = isEdit ? "Edit Stock Item" : "Add Stock Item";
            btnSave.Text = isEdit ? "Update" : "Save";
        }

        public string ItemName
        {
            get => txtItemName?.Text ?? string.Empty;
            set { if (txtItemName != null) txtItemName.Text = value; }
        }

        public string Category
        {
            get => txtCategory?.Text ?? string.Empty;
            set { if (txtCategory != null) txtCategory.Text = value; }
        }

        public string Quantity
        {
            get => txtQty?.Text ?? string.Empty;
            set { if (txtQty != null) txtQty.Text = value; }
        }

        public string Unit
        {
            get => cboUnit?.Text ?? string.Empty;
            set { if (cboUnit != null) cboUnit.Text = value; }
        }

        public string MinLevel
        {
            get => txtMinLevel?.Text ?? string.Empty;
            set { if (txtMinLevel != null) txtMinLevel.Text = value; }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                MessageBox.Show("Item Name is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtItemName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtQty.Text))
            {
                MessageBox.Show("Quantity is required.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQty.Focus();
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