

//namespace RBMiniHardwareSalesSystem
//{
//    partial class FrmItems
//    {
//        private System.ComponentModel.IContainer components = null;

//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//                components.Dispose();
//            base.Dispose(disposing);
//        }

//        private void InitializeComponent()
//        {
//            dgvItems = new DataGridView();
//            btnAddItem = new Button();
//            txtSearch = new TextBox();
//            lblTitle = new Label();
//            lblItemName = new Label();
//            cmbEditItemName = new ComboBox();
//            lblDescription = new Label();
//            cmbEditDescription = new ComboBox();
//            lblBrand = new Label();
//            txtBrand = new TextBox();
//            lblSupplier = new Label();
//            txtSupplier = new TextBox();
//            lblStockPrice = new Label();
//            nudStockPrice = new NumericUpDown();
//            lblQuantity = new Label();
//            nudQuantity = new NumericUpDown();
//            lblDateOfDelivery = new Label();
//            dtpDateOfDelivery = new DateTimePicker();
//            btnUpdateItem = new Button();
//            groupBox1 = new GroupBox();
//            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)nudStockPrice).BeginInit();
//            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
//            groupBox1.SuspendLayout();
//            SuspendLayout();
//            // 
//            // dgvItems
//            // 
//            dgvItems.AllowUserToAddRows = false;
//            dgvItems.AllowUserToDeleteRows = false;
//            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
//            dgvItems.Location = new Point(28, 58);
//            dgvItems.MultiSelect = false;
//            dgvItems.Name = "dgvItems";
//            dgvItems.ReadOnly = true;
//            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
//            dgvItems.Size = new Size(1066, 312);
//            dgvItems.TabIndex = 0;
//            dgvItems.CellClick += dgvItems_CellClick;
//            // 
//            // btnAddItem
//            // 
//            btnAddItem.BackColor = Color.FromArgb(230, 126, 34);
//            btnAddItem.FlatStyle = FlatStyle.Flat;
//            btnAddItem.ForeColor = Color.White;
//            btnAddItem.Location = new Point(28, 376);
//            btnAddItem.Name = "btnAddItem";
//            btnAddItem.Size = new Size(340, 38);
//            btnAddItem.TabIndex = 1;
//            btnAddItem.Text = "Add Item";
//            btnAddItem.UseVisualStyleBackColor = false;
//            btnAddItem.Click += btnAddItem_Click;
//            // 
//            // txtSearch
//            // 
//            txtSearch.Location = new Point(859, 12);
//            txtSearch.Multiline = true;
//            txtSearch.Name = "txtSearch";
//            txtSearch.PlaceholderText = "Search Item...";
//            txtSearch.Size = new Size(233, 40);
//            txtSearch.TabIndex = 5;
//            txtSearch.TextChanged += txtSearch_TextChanged;
//            // 
//            // lblTitle
//            // 
//            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
//            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
//            lblTitle.Location = new Point(25, 12);
//            lblTitle.Name = "lblTitle";
//            lblTitle.Size = new Size(400, 40);
//            lblTitle.TabIndex = 6;
//            lblTitle.Text = "RB Mini Hardware - Items";
//            // 
//            // lblItemName
//            // 
//            lblItemName.Location = new Point(31, 30);
//            lblItemName.Name = "lblItemName";
//            lblItemName.Size = new Size(80, 23);
//            lblItemName.TabIndex = 0;
//            lblItemName.Text = "Item Name:";
//            // 
//            // cmbEditItemName
//            // 
//            cmbEditItemName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
//            cmbEditItemName.AutoCompleteSource = AutoCompleteSource.ListItems;
//            cmbEditItemName.Location = new Point(142, 30);
//            cmbEditItemName.Name = "cmbEditItemName";
//            cmbEditItemName.Size = new Size(235, 23);
//            cmbEditItemName.TabIndex = 1;
//            cmbEditItemName.SelectedIndexChanged += cmbEditItemName_SelectedIndexChanged;
//            cmbEditItemName.TextChanged += cmbEditItemName_TextChanged;
//            // 
//            // lblDescription
//            // 
//            lblDescription.Location = new Point(31, 59);
//            lblDescription.Name = "lblDescription";
//            lblDescription.Size = new Size(80, 23);
//            lblDescription.TabIndex = 2;
//            lblDescription.Text = "Description:";
//            // 
//            // cmbEditDescription
//            // 
//            cmbEditDescription.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
//            cmbEditDescription.AutoCompleteSource = AutoCompleteSource.ListItems;
//            cmbEditDescription.Location = new Point(142, 59);
//            cmbEditDescription.Name = "cmbEditDescription";
//            cmbEditDescription.Size = new Size(235, 23);
//            cmbEditDescription.TabIndex = 3;
//            cmbEditDescription.SelectedIndexChanged += cmbEditDescription_SelectedIndexChanged;
//            cmbEditDescription.TextChanged += cmbEditDescription_TextChanged;
//            // 
//            // lblBrand
//            // 
//            lblBrand.Location = new Point(31, 88);
//            lblBrand.Name = "lblBrand";
//            lblBrand.Size = new Size(80, 23);
//            lblBrand.TabIndex = 4;
//            lblBrand.Text = "Brand:";
//            // 
//            // txtBrand
//            // 
//            txtBrand.Location = new Point(142, 88);
//            txtBrand.Name = "txtBrand";
//            txtBrand.Size = new Size(235, 23);
//            txtBrand.TabIndex = 5;
//            // 
//            // lblSupplier
//            // 
//            lblSupplier.Location = new Point(31, 117);
//            lblSupplier.Name = "lblSupplier";
//            lblSupplier.Size = new Size(80, 23);
//            lblSupplier.TabIndex = 6;
//            lblSupplier.Text = "Supplier:";
//            // 
//            // txtSupplier
//            // 
//            txtSupplier.Location = new Point(142, 117);
//            txtSupplier.Name = "txtSupplier";
//            txtSupplier.Size = new Size(235, 23);
//            txtSupplier.TabIndex = 7;
//            // 
//            // lblStockPrice
//            // 
//            lblStockPrice.Location = new Point(31, 146);
//            lblStockPrice.Name = "lblStockPrice";
//            lblStockPrice.Size = new Size(98, 23);
//            lblStockPrice.TabIndex = 8;
//            lblStockPrice.Text = "Inventory Cost:";
//            // 
//            // nudStockPrice
//            // 
//            nudStockPrice.DecimalPlaces = 2;
//            nudStockPrice.Location = new Point(142, 146);
//            nudStockPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
//            nudStockPrice.Name = "nudStockPrice";
//            nudStockPrice.Size = new Size(235, 23);
//            nudStockPrice.TabIndex = 9;
//            // 
//            // lblQuantity
//            // 
//            lblQuantity.Location = new Point(31, 175);
//            lblQuantity.Name = "lblQuantity";
//            lblQuantity.Size = new Size(80, 23);
//            lblQuantity.TabIndex = 10;
//            lblQuantity.Text = "Quantity:";
//            // 
//            // nudQuantity
//            // 
//            nudQuantity.Location = new Point(142, 175);
//            nudQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
//            nudQuantity.Name = "nudQuantity";
//            nudQuantity.Size = new Size(235, 23);
//            nudQuantity.TabIndex = 11;
//            // 
//            // lblDateOfDelivery
//            // 
//            lblDateOfDelivery.Location = new Point(31, 204);
//            lblDateOfDelivery.Name = "lblDateOfDelivery";
//            lblDateOfDelivery.Size = new Size(100, 23);
//            lblDateOfDelivery.TabIndex = 12;
//            lblDateOfDelivery.Text = "Date of Delivery:";
//            // 
//            // dtpDateOfDelivery
//            // 
//            dtpDateOfDelivery.Location = new Point(142, 204);
//            dtpDateOfDelivery.Name = "dtpDateOfDelivery";
//            dtpDateOfDelivery.Size = new Size(235, 23);
//            dtpDateOfDelivery.TabIndex = 13;
//            // 
//            // btnUpdateItem
//            // 
//            btnUpdateItem.BackColor = Color.FromArgb(230, 126, 34);
//            btnUpdateItem.FlatStyle = FlatStyle.Flat;
//            btnUpdateItem.ForeColor = Color.White;
//            btnUpdateItem.Location = new Point(31, 233);
//            btnUpdateItem.Name = "btnUpdateItem";
//            btnUpdateItem.Size = new Size(346, 39);
//            btnUpdateItem.TabIndex = 14;
//            btnUpdateItem.Text = "Update Item";
//            btnUpdateItem.UseVisualStyleBackColor = false;
//            btnUpdateItem.Click += btnUpdateItem_Click;
//            // 
//            // groupBox1
//            // 
//            groupBox1.Controls.Add(lblItemName);
//            groupBox1.Controls.Add(cmbEditItemName);
//            groupBox1.Controls.Add(lblDescription);
//            groupBox1.Controls.Add(cmbEditDescription);
//            groupBox1.Controls.Add(lblBrand);
//            groupBox1.Controls.Add(txtBrand);
//            groupBox1.Controls.Add(lblSupplier);
//            groupBox1.Controls.Add(txtSupplier);
//            groupBox1.Controls.Add(lblStockPrice);
//            groupBox1.Controls.Add(nudStockPrice);
//            groupBox1.Controls.Add(lblQuantity);
//            groupBox1.Controls.Add(nudQuantity);
//            groupBox1.Controls.Add(lblDateOfDelivery);
//            groupBox1.Controls.Add(dtpDateOfDelivery);
//            groupBox1.Controls.Add(btnUpdateItem);
//            groupBox1.Location = new Point(669, 376);
//            groupBox1.Name = "groupBox1";
//            groupBox1.Size = new Size(425, 292);
//            groupBox1.TabIndex = 18;
//            groupBox1.TabStop = false;
//            groupBox1.Text = "Edit Item";
//            groupBox1.Enter += groupBox1_Enter;
//            // 
//            // FrmItems
//            // 
//            AutoScaleDimensions = new SizeF(7F, 15F);
//            AutoScaleMode = AutoScaleMode.Font;
//            ClientSize = new Size(1124, 696);
//            Controls.Add(groupBox1);
//            Controls.Add(dgvItems);
//            Controls.Add(btnAddItem);
//            Controls.Add(txtSearch);
//            Controls.Add(lblTitle);
//            Name = "FrmItems";
//            Text = "RB Mini Hardware - POS";
//            Load += FrmItems_Load;
//            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
//            ((System.ComponentModel.ISupportInitialize)nudStockPrice).EndInit();
//            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
//            groupBox1.ResumeLayout(false);
//            groupBox1.PerformLayout();
//            ResumeLayout(false);
//            PerformLayout();
//        }

//        // ================== Controls ==================
//        private DataGridView dgvItems;
//        private Button btnAddItem;
//        private TextBox txtSearch;
//        private Label lblTitle;

//        private Label lblItemName;
//        private ComboBox cmbEditItemName;
//        private Label lblDescription;
//        private ComboBox cmbEditDescription;
//        private Label lblBrand;
//        private TextBox txtBrand;
//        private Label lblSupplier;
//        private TextBox txtSupplier;
//        private Label lblStockPrice;
//        private NumericUpDown nudStockPrice;
//        private Label lblQuantity;
//        private NumericUpDown nudQuantity;
//        private Label lblDateOfDelivery;
//        private DateTimePicker dtpDateOfDelivery;
//        private Button btnUpdateItem;
//        private GroupBox groupBox1;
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
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvItems = new DataGridView();
            btnAddItem = new Button();
            txtSearch = new TextBox();
            lblTitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            SuspendLayout();
            // 
            // dgvItems
            // 
            dgvItems.AllowUserToAddRows = false;
            dgvItems.AllowUserToDeleteRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.Location = new Point(26, 71);
            dgvItems.MultiSelect = false;
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(1066, 424);
            dgvItems.TabIndex = 0;
            dgvItems.CellClick += dgvItems_CellClick;
            // 
            // btnAddItem
            // 
            btnAddItem.BackColor = Color.FromArgb(230, 126, 34);
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(26, 512);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(340, 38);
            btnAddItem.TabIndex = 1;
            btnAddItem.Text = "Add Item";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += btnAddItem_Click;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(859, 12);
            txtSearch.Multiline = true;
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Search Item...";
            txtSearch.Size = new Size(233, 40);
            txtSearch.TabIndex = 2;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(44, 62, 80);
            lblTitle.Location = new Point(25, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 40);
            lblTitle.TabIndex = 3;
            lblTitle.Text = "RB Mini Hardware - Items";
            // 
            // FrmItems
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1124, 562);
            Controls.Add(lblTitle);
            Controls.Add(txtSearch);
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
        private TextBox txtSearch;
        private Label lblTitle;
    }
}
