////namespace RBMiniHardwareSalesSystem
////{
////    partial class FrmAddItem
////    {
////        /// <summary>
////        /// Required designer variable.
////        /// </summary>
////        private System.ComponentModel.IContainer components = null;

////        /// <summary>
////        /// Clean up any resources being used.
////        /// </summary>
////        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
////        protected override void Dispose(bool disposing)
////        {
////            if (disposing && (components != null))
////            {
////                components.Dispose();
////            }
////            base.Dispose(disposing);
////        }

////        #region Windows Form Designer generated code

////        /// <summary>
////        /// Required method for Designer support - do not modify
////        /// the contents of this method with the code editor.
////        /// </summary>
////        private void InitializeComponent()
////        {
////            txtItemName = new TextBox();
////            txtPrice = new TextBox();
////            btnSave = new Button();
////            btnCancel = new Button();
////            txtUnit = new TextBox();
////            SuspendLayout();
////            // 
////            // txtItemName
////            // 
////            txtItemName.Location = new Point(119, 80);
////            txtItemName.Name = "txtItemName";
////            txtItemName.PlaceholderText = "Item Name";
////            txtItemName.Size = new Size(100, 23);
////            txtItemName.TabIndex = 0;
////            // 
////            // txtPrice
////            // 
////            txtPrice.Location = new Point(119, 162);
////            txtPrice.Name = "txtPrice";
////            txtPrice.PlaceholderText = "Selling Price";
////            txtPrice.Size = new Size(100, 23);
////            txtPrice.TabIndex = 1;
////            // 
////            // btnSave
////            // 
////            btnSave.Location = new Point(119, 213);
////            btnSave.Name = "btnSave";
////            btnSave.Size = new Size(124, 45);
////            btnSave.TabIndex = 3;
////            btnSave.Text = "Save";
////            btnSave.UseVisualStyleBackColor = true;
////            btnSave.Click += btnSave_Click;
////            // 
////            // btnCancel
////            // 
////            btnCancel.Location = new Point(270, 215);
////            btnCancel.Name = "btnCancel";
////            btnCancel.Size = new Size(127, 41);
////            btnCancel.TabIndex = 4;
////            btnCancel.Text = "Cancel";
////            btnCancel.UseVisualStyleBackColor = true;
////            btnCancel.Click += btnCancel_Click;
////            // 
////            // txtUnit
////            // 
////            txtUnit.Location = new Point(119, 118);
////            txtUnit.Name = "txtUnit";
////            txtUnit.PlaceholderText = "Item Unit";
////            txtUnit.Size = new Size(100, 23);
////            txtUnit.TabIndex = 6;
////            // 
////            // FrmAddItem
////            // 
////            AutoScaleDimensions = new SizeF(7F, 15F);
////            AutoScaleMode = AutoScaleMode.Font;
////            ClientSize = new Size(800, 450);
////            Controls.Add(txtUnit);
////            Controls.Add(btnCancel);
////            Controls.Add(btnSave);
////            Controls.Add(txtPrice);
////            Controls.Add(txtItemName);
////            Name = "FrmAddItem";
////            Text = "FrmAddItem";
////            ResumeLayout(false);
////            PerformLayout();
////        }

////        #endregion

////        private TextBox txtItemName;
////        private TextBox txtPrice;
////        private Button btnSave;
////        private Button btnCancel;
////        private TextBox txtUnit;
////    }
////}


//namespace RBMiniHardwareSalesSystem
//{
//    partial class FrmAddItem
//    {
//        private System.ComponentModel.IContainer components = null;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        private void InitializeComponent()
//        {
//            // Initialize controls
//            txtItemName = new TextBox();
//            txtUnit = new TextBox();
//            txtPrice = new TextBox();
//            btnSave = new Button();
//            btnCancel = new Button();
//            lblTitle = new Label();

//            SuspendLayout();

//            // Form Colors
//            BackColor = Color.FromArgb(240, 240, 245); // soft gray background
//            ClientSize = new Size(450, 300);
//            StartPosition = FormStartPosition.CenterScreen;
//            Text = "Add Item";

//            // 
//            // lblTitle
//            // 
//            lblTitle.Text = "Add New Item";
//            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
//            lblTitle.ForeColor = Color.FromArgb(20, 33, 61); // deep blue text
//            lblTitle.Location = new Point(120, 20);
//            lblTitle.Size = new Size(250, 35);

//            // 
//            // txtItemName
//            // 
//            txtItemName.Location = new Point(120, 80);
//            txtItemName.Name = "txtItemName";
//            txtItemName.PlaceholderText = "Item Name";
//            txtItemName.Size = new Size(200, 25);
//            txtItemName.TabIndex = 0;
//            txtItemName.BackColor = Color.White;
//            txtItemName.ForeColor = Color.FromArgb(20, 33, 61);
//            txtItemName.BorderStyle = BorderStyle.FixedSingle;

//            // 
//            // txtUnit
//            // 
//            txtUnit.Location = new Point(120, 120);
//            txtUnit.Name = "txtUnit";
//            txtUnit.PlaceholderText = "Unit (pc/kg/can/etc)";
//            txtUnit.Size = new Size(200, 25);
//            txtUnit.TabIndex = 1;
//            txtUnit.BackColor = Color.White;
//            txtUnit.ForeColor = Color.FromArgb(20, 33, 61);
//            txtUnit.BorderStyle = BorderStyle.FixedSingle;

//            // 
//            // txtPrice
//            // 
//            txtPrice.Location = new Point(120, 160);
//            txtPrice.Name = "txtPrice";
//            txtPrice.PlaceholderText = "Selling Price";
//            txtPrice.Size = new Size(200, 25);
//            txtPrice.TabIndex = 2;
//            txtPrice.BackColor = Color.White;
//            txtPrice.ForeColor = Color.FromArgb(20, 33, 61);
//            txtPrice.BorderStyle = BorderStyle.FixedSingle;

//            // 
//            // btnSave
//            // 
//            btnSave.Location = new Point(120, 210);
//            btnSave.Name = "btnSave";
//            btnSave.Size = new Size(95, 35);
//            btnSave.TabIndex = 3;
//            btnSave.Text = "Save";
//            btnSave.BackColor = Color.FromArgb(255, 123, 0); // accent orange
//            btnSave.ForeColor = Color.White;
//            btnSave.FlatStyle = FlatStyle.Flat;
//            btnSave.FlatAppearance.BorderSize = 0;
//            btnSave.Click += btnSave_Click;

//            // 
//            // btnCancel
//            // 
//            btnCancel.Location = new Point(225, 210);
//            btnCancel.Name = "btnCancel";
//            btnCancel.Size = new Size(95, 35);
//            btnCancel.TabIndex = 4;
//            btnCancel.Text = "Cancel";
//            btnCancel.BackColor = Color.FromArgb(20, 33, 61); // deep blue
//            btnCancel.ForeColor = Color.White;
//            btnCancel.FlatStyle = FlatStyle.Flat;
//            btnCancel.FlatAppearance.BorderSize = 0;
//            btnCancel.Click += btnCancel_Click;

//            // Add controls
//            Controls.Add(lblTitle);
//            Controls.Add(txtItemName);
//            Controls.Add(txtUnit);
//            Controls.Add(txtPrice);
//            Controls.Add(btnSave);
//            Controls.Add(btnCancel);

//            ResumeLayout(false);
//            PerformLayout();
//        }

//        #endregion

//        private TextBox txtItemName;
//        private TextBox txtUnit;
//        private TextBox txtPrice;
//        private Button btnSave;
//        private Button btnCancel;
//        private Label lblTitle;
//    }
//}



namespace RBMiniHardwareSalesSystem
{
    partial class FrmAddItem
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            txtItemName = new TextBox();
            txtUnit = new TextBox();
            txtPrice = new TextBox();
            txtStock = new TextBox(); // NEW FIELD
            btnSave = new Button();
            btnCancel = new Button();
            lblTitle = new Label();

            SuspendLayout();

            // Form settings
            BackColor = Color.FromArgb(240, 240, 245);
            ClientSize = new Size(450, 350);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Item";

            // Title
            lblTitle.Text = "Add New Item";
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(20, 33, 61);
            lblTitle.Location = new Point(120, 20);
            lblTitle.Size = new Size(250, 35);

            // Item Name
            txtItemName.Location = new Point(120, 80);
            txtItemName.PlaceholderText = "Item Name";
            txtItemName.Size = new Size(200, 25);
            txtItemName.BackColor = Color.White;
            txtItemName.ForeColor = Color.FromArgb(20, 33, 61);
            txtItemName.BorderStyle = BorderStyle.FixedSingle;

            // Unit
            txtUnit.Location = new Point(120, 120);
            txtUnit.PlaceholderText = "Unit (pc/kg/etc)";
            txtUnit.Size = new Size(200, 25);
            txtUnit.BackColor = Color.White;
            txtUnit.ForeColor = Color.FromArgb(20, 33, 61);
            txtUnit.BorderStyle = BorderStyle.FixedSingle;

            // Price
            txtPrice.Location = new Point(120, 160);
            txtPrice.PlaceholderText = "Selling Price";
            txtPrice.Size = new Size(200, 25);
            txtPrice.BackColor = Color.White;
            txtPrice.ForeColor = Color.FromArgb(20, 33, 61);
            txtPrice.BorderStyle = BorderStyle.FixedSingle;

            // Stock
            txtStock.Location = new Point(120, 200);
            txtStock.PlaceholderText = "Quantity In Stock";
            txtStock.Size = new Size(200, 25);
            txtStock.BackColor = Color.White;
            txtStock.ForeColor = Color.FromArgb(20, 33, 61);
            txtStock.BorderStyle = BorderStyle.FixedSingle;

            // Save Button
            btnSave.Location = new Point(120, 250);
            btnSave.Size = new Size(95, 35);
            btnSave.Text = "Save";
            btnSave.BackColor = Color.FromArgb(255, 123, 0);
            btnSave.ForeColor = Color.White;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.Click += btnSave_Click;

            // Cancel Button
            btnCancel.Location = new Point(225, 250);
            btnCancel.Size = new Size(95, 35);
            btnCancel.Text = "Cancel";
            btnCancel.BackColor = Color.FromArgb(20, 33, 61);
            btnCancel.ForeColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.Click += btnCancel_Click;

            // Add controls
            Controls.Add(lblTitle);
            Controls.Add(txtItemName);
            Controls.Add(txtUnit);
            Controls.Add(txtPrice);
            Controls.Add(txtStock); // add new control
            Controls.Add(btnSave);
            Controls.Add(btnCancel);

            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtItemName;
        private TextBox txtUnit;
        private TextBox txtPrice;
        private TextBox txtStock; // NEW FIELD
        private Button btnSave;
        private Button btnCancel;
        private Label lblTitle;
    }
}
