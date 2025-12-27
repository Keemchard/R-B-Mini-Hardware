//namespace RBMiniHardwareSalesSystem
//{
//    partial class FrmPurchaseOrder
//    {
//        /// <summary>
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary>
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            dgvOrder = new DataGridView();
//            cbItems = new ComboBox();
//            txtQuantity = new TextBox();
//            btnAdd = new Button();
//            btnRemove = new Button();
//            lblTotal = new Label();
//            btnPurchase = new Button();
//            btnCancel = new Button();
//            lblTitle = new Label();
//            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
//            SuspendLayout();
//            // 
//            // dgvOrder
//            // 
//            dgvOrder.BackgroundColor = Color.White;
//            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
//            dgvOrder.GridColor = Color.Gray;
//            dgvOrder.Location = new Point(98, 83);
//            dgvOrder.Name = "dgvOrder";
//            dgvOrder.Size = new Size(950, 250);
//            dgvOrder.TabIndex = 1;
//            // 
//            // cbItems
//            // 
//            cbItems.BackColor = Color.White;
//            cbItems.ForeColor = Color.FromArgb(20, 33, 61);
//            cbItems.Location = new Point(131, 393);
//            cbItems.Name = "cbItems";
//            cbItems.Size = new Size(200, 23);
//            cbItems.TabIndex = 2;
//            cbItems.SelectedIndexChanged += cbItems_SelectedIndexChanged;
//            // 
//            // txtQuantity
//            // 
//            txtQuantity.BackColor = Color.White;
//            txtQuantity.ForeColor = Color.FromArgb(20, 33, 61);
//            txtQuantity.Location = new Point(337, 393);
//            txtQuantity.Name = "txtQuantity";
//            txtQuantity.PlaceholderText = "Quantity";
//            txtQuantity.Size = new Size(100, 23);
//            txtQuantity.TabIndex = 3;
//            // 
//            // btnAdd
//            // 
//            btnAdd.BackColor = Color.FromArgb(255, 123, 0);
//            btnAdd.FlatAppearance.BorderSize = 0;
//            btnAdd.FlatStyle = FlatStyle.Flat;
//            btnAdd.ForeColor = Color.White;
//            btnAdd.Location = new Point(443, 393);
//            btnAdd.Name = "btnAdd";
//            btnAdd.Size = new Size(90, 30);
//            btnAdd.TabIndex = 4;
//            btnAdd.Text = "Add";
//            btnAdd.UseVisualStyleBackColor = false;
//            btnAdd.Click += btnAdd_Click;
//            // 
//            // btnRemove
//            // 
//            btnRemove.BackColor = Color.FromArgb(20, 33, 61);
//            btnRemove.FlatAppearance.BorderSize = 0;
//            btnRemove.FlatStyle = FlatStyle.Flat;
//            btnRemove.ForeColor = Color.White;
//            btnRemove.Location = new Point(539, 393);
//            btnRemove.Name = "btnRemove";
//            btnRemove.Size = new Size(90, 30);
//            btnRemove.TabIndex = 5;
//            btnRemove.Text = "Remove";
//            btnRemove.UseVisualStyleBackColor = false;
//            btnRemove.Click += btnRemove_Click;
//            // 
//            // lblTotal
//            // 
//            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
//            lblTotal.ForeColor = Color.FromArgb(20, 33, 61);
//            lblTotal.Location = new Point(683, 356);
//            lblTotal.Name = "lblTotal";
//            lblTotal.Size = new Size(250, 30);
//            lblTotal.TabIndex = 6;
//            lblTotal.Text = "Total: $0.00";
//            // 
//            // btnPurchase
//            // 
//            btnPurchase.BackColor = Color.FromArgb(255, 123, 0);
//            btnPurchase.FlatAppearance.BorderSize = 0;
//            btnPurchase.FlatStyle = FlatStyle.Flat;
//            btnPurchase.ForeColor = Color.White;
//            btnPurchase.Location = new Point(98, 454);
//            btnPurchase.Name = "btnPurchase";
//            btnPurchase.Size = new Size(120, 35);
//            btnPurchase.TabIndex = 7;
//            btnPurchase.Text = "Purchase";
//            btnPurchase.UseVisualStyleBackColor = false;
//            btnPurchase.Click += btnPurchase_Click;
//            // 
//            // btnCancel
//            // 
//            btnCancel.BackColor = Color.FromArgb(20, 33, 61);
//            btnCancel.FlatAppearance.BorderSize = 0;
//            btnCancel.FlatStyle = FlatStyle.Flat;
//            btnCancel.ForeColor = Color.White;
//            btnCancel.Location = new Point(228, 454);
//            btnCancel.Name = "btnCancel";
//            btnCancel.Size = new Size(120, 35);
//            btnCancel.TabIndex = 8;
//            btnCancel.Text = "Cancel";
//            btnCancel.UseVisualStyleBackColor = false;
//            btnCancel.Click += btnCancel_Click;
//            // 
//            // lblTitle
//            // 
//            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
//            lblTitle.ForeColor = Color.FromArgb(20, 33, 61);
//            lblTitle.Location = new Point(400, 10);
//            lblTitle.Name = "lblTitle";
//            lblTitle.Size = new Size(300, 40);
//            lblTitle.TabIndex = 0;
//            lblTitle.Text = "Purchase Order";
//            // 
//            // FrmPurchaseOrder
//            // 
//            //AutoScaleDimensions = new SizeF(7F, 15F);
//            //AutoScaleMode = AutoScaleMode.Font;
//            //ClientSize = new Size(1123, 576);
//            //Controls.Add(lblTitle);
//            //Controls.Add(btnCancel);
//            //Controls.Add(btnPurchase);
//            //Controls.Add(lblTotal);
//            //Controls.Add(btnRemove);
//            //Controls.Add(btnAdd);
//            //Controls.Add(txtQuantity);
//            //Controls.Add(cbItems);
//            //Controls.Add(dgvOrder);
//            //Name = "FrmPurchaseOrder";
//            //Text = "FrmPurchaseOrder";
//            //Load += FrmPurchaseOrder_Load;
//            //((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
//            //ResumeLayout(false);
//            //PerformLayout();
//            BackColor = Color.FromArgb(240, 240, 245);
//            ClientSize = new Size(1050, 550);
//            Controls.Add(lblTitle);
//            Controls.Add(dgvOrder);
//            Controls.Add(cbItems);
//            Controls.Add(txtQuantity);
//            Controls.Add(btnAdd);
//            Controls.Add(btnRemove);
//            Controls.Add(lblTotal);
//            Controls.Add(btnPurchase);
//            Controls.Add(btnCancel);
//            //Name = "FrmPurchaseOrder";
//            StartPosition = FormStartPosition.CenterScreen;
//            //Text = "Purchase Order";
//            Name = "FrmPurchaseOrder";
//            Text = "FrmPurchaseOrder";
//            Load += FrmPurchaseOrder_Load;
//            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
//            ResumeLayout(false);
//            PerformLayout();
//        }

//        #endregion

//        private DataGridView dgvOrder;
//        private ComboBox cbItems;
//        private TextBox txtQuantity;
//        private Button btnAdd;
//        private Button btnRemove;
//        private Label lblTotal;
//        private Button btnPurchase;
//        private Button btnCancel;
//        private Label lblTitle;
//    }
//}

namespace RBMiniHardwareSalesSystem
{
    partial class FrmPurchaseOrder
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
            dgvOrder = new DataGridView();
            cbItems = new ComboBox();
            txtQuantity = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            lblTotal = new Label();
            btnPurchase = new Button();
            btnCancel = new Button();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvOrder).BeginInit();
            SuspendLayout();
            // 
            // dgvOrder
            // 
            dgvOrder.BackgroundColor = Color.White;
            dgvOrder.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrder.GridColor = Color.Gray;
            dgvOrder.Location = new Point(50, 60);
            dgvOrder.Name = "dgvOrder";
            dgvOrder.Size = new Size(950, 250);
            dgvOrder.TabIndex = 1;
            // 
            // cbItems
            // 
            cbItems.BackColor = Color.White;
            cbItems.ForeColor = Color.FromArgb(20, 33, 61);
            cbItems.Location = new Point(50, 330);
            cbItems.Name = "cbItems";
            cbItems.Size = new Size(200, 23);
            cbItems.TabIndex = 2;
            cbItems.SelectedIndexChanged += cbItems_SelectedIndexChanged;
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.White;
            txtQuantity.ForeColor = Color.FromArgb(20, 33, 61);
            txtQuantity.Location = new Point(270, 330);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.PlaceholderText = "Quantity";
            txtQuantity.Size = new Size(100, 23);
            txtQuantity.TabIndex = 3;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(255, 123, 0);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(400, 330);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(90, 30);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            // 
            // btnRemove
            // 
            btnRemove.BackColor = Color.FromArgb(20, 33, 61);
            btnRemove.FlatAppearance.BorderSize = 0;
            btnRemove.FlatStyle = FlatStyle.Flat;
            btnRemove.ForeColor = Color.White;
            btnRemove.Location = new Point(500, 330);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(90, 30);
            btnRemove.TabIndex = 5;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(20, 33, 61);
            lblTotal.Location = new Point(650, 330);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(250, 30);
            lblTotal.TabIndex = 6;
            lblTotal.Text = "Total: ₱0.00";
            // 
            // btnPurchase
            // 
            btnPurchase.BackColor = Color.FromArgb(255, 123, 0);
            btnPurchase.FlatAppearance.BorderSize = 0;
            btnPurchase.FlatStyle = FlatStyle.Flat;
            btnPurchase.ForeColor = Color.White;
            btnPurchase.Location = new Point(50, 380);
            btnPurchase.Name = "btnPurchase";
            btnPurchase.Size = new Size(120, 35);
            btnPurchase.TabIndex = 7;
            btnPurchase.Text = "Purchase";
            btnPurchase.UseVisualStyleBackColor = false;
            btnPurchase.Click += btnPurchase_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(20, 33, 61);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(180, 380);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(20, 33, 61);
            lblTitle.Location = new Point(400, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(300, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Purchase Order";
            // 
            // FrmPurchaseOrder
            // 
            BackColor = Color.FromArgb(240, 240, 245);
            ClientSize = new Size(1050, 550);
            Controls.Add(lblTitle);
            Controls.Add(dgvOrder);
            Controls.Add(cbItems);
            Controls.Add(txtQuantity);
            Controls.Add(btnAdd);
            Controls.Add(btnRemove);
            Controls.Add(lblTotal);
            Controls.Add(btnPurchase);
            Controls.Add(btnCancel);
            //Name = "FrmPurchaseOrder";
            StartPosition = FormStartPosition.CenterScreen;
            //Text = "Purchase Order";
            Name = "FrmPurchaseOrder";
            Text = "FrmPurchaseOrder";
            Load += FrmPurchaseOrder_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrder;
        private ComboBox cbItems;
        private TextBox txtQuantity;
        private Button btnAdd;
        private Button btnRemove;
        private Label lblTotal;
        private Button btnPurchase;
        private Button btnCancel;
        private Label lblTitle;
    }
}
