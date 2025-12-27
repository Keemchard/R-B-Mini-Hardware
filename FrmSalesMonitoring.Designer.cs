//namespace RBMiniHardwareSalesSystem
//{
//    partial class FrmSalesMonitoring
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
//            dataGridView1 = new DataGridView();
//            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
//            SuspendLayout();
//            // 
//            // dataGridView1
//            // 
//            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
//            dataGridView1.Location = new Point(205, 197);
//            dataGridView1.Name = "dataGridView1";
//            dataGridView1.Size = new Size(240, 150);
//            dataGridView1.TabIndex = 0;
//            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
//            // 
//            // FrmSalesMonitoring
//            // 
//            AutoScaleDimensions = new SizeF(7F, 15F);
//            AutoScaleMode = AutoScaleMode.Font;
//            ClientSize = new Size(800, 450);
//            Controls.Add(dataGridView1);
//            Name = "FrmSalesMonitoring";
//            Text = "FrmSalesMonitoring";
//            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
//            ResumeLayout(false);
//        }

//        #endregion

//        private DataGridView dataGridView1;
//    }
//}

namespace RBMiniHardwareSalesSystem
{
    partial class FrmSalesMonitoring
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
            lblTitle = new Label();
            lblDailySales = new Label();
            lblWeeklySales = new Label();
            lblMonthlySales = new Label();
            dgvSales = new DataGridView();
            btnRefresh = new Button();
            btnClose = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvSales).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(400, 40);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Sales Monitoring";
            // 
            // lblDailySales
            // 
            lblDailySales.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDailySales.ForeColor = Color.FromArgb(231, 76, 60);
            lblDailySales.Location = new Point(20, 84);
            lblDailySales.Name = "lblDailySales";
            lblDailySales.Size = new Size(400, 30);
            lblDailySales.TabIndex = 1;
            lblDailySales.Text = "Daily Sales: ₱ 0.00";
            // 
            // lblWeeklySales
            // 
            lblWeeklySales.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblWeeklySales.ForeColor = Color.FromArgb(39, 174, 96);
            lblWeeklySales.Location = new Point(20, 114);
            lblWeeklySales.Name = "lblWeeklySales";
            lblWeeklySales.Size = new Size(400, 30);
            lblWeeklySales.TabIndex = 2;
            lblWeeklySales.Text = "Weekly Sales: ₱ 0.00";
            // 
            // lblMonthlySales
            // 
            lblMonthlySales.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblMonthlySales.ForeColor = Color.FromArgb(41, 128, 185);
            lblMonthlySales.Location = new Point(20, 144);
            lblMonthlySales.Name = "lblMonthlySales";
            lblMonthlySales.Size = new Size(400, 30);
            lblMonthlySales.TabIndex = 3;
            lblMonthlySales.Text = "Monthly Sales: ₱ 0.00";
            lblMonthlySales.Click += lblMonthlySales_Click;
            // 
            // dgvSales
            // 
            dgvSales.AllowUserToAddRows = false;
            dgvSales.AllowUserToDeleteRows = false;
            dgvSales.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvSales.Location = new Point(20, 183);
            dgvSales.MultiSelect = false;
            dgvSales.Name = "dgvSales";
            dgvSales.ReadOnly = true;
            dgvSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSales.Size = new Size(540, 220);
            dgvSales.TabIndex = 4;
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(230, 126, 34);
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(20, 423);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(100, 30);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnClose
            // 
            btnClose.BackColor = Color.FromArgb(192, 57, 43);
            btnClose.FlatStyle = FlatStyle.Flat;
            btnClose.ForeColor = Color.White;
            btnClose.Location = new Point(130, 423);
            btnClose.Name = "btnClose";
            btnClose.Size = new Size(100, 30);
            btnClose.TabIndex = 6;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = false;
            btnClose.Click += btnClose_Click;
            // 
            // FrmSalesMonitoring
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(590, 479);
            Controls.Add(lblTitle);
            Controls.Add(lblDailySales);
            Controls.Add(lblWeeklySales);
            Controls.Add(lblMonthlySales);
            Controls.Add(dgvSales);
            Controls.Add(btnRefresh);
            Controls.Add(btnClose);
            Name = "FrmSalesMonitoring";
            Text = "Sales Monitoring";
            Load += FrmSalesMonitoring_Load;
            ((System.ComponentModel.ISupportInitialize)dgvSales).EndInit();
            ResumeLayout(false);
        }

        private Label lblTitle;
        private Label lblWeeklySales;
        private Label lblMonthlySales;
        private DataGridView dgvSales;
        private Button btnRefresh;
        private Button btnClose;
        private Label lblDailySales;

    }
}
