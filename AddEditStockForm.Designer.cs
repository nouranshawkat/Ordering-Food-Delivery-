using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    partial class AddEditStockForm
    {
        private Label labelItemName;
        private TextBox txtItemName;
        private Label labelCategory;
        private TextBox txtCategory;
        private Label labelQty;
        private TextBox txtQty;
        private Label labelUnit;
        private ComboBox cboUnit;
        private Label labelMinLevel;
        private TextBox txtMinLevel;
        private Button btnSave;
        private Button btnCancel;

        private void InitializeComponent()
        {
            this.labelItemName = new Label();
            this.txtItemName = new TextBox();
            this.labelCategory = new Label();
            this.txtCategory = new TextBox();
            this.labelQty = new Label();
            this.txtQty = new TextBox();
            this.labelUnit = new Label();
            this.cboUnit = new ComboBox();
            this.labelMinLevel = new Label();
            this.txtMinLevel = new TextBox();
            this.btnSave = new Button();
            this.btnCancel = new Button();

            // Form
            this.ClientSize = new Size(450, 400);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.StartPosition = FormStartPosition.CenterParent;
            this.Controls.AddRange(new Control[]
            {
                this.labelItemName, this.txtItemName,
                this.labelCategory, this.txtCategory,
                this.labelQty, this.txtQty,
                this.labelUnit, this.cboUnit,
                this.labelMinLevel, this.txtMinLevel,
                this.btnSave, this.btnCancel
            });

            // Label Item Name
            this.labelItemName.AutoSize = true;
            this.labelItemName.Text = "Item Name *";
            this.labelItemName.Location = new Point(25, 60);

            // txtItemName
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Location = new Point(25, 85);
            this.txtItemName.Size = new Size(380, 28);

            // Label Category
            this.labelCategory.AutoSize = true;
            this.labelCategory.Text = "Category";
            this.labelCategory.Location = new Point(25, 120);

            // txtCategory
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Location = new Point(25, 145);
            this.txtCategory.Size = new Size(380, 28);

            // Label Quantity
            this.labelQty.AutoSize = true;
            this.labelQty.Text = "Quantity *";
            this.labelQty.Location = new Point(25, 180);

            // txtQty
            this.txtQty.Name = "txtQty";
            this.txtQty.Location = new Point(25, 205);
            this.txtQty.Size = new Size(180, 28);

            // Label Unit
            this.labelUnit.AutoSize = true;
            this.labelUnit.Text = "Unit";
            this.labelUnit.Location = new Point(225, 180);

            // cboUnit
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            this.cboUnit.Location = new Point(225, 205);
            this.cboUnit.Size = new Size(180, 28);
            this.cboUnit.Items.AddRange(new object[] { "kg", "pcs", "liters", "boxes", "grams" });

            // Label Min Level
            this.labelMinLevel.AutoSize = true;
            this.labelMinLevel.Text = "Min Level (Alert)";
            this.labelMinLevel.Location = new Point(25, 245);

            // txtMinLevel
            this.txtMinLevel.Name = "txtMinLevel";
            this.txtMinLevel.Location = new Point(25, 270);
            this.txtMinLevel.Size = new Size(180, 28);

            // btnSave
            this.btnSave.Name = "btnSave";
            this.btnSave.Text = "Save";
            this.btnSave.Location = new Point(25, 315);
            this.btnSave.Size = new Size(180, 40);
            this.btnSave.BackColor = Color.FromArgb(34, 139, 34);
            this.btnSave.ForeColor = Color.White;
            this.btnSave.FlatStyle = FlatStyle.System;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Text = "Cancel";
            this.btnCancel.Location = new Point(225, 315);
            this.btnCancel.Size = new Size(180, 40);
            this.btnCancel.BackColor = Color.Gray;
            this.btnCancel.ForeColor = Color.White;
            this.btnCancel.FlatStyle = FlatStyle.System;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
        }
    }
}