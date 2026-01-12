

namespace RBMiniHardwareSalesSystem
{
    partial class FrmTransaction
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
            lblTitle = new Label();
            dgvTransactions = new DataGridView();
            txtSearch = new TextBox();
            cbYear = new ComboBox();
            cbMonth = new ComboBox();
            lblSearch = new Label();
            lblMonth = new Label();
            lblYear = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 12);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(600, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "TRANSACTIONS";
            // 
            // dgvTransactions
            // 
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactions.Location = new Point(20, 127);
            dgvTransactions.Name = "dgvTransactions";
            dgvTransactions.ReadOnly = true;
            dgvTransactions.Size = new Size(1056, 498);
            dgvTransactions.TabIndex = 2;
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(100, 84);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "Item name...";
            txtSearch.Size = new Size(200, 23);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // cbYear
            // 
            cbYear.DropDownStyle = ComboBoxStyle.DropDownList;
            cbYear.Location = new Point(370, 84);
            cbYear.Name = "cbYear";
            cbYear.Size = new Size(100, 23);
            cbYear.TabIndex = 3;
            cbYear.SelectedIndexChanged += cbYear_SelectedIndexChanged;
            // 
            // cbMonth
            // 
            cbMonth.DropDownStyle = ComboBoxStyle.DropDownList;
            cbMonth.Location = new Point(530, 84);
            cbMonth.Name = "cbMonth";
            cbMonth.Size = new Size(120, 23);
            cbMonth.TabIndex = 5;
            cbMonth.SelectedIndexChanged += cbMonth_SelectedIndexChanged;
            // 
            // lblSearch
            // 
            lblSearch.Location = new Point(20, 84);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(80, 23);
            lblSearch.TabIndex = 1;
            lblSearch.Text = "Search Item:";
            // 
            // lblMonth
            // 
            lblMonth.Location = new Point(480, 84);
            lblMonth.Name = "lblMonth";
            lblMonth.Size = new Size(50, 23);
            lblMonth.TabIndex = 4;
            lblMonth.Text = "Month:";
            // 
            // lblYear
            // 
            lblYear.Location = new Point(320, 84);
            lblYear.Name = "lblYear";
            lblYear.Size = new Size(50, 23);
            lblYear.TabIndex = 2;
            lblYear.Text = "Year:";

            // Inside InitializeComponent()
            btnPrintReport = new Button();
            btnPrintReport.Location = new Point(670, 84);
            btnPrintReport.Size = new Size(120, 23);
            btnPrintReport.Text = "Print Report";
            btnPrintReport.Click += btnPrintReport_Click;
            // 
            // FrmTransaction
            // 
            ClientSize = new Size(1100, 637);
            Controls.Add(lblTitle);
            Controls.Add(lblSearch);
            Controls.Add(txtSearch);
            Controls.Add(lblYear);
            Controls.Add(cbYear);
            Controls.Add(lblMonth);
            Controls.Add(cbMonth);
            Controls.Add(dgvTransactions);
            Controls.Add(btnPrintReport);
            Name = "FrmTransaction";
            Text = "Transaction";
            Load += FrmTransaction_Load;
            ((System.ComponentModel.ISupportInitialize)dgvTransactions).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private Label lblTitle, lblSearch, lblMonth, lblYear;
        private DataGridView dgvTransactions;
        private TextBox txtSearch;
        private ComboBox cbYear, cbMonth;
        private Button btnPrintReport;
    }
}
