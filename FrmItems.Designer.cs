//namespace RBMiniHardwareSalesSystem
//{
//    partial class FrmItems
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
//            dgvItems = new DataGridView();
//            btnAddItem = new Button();
//            btnPurchase = new Button();
//            btnLogout = new Button();
//            txtSearch = new TextBox();
//            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
//            SuspendLayout();
//            // 
//            // dgvItems
//            // 
//            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
//            dgvItems.Location = new Point(28, 12);
//            dgvItems.Name = "dgvItems";
//            dgvItems.Size = new Size(1076, 312);
//            dgvItems.TabIndex = 0;
//            // 
//            // btnAddItem
//            // 
//            btnAddItem.Location = new Point(28, 383);
//            btnAddItem.Name = "btnAddItem";
//            btnAddItem.Size = new Size(75, 23);
//            btnAddItem.TabIndex = 2;
//            btnAddItem.Text = "Add Item";
//            btnAddItem.UseVisualStyleBackColor = true;
//            btnAddItem.Click += btnAddItem_Click;
//            // 
//            // btnPurchase
//            // 
//            btnPurchase.Location = new Point(28, 461);
//            btnPurchase.Name = "btnPurchase";
//            btnPurchase.Size = new Size(75, 23);
//            btnPurchase.TabIndex = 3;
//            btnPurchase.Text = "Purchase";
//            btnPurchase.UseVisualStyleBackColor = true;
//            btnPurchase.Click += btnPurchase_Click;
//            // 
//            // btnLogout
//            // 
//            btnLogout.Location = new Point(109, 461);
//            btnLogout.Name = "btnLogout";
//            btnLogout.Size = new Size(75, 23);
//            btnLogout.TabIndex = 4;
//            btnLogout.Text = "Logout";
//            btnLogout.UseVisualStyleBackColor = true;
//            btnLogout.Click += button1_Click;
//            // 
//            // txtSearch
//            // 
//            txtSearch.Location = new Point(28, 330);
//            txtSearch.Name = "txtSearch";
//            txtSearch.PlaceholderText = "Search";
//            txtSearch.Size = new Size(100, 23);
//            txtSearch.TabIndex = 6;
//            txtSearch.TextChanged += txtSearch_TextChanged_1;
//            // 
//            // FrmItems
//            // 
//            AutoScaleDimensions = new SizeF(7F, 15F);
//            AutoScaleMode = AutoScaleMode.Font;
//            ClientSize = new Size(1139, 585);
//            Controls.Add(txtSearch);
//            Controls.Add(btnLogout);
//            Controls.Add(btnPurchase);
//            Controls.Add(btnAddItem);
//            Controls.Add(dgvItems);
//            Name = "FrmItems";
//            Text = "FrmItems";
//            Load += FrmItems_Load;
//            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
//            ResumeLayout(false);
//            PerformLayout();
//        }

//        #endregion

//        private DataGridView dgvItems;
//        private Button btnAddItem;
//        private Button btnPurchase;
//        private Button btnLogout;
//        private TextBox txtSearch;
//    }
//}


namespace RBMiniHardwareSalesSystem
{
    partial class FrmItems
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

        private void InitializeComponent()
        {
            dgvItems = new DataGridView();
            btnAddItem = new Button();
            btnPurchase = new Button();
            btnLogout = new Button();
            txtSearch = new TextBox();
            lblTitle = new Label();
            btnSalesMonitoring = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvItems.Location = new Point(28, 60);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(1076, 312);
            dgvItems.TabIndex = 0;
            // 
            // btnAddItem
            // 
            btnAddItem.BackColor = Color.FromArgb(230, 126, 34);
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(28, 410);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(100, 30);
            btnAddItem.TabIndex = 2;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // btnPurchase
            // 
            btnPurchase.BackColor = Color.FromArgb(230, 126, 34);
            btnPurchase.FlatStyle = FlatStyle.Flat;
            btnPurchase.ForeColor = Color.White;
            btnPurchase.Location = new Point(140, 410);
            btnPurchase.Name = "btnPurchase";
            btnPurchase.Size = new Size(100, 30);
            btnPurchase.TabIndex = 3;
            btnPurchase.Text = "Purchase";
            btnPurchase.UseVisualStyleBackColor = false;
            btnPurchase.Click += btnPurchase_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(192, 57, 43);
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(252, 410);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(100, 30);
            btnLogout.TabIndex = 4;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(900, 380);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Item...";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 6;
            txtSearch.TextChanged += txtSearch_TextChanged_1;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(28, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "RB Mini Hardware - Items";
            // 
            // btnSalesMonitoring
            // 
            btnSalesMonitoring.Location = new Point(921, 12);
            btnSalesMonitoring.Name = "btnSalesMonitoring";
            btnSalesMonitoring.Size = new Size(179, 34);
            btnSalesMonitoring.TabIndex = 7;
            btnSalesMonitoring.Text = "SALES MONITORING";
            btnSalesMonitoring.UseVisualStyleBackColor = true;
            btnSalesMonitoring.Click += btnSalesMonitoring_Click;
            // 
            // FrmItems
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1139, 480);
            Controls.Add(btnSalesMonitoring);
            Controls.Add(lblTitle);
            Controls.Add(txtSearch);
            Controls.Add(btnLogout);
            Controls.Add(btnPurchase);
            Controls.Add(btnAddItem);
            Controls.Add(dgvItems);
            Name = "FrmItems";
            Text = "RB Mini Hardware - POS";
            Load += FrmItems_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private DataGridView dgvItems;
        private Button btnAddItem;
        private Button btnPurchase;
        private Button btnLogout;
        private TextBox txtSearch;
        private Label lblTitle;
        private Button btnSalesMonitoring;
    }
}
