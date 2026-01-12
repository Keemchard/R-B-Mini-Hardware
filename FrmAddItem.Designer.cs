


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
            lblTitle = new Label();
            cmbItemName = new ComboBox();
            cmbDescription = new ComboBox();
            txtSupplier = new TextBox();
            nudStockPrice = new NumericUpDown();
            nudQuantity = new NumericUpDown();
            btnSave = new Button();
            btnCancel = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            lblBrand = new Label();
            txtBrand = new TextBox();
            lblDateOfDelivery = new Label();
            dtpDateOfDelivery = new DateTimePicker();
            ((System.ComponentModel.ISupportInitialize)nudStockPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(20, 33, 61);
            lblTitle.Location = new Point(128, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(166, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Add New Item";
            // 
            // cmbItemName
            // 
            cmbItemName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbItemName.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbItemName.Location = new Point(88, 84);
            cmbItemName.Name = "cmbItemName";
            cmbItemName.Size = new Size(250, 23);
            cmbItemName.TabIndex = 1;
            cmbItemName.SelectedIndexChanged += cmbItemName_SelectedIndexChanged;
            cmbItemName.TextChanged += cmbItemName_TextChanged;
            // 
            // cmbDescription
            // 
            cmbDescription.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbDescription.AutoCompleteSource = AutoCompleteSource.ListItems;
            cmbDescription.Location = new Point(88, 138);
            cmbDescription.Name = "cmbDescription";
            cmbDescription.Size = new Size(250, 23);
            cmbDescription.TabIndex = 2;
            cmbDescription.SelectedIndexChanged += cmbDescription_SelectedIndexChanged;
            cmbDescription.TextChanged += cmbDescription_TextChanged;
            // 
            // txtSupplier
            // 
            txtSupplier.Location = new Point(88, 195);
            txtSupplier.Name = "txtSupplier";
            txtSupplier.PlaceholderText = "Enter Supplier Name";
            txtSupplier.Size = new Size(250, 23);
            txtSupplier.TabIndex = 3;
            // 
            // nudStockPrice
            // 
            nudStockPrice.DecimalPlaces = 2;
            nudStockPrice.Location = new Point(88, 312);
            nudStockPrice.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudStockPrice.Name = "nudStockPrice";
            nudStockPrice.Size = new Size(250, 23);
            nudStockPrice.TabIndex = 4;
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(88, 423);
            nudQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(250, 23);
            nudQuantity.TabIndex = 5;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.FromArgb(255, 123, 0);
            btnSave.FlatAppearance.BorderSize = 0;
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(88, 466);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(250, 35);
            btnSave.TabIndex = 6;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.FromArgb(20, 33, 61);
            btnCancel.FlatAppearance.BorderSize = 0;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.ForeColor = Color.White;
            btnCancel.Location = new Point(88, 507);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(250, 35);
            btnCancel.TabIndex = 7;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(88, 66);
            label1.Name = "label1";
            label1.Size = new Size(66, 15);
            label1.TabIndex = 8;
            label1.Text = "Item Name";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(88, 120);
            label2.Name = "label2";
            label2.Size = new Size(94, 15);
            label2.TabIndex = 9;
            label2.Text = "Item Description";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(88, 177);
            label3.Name = "label3";
            label3.Size = new Size(50, 15);
            label3.TabIndex = 10;
            label3.Text = "Supplier";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(88, 294);
            label4.Name = "label4";
            label4.Size = new Size(84, 15);
            label4.TabIndex = 11;
            label4.Text = "Inventory Cost";
            label4.Click += label4_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(88, 405);
            label5.Name = "label5";
            label5.Size = new Size(53, 15);
            label5.TabIndex = 12;
            label5.Text = "Quantity";
            label5.Click += label5_Click;
            // 
            // lblBrand
            // 
            lblBrand.AutoSize = true;
            lblBrand.Location = new Point(88, 233);
            lblBrand.Name = "lblBrand";
            lblBrand.Size = new Size(38, 15);
            lblBrand.TabIndex = 13;
            lblBrand.Text = "Brand";
            // 
            // txtBrand
            // 
            txtBrand.Location = new Point(88, 251);
            txtBrand.Name = "txtBrand";
            txtBrand.PlaceholderText = "Enter Brand";
            txtBrand.Size = new Size(250, 23);
            txtBrand.TabIndex = 14;
            // 
            // lblDateOfDelivery
            // 
            lblDateOfDelivery.AutoSize = true;
            lblDateOfDelivery.Location = new Point(88, 351);
            lblDateOfDelivery.Name = "lblDateOfDelivery";
            lblDateOfDelivery.Size = new Size(90, 15);
            lblDateOfDelivery.TabIndex = 15;
            lblDateOfDelivery.Text = "Date of Delivery";
            lblDateOfDelivery.Click += lblDateOfDelivery_Click;
            // 
            // dtpDateOfDelivery
            // 
            dtpDateOfDelivery.Format = DateTimePickerFormat.Short;
            dtpDateOfDelivery.Location = new Point(88, 369);
            dtpDateOfDelivery.Name = "dtpDateOfDelivery";
            dtpDateOfDelivery.ShowCheckBox = true;
            dtpDateOfDelivery.Size = new Size(250, 23);
            dtpDateOfDelivery.TabIndex = 16;
            // 
            // FrmAddItem
            // 
            BackColor = Color.FromArgb(240, 240, 245);
            ClientSize = new Size(425, 567);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Controls.Add(cmbItemName);
            Controls.Add(cmbDescription);
            Controls.Add(txtSupplier);
            Controls.Add(nudStockPrice);
            Controls.Add(nudQuantity);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Controls.Add(lblBrand);
            Controls.Add(txtBrand);
            Controls.Add(lblDateOfDelivery);
            Controls.Add(dtpDateOfDelivery);
            Name = "FrmAddItem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add Item";
            ((System.ComponentModel.ISupportInitialize)nudStockPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTitle;
        private ComboBox cmbItemName;
        private ComboBox cmbDescription;
        private TextBox txtSupplier;
        private NumericUpDown nudStockPrice;
        private NumericUpDown nudQuantity;
        private Button btnSave;
        private Button btnCancel;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblBrand;
        private TextBox txtBrand;
        private Label lblDateOfDelivery;
        private DateTimePicker dtpDateOfDelivery;

    }
}
