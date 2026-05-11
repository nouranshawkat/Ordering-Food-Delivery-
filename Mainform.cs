using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Mainform : Form
    {
        public Mainform()
        {
            InitializeComponent();
        }

        private void LoadChildForm(Form childForm)
        {
            panelContent.Controls.Clear();
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;
            panelContent.Controls.Add(childForm);
            childForm.Show();
        }

        private void btnMenu_Click_1(object sender, EventArgs e)
        {
            var menu = new Menu();  // ✅ FIXED: was MenuForm
            LoadChildForm(menu);
        }

        private void btnDrivers_Click_1(object sender, EventArgs e)
        {
            var drivers = new DriversForm();  // ✅ FIXED: was DriverForm
            LoadChildForm(drivers);
        }

        private void btnStock_Click_1(object sender, EventArgs e)
        {
            var stock = new StockForm();  // ✅ Correct
            LoadChildForm(stock);
        }

        private void btnOrders_Click_1(object sender, EventArgs e)
        {
            var orders = new OrdersForm();  // ✅ FIXED: was commented out
            LoadChildForm(orders);
        }

        private void btnLogout_Click_1(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                Welcomeform welcome = new Welcomeform();
                welcome.Show();
                this.Hide();
            }
        }

        private void lblWelcome_Click(object sender, EventArgs e) { }
        private void lblAdmin_Click(object sender, EventArgs e) { }

        private void picLogo_Click(object sender, EventArgs e)
        {

        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void Mainform_Load(object sender, EventArgs e)
        {

        }
    }
}