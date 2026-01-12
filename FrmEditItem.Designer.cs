//namespace RBMiniHardwareSalesSystem
//{
//    partial class FrmEditItem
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
//            this.components = new System.ComponentModel.Container();
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(800, 450);
//            this.Text = "FrmEditItem";
//        }

//        #endregion
//    }
//}

namespace RBMiniHardwareSalesSystem
{
    partial class FrmEditItem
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
            lblItemName = new Label();
            cmbItemName = new ComboBox();
            lblDescription = new Label();
            cmbDescription = new ComboBox();
            lblBrand = new Label();
            txtBrand = new TextBox();
            lblSupplier = new Label();
            txtSupplier = new TextBox();
            lblStockPrice = new Label();
            nudStockPrice = new NumericUpDown();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            lblDateOfDelivery = new Label();
            dtpDateOfDelivery = new DateTimePicker();
            btnUpdate = new Button();
            ((System.ComponentModel.ISupportInitialize)nudStockPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            SuspendLayout();
            // 
            // lblItemName
            // 
            lblItemName.Location = new System.Drawing.Point(20, 20);
            lblItemName.Name = "lblItemName";
            lblItemName.Size = new System.Drawing.Size(80, 23);
            lblItemName.Text = "Item Name:";
            // 
            // cmbItemName
            // 
            cmbItemName.Location = new System.Drawing.Point(120, 20);
            cmbItemName.Size = new System.Drawing.Size(200, 23);
            cmbItemName.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbItemName.AutoCompleteSource = AutoCompleteSource.ListItems;
            // 
            // lblDescription
            // 
            lblDescription.Location = new System.Drawing.Point(20, 50);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new System.Drawing.Size(80, 23);
            lblDescription.Text = "Description:";
            // 
            // cmbDescription
            // 
            cmbDescription.Location = new System.Drawing.Point(120, 50);
            cmbDescription.Size = new System.Drawing.Size(200, 23);
            cmbDescription.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
            cmbDescription.AutoCompleteSource = AutoCompleteSource.ListItems;
            // 
            // lblBrand
            // 
            lblBrand.Location = new System.Drawing.Point(20, 80);
            lblBrand.Size = new System.Drawing.Size(80, 23);
            lblBrand.Text = "Brand:";
            // 
            // txtBrand
            // 
            txtBrand.Location = new System.Drawing.Point(120, 80);
            txtBrand.Size = new System.Drawing.Size(200, 23);
            // 
            // lblSupplier
            // 
            lblSupplier.Location = new System.Drawing.Point(20, 110);
            lblSupplier.Size = new System.Drawing.Size(80, 23);
            lblSupplier.Text = "Supplier:";
            // 
            // txtSupplier
            // 
            txtSupplier.Location = new System.Drawing.Point(120, 110);
            txtSupplier.Size = new System.Drawing.Size(200, 23);
            // 
            // lblStockPrice
            // 
            lblStockPrice.Location = new System.Drawing.Point(20, 140);
            lblStockPrice.Size = new System.Drawing.Size(100, 23);
            lblStockPrice.Text = "Inventory Cost:";
            // 
            // nudStockPrice
            // 
            nudStockPrice.Location = new System.Drawing.Point(120, 140);
            nudStockPrice.Maximum = 1000000;
            nudStockPrice.DecimalPlaces = 2;
            // 
            // lblQuantity
            // 
            lblQuantity.Location = new System.Drawing.Point(20, 170);
            lblQuantity.Size = new System.Drawing.Size(80, 23);
            lblQuantity.Text = "Quantity:";
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new System.Drawing.Point(120, 170);
            nudQuantity.Maximum = 1000000;
            // 
            // lblDateOfDelivery
            // 
            lblDateOfDelivery.Location = new System.Drawing.Point(20, 200);
            lblDateOfDelivery.Size = new System.Drawing.Size(100, 23);
            lblDateOfDelivery.Text = "Date of Delivery:";
            // 
            // dtpDateOfDelivery
            // 
            dtpDateOfDelivery.Location = new System.Drawing.Point(120, 200);
            dtpDateOfDelivery.Size = new System.Drawing.Size(200, 23);
            // 
            // btnUpdate
            // 
            btnUpdate.Location = new System.Drawing.Point(120, 240);
            btnUpdate.Size = new System.Drawing.Size(200, 30);
            btnUpdate.Text = "Update";
            btnUpdate.BackColor = Color.FromArgb(230, 126, 34);
            btnUpdate.ForeColor = Color.White;
            btnUpdate.FlatStyle = FlatStyle.Flat;
            btnUpdate.Click += btnUpdate_Click;
            // 
            // FrmEditItem
            // 
            ClientSize = new System.Drawing.Size(350, 300);
            Controls.Add(lblItemName);
            Controls.Add(cmbItemName);
            Controls.Add(lblDescription);
            Controls.Add(cmbDescription);
            Controls.Add(lblBrand);
            Controls.Add(txtBrand);
            Controls.Add(lblSupplier);
            Controls.Add(txtSupplier);
            Controls.Add(lblStockPrice);
            Controls.Add(nudStockPrice);
            Controls.Add(lblQuantity);
            Controls.Add(nudQuantity);
            Controls.Add(lblDateOfDelivery);
            Controls.Add(dtpDateOfDelivery);
            Controls.Add(btnUpdate);
            Name = "FrmEditItem";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Edit Item";
            ((System.ComponentModel.ISupportInitialize)nudStockPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblItemName;
        private ComboBox cmbItemName;
        private Label lblDescription;
        private ComboBox cmbDescription;
        private Label lblBrand;
        private TextBox txtBrand;
        private Label lblSupplier;
        private TextBox txtSupplier;
        private Label lblStockPrice;
        private NumericUpDown nudStockPrice;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Label lblDateOfDelivery;
        private DateTimePicker dtpDateOfDelivery;
        private Button btnUpdate;
    }
}
