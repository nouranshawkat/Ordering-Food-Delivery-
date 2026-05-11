using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Welcomeform : Form
    {
        public Welcomeform()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // 1. Initialize the Loginform
            Loginform login = new Loginform();

            // 2. Show the Loginform to the user
            login.Show();

            // 3. Hide the current form (the one with the Order button)
            this.Hide();
        }

        private void Welcomeform_Load(object sender, EventArgs e)
        {

        }
    }
}
