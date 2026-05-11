using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    partial class AddEditStockForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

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
            this.labelItemName = new System.Windows.Forms.Label();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.labelCategory = new System.Windows.Forms.Label();
            this.txtCategory = new System.Windows.Forms.TextBox();
            this.labelQty = new System.Windows.Forms.Label();
            this.txtQty = new System.Windows.Forms.TextBox();
            this.labelUnit = new System.Windows.Forms.Label();
            this.cboUnit = new System.Windows.Forms.ComboBox();
            this.labelMinLevel = new System.Windows.Forms.Label();
            this.txtMinLevel = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.textBox1 = new System.Windows.Forms.TextBox();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // labelItemName
            // 
            this.labelItemName.AutoSize = true;
            this.labelItemName.Location = new System.Drawing.Point(46, 83);
            this.labelItemName.Name = "labelItemName";
            this.labelItemName.Size = new System.Drawing.Size(97, 20);
            this.labelItemName.TabIndex = 0;
            this.labelItemName.Text = "Item Name *";
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(46, 108);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.Size = new System.Drawing.Size(380, 26);
            this.txtItemName.TabIndex = 1;
            // 
            // labelCategory
            // 
            this.labelCategory.AutoSize = true;
            this.labelCategory.Location = new System.Drawing.Point(46, 143);
            this.labelCategory.Name = "labelCategory";
            this.labelCategory.Size = new System.Drawing.Size(73, 20);
            this.labelCategory.TabIndex = 2;
            this.labelCategory.Text = "Category";
            // 
            // txtCategory
            // 
            this.txtCategory.Location = new System.Drawing.Point(46, 168);
            this.txtCategory.Name = "txtCategory";
            this.txtCategory.Size = new System.Drawing.Size(380, 26);
            this.txtCategory.TabIndex = 3;
            // 
            // labelQty
            // 
            this.labelQty.AutoSize = true;
            this.labelQty.Location = new System.Drawing.Point(46, 203);
            this.labelQty.Name = "labelQty";
            this.labelQty.Size = new System.Drawing.Size(78, 20);
            this.labelQty.TabIndex = 4;
            this.labelQty.Text = "Quantity *";
            // 
            // txtQty
            // 
            this.txtQty.Location = new System.Drawing.Point(46, 228);
            this.txtQty.Name = "txtQty";
            this.txtQty.Size = new System.Drawing.Size(180, 26);
            this.txtQty.TabIndex = 5;
            // 
            // labelUnit
            // 
            this.labelUnit.AutoSize = true;
            this.labelUnit.Location = new System.Drawing.Point(246, 203);
            this.labelUnit.Name = "labelUnit";
            this.labelUnit.Size = new System.Drawing.Size(38, 20);
            this.labelUnit.TabIndex = 6;
            this.labelUnit.Text = "Unit";
            // 
            // cboUnit
            // 
            this.cboUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboUnit.Items.AddRange(new object[] {
            "kg",
            "pcs",
            "liters",
            "boxes",
            "grams"});
            this.cboUnit.Location = new System.Drawing.Point(246, 228);
            this.cboUnit.Name = "cboUnit";
            this.cboUnit.Size = new System.Drawing.Size(180, 28);
            this.cboUnit.TabIndex = 7;
            // 
            // labelMinLevel
            // 
            this.labelMinLevel.AutoSize = true;
            this.labelMinLevel.Location = new System.Drawing.Point(46, 268);
            this.labelMinLevel.Name = "labelMinLevel";
            this.labelMinLevel.Size = new System.Drawing.Size(122, 20);
            this.labelMinLevel.TabIndex = 8;
            this.labelMinLevel.Text = "Min Level (Alert)";
            // 
            // txtMinLevel
            // 
            this.txtMinLevel.Location = new System.Drawing.Point(46, 293);
            this.txtMinLevel.Name = "txtMinLevel";
            this.txtMinLevel.Size = new System.Drawing.Size(180, 26);
            this.txtMinLevel.TabIndex = 9;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(139)))), ((int)(((byte)(34)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(46, 338);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(180, 40);
            this.btnSave.TabIndex = 10;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.BackColor = System.Drawing.Color.Gray;
            this.btnCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btnCancel.ForeColor = System.Drawing.Color.White;
            this.btnCancel.Location = new System.Drawing.Point(246, 338);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(180, 40);
            this.btnCancel.TabIndex = 11;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = false;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.panel1.Controls.Add(this.textBox1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(463, 60);
            this.panel1.TabIndex = 12;
            // 
            // textBox1
            // 
            this.textBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(0)))));
            this.textBox1.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.textBox1.Font = new System.Drawing.Font("Calibri", 16F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.textBox1.ForeColor = System.Drawing.Color.White;
            this.textBox1.Location = new System.Drawing.Point(135, 12);
            this.textBox1.Name = "textBox1";
            this.textBox1.Size = new System.Drawing.Size(197, 40);
            this.textBox1.TabIndex = 0;
            this.textBox1.Text = "Stock details";
            // 
            // AddEditStockForm
            // 
            this.ClientSize = new System.Drawing.Size(463, 427);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.labelItemName);
            this.Controls.Add(this.txtItemName);
            this.Controls.Add(this.labelCategory);
            this.Controls.Add(this.txtCategory);
            this.Controls.Add(this.labelQty);
            this.Controls.Add(this.txtQty);
            this.Controls.Add(this.labelUnit);
            this.Controls.Add(this.cboUnit);
            this.Controls.Add(this.labelMinLevel);
            this.Controls.Add(this.txtMinLevel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnCancel);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Name = "AddEditStockForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private Panel panel1;
        private TextBox textBox1;
    }
}