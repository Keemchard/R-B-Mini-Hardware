

//using System;
//using System.Data;
//using System.Data.OleDb;
//using System.Drawing;
//using System.Windows.Forms;

//namespace RBMiniHardwareSalesSystem
//{
//    public partial class FrmTransaction : Form
//    {
//        public FrmTransaction()
//        {
//            InitializeComponent();
//        }

//        private void FrmTransaction_Load(object sender, EventArgs e)
//        {
//            LoadYearFilter();
//            LoadMonthFilter();
//            LoadTransactions();
//        }

//        // ===================== LOAD YEAR FILTER =====================
//        private void LoadYearFilter()
//        {
//            cbYear.Items.Clear();
//            int currentYear = DateTime.Today.Year;
//            for (int y = currentYear - 5; y <= currentYear; y++)
//                cbYear.Items.Add(y);

//            cbYear.SelectedItem = currentYear;
//        }

//        // ===================== LOAD MONTH FILTER =====================
//        private void LoadMonthFilter()
//        {
//            cbMonth.Items.Clear();
//            cbMonth.Items.Add("All Months"); // default
//            for (int m = 1; m <= 12; m++)
//            {
//                cbMonth.Items.Add(new DateTime(1, m, 1).ToString("MMMM"));
//            }
//            cbMonth.SelectedIndex = 0;
//        }

//        // ===================== LOAD TRANSACTIONS =====================
//        private void LoadTransactions(string searchItem = "")
//        {
//            if (cbYear.SelectedItem == null)
//            {
//                MessageBox.Show("Please select a year for filtering.");
//                return;
//            }

//            int year = Convert.ToInt32(cbYear.SelectedItem);
//            int month = cbMonth.SelectedIndex; // 0 = All Months

//            using (OleDbConnection con = Database.GetConnection())
//            {
//                con.Open();

//                string sql = @"
//                    SELECT 
//                        S.SaleID,
//                        S.SaleDate,
//                        I.ItemName,
//                        SD.Description,
//                        SD.Quantity,
//                        I.StockPrice AS ItemCost,
//                        (SD.Quantity * I.StockPrice) AS OverallSum
//                    FROM (SalesDetails SD
//                    INNER JOIN Sales S ON SD.SaleID = S.SaleID)
//                    INNER JOIN Items I ON SD.ItemID = I.ItemID
//                    WHERE Year(S.SaleDate) = ?";

//                if (month > 0)
//                    sql += " AND Month(S.SaleDate) = ?";

//                if (!string.IsNullOrWhiteSpace(searchItem))
//                    sql += " AND I.ItemName LIKE ?";

//                sql += " ORDER BY S.SaleDate DESC";

//                OleDbDataAdapter da = new OleDbDataAdapter(sql, con);
//                da.SelectCommand.Parameters.AddWithValue("?", year);
//                if (month > 0)
//                    da.SelectCommand.Parameters.AddWithValue("?", month);
//                if (!string.IsNullOrWhiteSpace(searchItem))
//                    da.SelectCommand.Parameters.AddWithValue("?", "%" + searchItem + "%");

//                DataTable dtTransactions = new DataTable();
//                da.Fill(dtTransactions);

//                dgvTransactions.DataSource = dtTransactions;
//            }
//        }

//        // ===================== EVENTS =====================
//        private void btnClose_Click(object sender, EventArgs e) => Close();
//        private void cbYear_SelectedIndexChanged(object sender, EventArgs e) => LoadTransactions(txtSearch.Text);
//        private void cbMonth_SelectedIndexChanged(object sender, EventArgs e) => LoadTransactions(txtSearch.Text);
//        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadTransactions(txtSearch.Text);
//    }
//}



using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Drawing.Printing;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmTransaction : Form
    {
        private PrintDocument printDoc = new PrintDocument();
        private DataTable dtToPrint;

        public FrmTransaction()
        {
            InitializeComponent();
            printDoc.PrintPage += PrintDoc_PrintPage;
            printDoc.DefaultPageSettings.Landscape = true; // <-- make it landscape
        }

        private void FrmTransaction_Load(object sender, EventArgs e)
        {
            LoadYearFilter();
            LoadMonthFilter();
            LoadTransactions();
        }

        // ===================== LOAD YEAR FILTER =====================
        private void LoadYearFilter()
        {
            cbYear.Items.Clear();
            int currentYear = DateTime.Today.Year;
            for (int y = currentYear - 5; y <= currentYear; y++)
                cbYear.Items.Add(y);

            cbYear.SelectedItem = currentYear;
        }

        // ===================== LOAD MONTH FILTER =====================
        private void LoadMonthFilter()
        {
            cbMonth.Items.Clear();
            cbMonth.Items.Add("All Months"); // default
            for (int m = 1; m <= 12; m++)
            {
                cbMonth.Items.Add(new DateTime(1, m, 1).ToString("MMMM"));
            }
            cbMonth.SelectedIndex = 0;
        }

        // ===================== LOAD TRANSACTIONS =====================
        private void LoadTransactions(string searchItem = "")
        {
            if (cbYear.SelectedItem == null)
            {
                MessageBox.Show("Please select a year for filtering.");
                return;
            }

            int year = Convert.ToInt32(cbYear.SelectedItem);
            int month = cbMonth.SelectedIndex; // 0 = All Months

            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                string sql = @"
                    SELECT 
                        S.SaleID,
                        S.SaleDate,
                        I.ItemName,
                        SD.Description,
                        SD.Quantity,
                        I.StockPrice AS ItemCost,
                        (SD.Quantity * I.StockPrice) AS OverallSum
                    FROM (SalesDetails SD
                    INNER JOIN Sales S ON SD.SaleID = S.SaleID)
                    INNER JOIN Items I ON SD.ItemID = I.ItemID
                    WHERE Year(S.SaleDate) = ?";

                if (month > 0)
                    sql += " AND Month(S.SaleDate) = ?";

                if (!string.IsNullOrWhiteSpace(searchItem))
                    sql += " AND I.ItemName LIKE ?";

                sql += " ORDER BY S.SaleDate DESC";

                OleDbDataAdapter da = new OleDbDataAdapter(sql, con);
                da.SelectCommand.Parameters.AddWithValue("?", year);
                if (month > 0)
                    da.SelectCommand.Parameters.AddWithValue("?", month);
                if (!string.IsNullOrWhiteSpace(searchItem))
                    da.SelectCommand.Parameters.AddWithValue("?", "%" + searchItem + "%");

                dtToPrint = new DataTable();
                da.Fill(dtToPrint);

                dgvTransactions.DataSource = dtToPrint;
            }
        }

        // ===================== PRINTING =====================
        private void PrintDoc_PrintPage(object sender, PrintPageEventArgs e)
        {
            if (dtToPrint == null) return;

            int startX = 50; // left margin
            int startY = 50; // top margin
            int offsetY = 0;
            int rowHeight = 25;
            Font font = new Font("Segoe UI", 10);
            Pen pen = new Pen(Color.Black);

            // Calculate column widths dynamically based on header and content
            int[] columnWidths = new int[dtToPrint.Columns.Count];

            using (Graphics g = e.Graphics)
            {
                for (int i = 0; i < dtToPrint.Columns.Count; i++)
                {
                    int maxWidth = (int)g.MeasureString(dtToPrint.Columns[i].ColumnName, font).Width + 10;

                    for (int r = 0; r < dtToPrint.Rows.Count; r++)
                    {
                        int cellWidth = (int)g.MeasureString(dtToPrint.Rows[r][i].ToString(), font).Width + 10;
                        if (cellWidth > maxWidth) maxWidth = cellWidth;
                    }

                    columnWidths[i] = maxWidth;
                }

                // Draw header
                int currentX = startX;
                for (int i = 0; i < dtToPrint.Columns.Count; i++)
                {
                    e.Graphics.DrawRectangle(pen, currentX, startY, columnWidths[i], rowHeight);
                    e.Graphics.DrawString(dtToPrint.Columns[i].ColumnName, font, Brushes.Black, currentX + 2, startY + 2);
                    currentX += columnWidths[i];
                }
                offsetY = rowHeight;

                // Draw rows
                for (int r = 0; r < dtToPrint.Rows.Count; r++)
                {
                    currentX = startX;
                    for (int c = 0; c < dtToPrint.Columns.Count; c++)
                    {
                        e.Graphics.DrawRectangle(pen, currentX, startY + offsetY, columnWidths[c], rowHeight);
                        e.Graphics.DrawString(dtToPrint.Rows[r][c].ToString(), font, Brushes.Black, currentX + 2, startY + offsetY + 2);
                        currentX += columnWidths[c];
                    }
                    offsetY += rowHeight;
                }
            }
        }



        private void btnPrintReport_Click(object sender, EventArgs e)
        {
            // Store current filtered transactions to print
            if (dgvTransactions.DataSource is DataTable dt)
                dtToPrint = dt.Copy();
            else
                dtToPrint = null;

            if (dtToPrint == null || dtToPrint.Rows.Count == 0)
            {
                MessageBox.Show("No transactions to print.");
                return;
            }

            PrintPreviewDialog preview = new PrintPreviewDialog
            {
                Document = printDoc,
                Width = 1000,
                Height = 800
            };
            preview.ShowDialog();
        }


        // ===================== EVENTS =====================
        private void btnClose_Click(object sender, EventArgs e) => Close();
        private void cbYear_SelectedIndexChanged(object sender, EventArgs e) => LoadTransactions(txtSearch.Text);
        private void cbMonth_SelectedIndexChanged(object sender, EventArgs e) => LoadTransactions(txtSearch.Text);
        private void txtSearch_TextChanged(object sender, EventArgs e) => LoadTransactions(txtSearch.Text);
    }
}
