using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace WindowsFormsApp1
{
    public partial class Ordering : Form
    {
        public Ordering()
        {
            InitializeComponent();
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Ordering_Load(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(textBox5.Text))
            {
                MessageBox.Show("Please enter your name!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox5.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Please enter your phone number!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Focus();
                return;
            }

            if (comboBox1.SelectedItem == null)
            {
                MessageBox.Show("Please select a food item!", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                comboBox1.Focus();
                return;
            }

            // Build order summary
            StringBuilder orderSummary = new StringBuilder();
            orderSummary.AppendLine("Order Summary:");
            orderSummary.AppendLine($"Name: {textBox5.Text}");
            orderSummary.AppendLine($"Phone: {textBox1.Text}");
            orderSummary.AppendLine($"Item: {comboBox1.SelectedItem}");
            orderSummary.AppendLine($"Quantity: {comboBox2.SelectedItem ?? "1"}");
            orderSummary.AppendLine($"Drink: {comboBox3.SelectedItem ?? "None"}");
            orderSummary.AppendLine($"Dessert: {comboBox4.SelectedItem ?? "None"}");

            MessageBox.Show(orderSummary.ToString(), "Order Submitted",
                MessageBoxButtons.OK, MessageBoxIcon.Information);

            // Optionally clear form or close
            DialogResult = DialogResult.OK;
        }
    }
}