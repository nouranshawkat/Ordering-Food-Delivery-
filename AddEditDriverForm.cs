using System;
using System.Windows.Forms;
using System.Linq;  
namespace MyApp
{
    public partial class AddEditDriverForm : Form
    {
        public AddEditDriverForm()
        {
            InitializeComponent();

            // Populate vehicle items exactly as specified
            cboVehicle.Items.AddRange(new object[] { "plain", "Copy", "Motorcycle", "Car", "Van", "Bicycle" });

            // sensible defaults
            chkActive.Checked = true;
            this.AcceptButton = btnSave;
            this.CancelButton = btnCancel;
        }

        // Switch title at runtime to Edit/Add
        public void SetEditMode(bool isEdit)
        {
            Text = isEdit ? "Edit Driver" : "Add Driver";
        }

        // Expose the entered values
        public string DriverName
        {
            get => txtName.Text.Trim();
            set => txtName.Text = value;
        }

        public string PhoneNumber
        {
            get => txtPhone.Text.Trim();
            set => txtPhone.Text = value;
        }

        public string VehicleType
        {
            get => cboVehicle.SelectedItem?.ToString() ?? string.Empty;
            set
            {
                if (value == null) return;
                if (!cboVehicle.Items.Contains(value))
                    cboVehicle.Items.Add(value);
                cboVehicle.SelectedItem = value;
            }
        }

        public string LicenseNumber
        {
            get => txtLicense.Text.Trim();
            set => txtLicense.Text = value;
        }

        public bool IsActive
        {
            get => chkActive.Checked;
            set => chkActive.Checked = value;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields marked with *
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Full Name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                MessageBox.Show("Phone Number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPhone.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtLicense.Text))
            {
                MessageBox.Show("License Number is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtLicense.Focus();
                return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void AddEditDriverForm_Load(object sender, EventArgs e)
        {

        }
    }
}
