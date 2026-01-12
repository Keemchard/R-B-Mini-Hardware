//namespace RBMiniHardwareSalesSystem
//{
//    partial class UCItemsDashboard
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
//            this.Text = "UCItemsDashboard";
//        }

//        #endregion
//    }
//}

namespace RBMiniHardwareSalesSystem
{
    partial class UCItemsDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private DataGridView dgvItems;
        private TextBox txtSupplier;
        private ComboBox cmbEditItemName;
        private ComboBox cmbEditDescription;
        private NumericUpDown nudStockPrice;
        private NumericUpDown nudQuantity;
        private Button btnUpdateItem;
        private GroupBox groupBox1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            dgvItems = new DataGridView();
            txtSupplier = new TextBox();
            cmbEditItemName = new ComboBox();
            cmbEditDescription = new ComboBox();
            nudStockPrice = new NumericUpDown();
            nudQuantity = new NumericUpDown();
            btnUpdateItem = new Button();
            groupBox1 = new GroupBox();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStockPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvItems
            // 
            dgvItems.Dock = DockStyle.Top;
            dgvItems.Location = new Point(0, 0);
            dgvItems.Name = "dgvItems";
            dgvItems.ReadOnly = true;
            dgvItems.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvItems.Size = new Size(150, 350);
            dgvItems.TabIndex = 1;
            dgvItems.CellClick += dgvItems_CellClick;
            // 
            // txtSupplier
            // 
            txtSupplier.Location = new Point(0, 0);
            txtSupplier.Name = "txtSupplier";
            txtSupplier.Size = new Size(100, 23);
            txtSupplier.TabIndex = 0;
            // 
            // cmbEditItemName
            // 
            cmbEditItemName.Location = new Point(0, 0);
            cmbEditItemName.Name = "cmbEditItemName";
            cmbEditItemName.Size = new Size(121, 23);
            cmbEditItemName.TabIndex = 1;
            // 
            // cmbEditDescription
            // 
            cmbEditDescription.Location = new Point(0, 0);
            cmbEditDescription.Name = "cmbEditDescription";
            cmbEditDescription.Size = new Size(121, 23);
            cmbEditDescription.TabIndex = 2;
            // 
            // nudStockPrice
            // 
            nudStockPrice.Location = new Point(0, 0);
            nudStockPrice.Name = "nudStockPrice";
            nudStockPrice.Size = new Size(120, 23);
            nudStockPrice.TabIndex = 3;
            // 
            // nudQuantity
            // 
            nudQuantity.Location = new Point(0, 0);
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(120, 23);
            nudQuantity.TabIndex = 4;
            // 
            // btnUpdateItem
            // 
            btnUpdateItem.Dock = DockStyle.Bottom;
            btnUpdateItem.Location = new Point(3, -21);
            btnUpdateItem.Name = "btnUpdateItem";
            btnUpdateItem.Size = new Size(144, 40);
            btnUpdateItem.TabIndex = 5;
            btnUpdateItem.Text = "Update Item";
            btnUpdateItem.Click += btnUpdateItem_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtSupplier);
            groupBox1.Controls.Add(cmbEditItemName);
            groupBox1.Controls.Add(cmbEditDescription);
            groupBox1.Controls.Add(nudStockPrice);
            groupBox1.Controls.Add(nudQuantity);
            groupBox1.Controls.Add(btnUpdateItem);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(0, 350);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(150, 0);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Edit Item";
            // 
            // UCItemsDashboard
            // 
            Controls.Add(groupBox1);
            Controls.Add(dgvItems);
            Name = "UCItemsDashboard";
            Load += UCItemsDashboard_Load;
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStockPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }
    }
}
