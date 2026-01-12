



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
            cbDescription = new ComboBox();
            txtQuantity = new TextBox();
            btnAdd = new Button();
            btnRemove = new Button();
            lblTotal = new Label();
            btnPurchase = new Button();
            btnCancel = new Button();
            lblTitle = new Label();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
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
            dgvOrder.Size = new Size(991, 304);
            dgvOrder.TabIndex = 1;
            // 
            // cbItems
            // 
            cbItems.BackColor = Color.White;
            cbItems.ForeColor = Color.FromArgb(20, 33, 61);
            cbItems.Location = new Point(50, 413);
            cbItems.Name = "cbItems";
            cbItems.Size = new Size(212, 23);
            cbItems.TabIndex = 2;
            cbItems.SelectedIndexChanged += cbItems_SelectedIndexChanged;
            // 
            // cbDescription
            // 
            cbDescription.BackColor = Color.White;
            cbDescription.DropDownStyle = ComboBoxStyle.DropDownList;
            cbDescription.ForeColor = Color.FromArgb(20, 33, 61);
            cbDescription.Location = new Point(50, 467);
            cbDescription.Name = "cbDescription";
            cbDescription.Size = new Size(212, 23);
            cbDescription.TabIndex = 3;
            cbDescription.SelectedIndexChanged += cbDescription_SelectedIndexChanged;
            // 
            // txtQuantity
            // 
            txtQuantity.BackColor = Color.White;
            txtQuantity.ForeColor = Color.FromArgb(20, 33, 61);
            txtQuantity.Location = new Point(50, 522);
            txtQuantity.Name = "txtQuantity";
            txtQuantity.PlaceholderText = "Enter Qty";
            txtQuantity.Size = new Size(140, 23);
            txtQuantity.TabIndex = 4;
            // 
            // btnAdd
            // 
            btnAdd.BackColor = Color.FromArgb(255, 123, 0);
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(50, 570);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(102, 35);
            btnAdd.TabIndex = 5;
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
            btnRemove.Location = new Point(160, 570);
            btnRemove.Name = "btnRemove";
            btnRemove.Size = new Size(102, 35);
            btnRemove.TabIndex = 6;
            btnRemove.Text = "Remove";
            btnRemove.UseVisualStyleBackColor = false;
            btnRemove.Click += btnRemove_Click;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblTotal.ForeColor = Color.FromArgb(20, 33, 61);
            lblTotal.Location = new Point(791, 395);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(180, 30);
            lblTotal.TabIndex = 7;
            lblTotal.Text = "Total: ₱0.00";
            // 
            // btnPurchase
            // 
            btnPurchase.BackColor = Color.FromArgb(255, 123, 0);
            btnPurchase.FlatAppearance.BorderSize = 0;
            btnPurchase.FlatStyle = FlatStyle.Flat;
            btnPurchase.ForeColor = Color.White;
            btnPurchase.Location = new Point(791, 438);
            btnPurchase.Name = "btnPurchase";
            btnPurchase.Size = new Size(120, 35);
            btnPurchase.TabIndex = 8;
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
            btnCancel.Location = new Point(921, 438);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(120, 35);
            btnCancel.TabIndex = 9;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.Click += btnCancel_Click;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(20, 33, 61);
            lblTitle.Location = new Point(432, 9);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(226, 40);
            lblTitle.TabIndex = 10;
            lblTitle.Text = "Acquire inventory";
            lblTitle.Click += lblTitle_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(50, 395);
            label1.Name = "label1";
            label1.Size = new Size(69, 15);
            label1.TabIndex = 11;
            label1.Text = "Item Name:";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(50, 449);
            label2.Name = "label2";
            label2.Size = new Size(97, 15);
            label2.TabIndex = 12;
            label2.Text = "Item Description:";
            label2.Click += label2_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(50, 504);
            label3.Name = "label3";
            label3.Size = new Size(86, 15);
            label3.TabIndex = 13;
            label3.Text = "Item Quantity: ";
            // 
            // FrmPurchaseOrder
            // 
            BackColor = Color.FromArgb(240, 240, 245);
            ClientSize = new Size(1084, 644);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(lblTitle);
            Controls.Add(dgvOrder);
            Controls.Add(cbItems);
            Controls.Add(cbDescription);
            Controls.Add(txtQuantity);
            Controls.Add(btnAdd);
            Controls.Add(btnRemove);
            Controls.Add(lblTotal);
            Controls.Add(btnPurchase);
            Controls.Add(btnCancel);
            Name = "FrmPurchaseOrder";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "FrmPurchaseOrder";
            Load += FrmPurchaseOrder_Load;
            ((System.ComponentModel.ISupportInitialize)dgvOrder).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvOrder;
        private ComboBox cbItems;
        private ComboBox cbDescription;
        private TextBox txtQuantity;
        private Button btnAdd;
        private Button btnRemove;
        private Label lblTotal;
        private Button btnPurchase;
        private Button btnCancel;
        private Label lblTitle;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
