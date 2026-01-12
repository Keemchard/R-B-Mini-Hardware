//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Text;
//using System.Windows.Forms;

//namespace RBMiniHardwareSalesSystem
//{
//    public partial class FrmDashboardSummary : Form
//    {
//        public FrmDashboardSummary()
//        {
//            InitializeComponent();
//        }
//    }
//}


using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmDashboardSummary : Form
    {
        public FrmDashboardSummary()
        {
            InitializeComponent();
            LoadDashboardSummary();
        }

        private void LoadDashboardSummary()
        {
            Controls.Clear();

            Panel panelDashboard = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };
            Controls.Add(panelDashboard);

            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                int totalItems = Convert.ToInt32(
                    new OleDbCommand("SELECT COUNT(*) FROM Items", con).ExecuteScalar() ?? 0);

                decimal stockValue = Convert.ToDecimal(
                    new OleDbCommand("SELECT SUM(StockPrice) FROM Items", con).ExecuteScalar() ?? 0);

                decimal totalSales = Convert.ToDecimal(
                    new OleDbCommand("SELECT SUM(TotalAmount) FROM Sales", con).ExecuteScalar() ?? 0);

                OleDbCommand cmdToday = new OleDbCommand(
                    "SELECT SUM(TotalAmount) FROM Sales WHERE SaleDate = ?", con);
                cmdToday.Parameters.AddWithValue("?", DateTime.Today);
                decimal todaySales = Convert.ToDecimal(cmdToday.ExecuteScalar() ?? 0);

                int x = 20, y = 20;
                int w = 250, h = 120, space = 20;

                panelDashboard.Controls.Add(CreateCard("Total Items", totalItems.ToString(),
                    Color.FromArgb(52, 152, 219), x, y, w, h));
                x += w + space;

                panelDashboard.Controls.Add(CreateCard("Stock Value (₱)", stockValue.ToString("N2"),
                    Color.FromArgb(46, 204, 113), x, y, w, h));
                x += w + space;

                panelDashboard.Controls.Add(CreateCard("Total Purchased (₱)", totalSales.ToString("N2"),
                    Color.FromArgb(231, 76, 60), x, y, w, h));
                x += w + space;

                panelDashboard.Controls.Add(CreateCard("Today's Purchased (₱)", todaySales.ToString("N2"),
                    Color.FromArgb(155, 89, 182), x, y, w, h));

                y += h + 30;
                x = 20;

                Label lbl = new Label
                {
                    Text = "Recent Transactions",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    Location = new Point(x, y),
                    AutoSize = true
                };
                panelDashboard.Controls.Add(lbl);
                y += 40;

                DataGridView dgv = new DataGridView
                {
                    Location = new Point(x, y),
                    Width = 1000,
                    Height = 300,
                    ReadOnly = true,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
                };
                panelDashboard.Controls.Add(dgv);

                string sql = @"
                    SELECT TOP 10 S.SaleID, S.SaleDate, 
                    SUM(SD.Subtotal) AS TotalAmount
                    FROM Sales S
                    INNER JOIN SalesDetails SD ON S.SaleID = SD.SaleID
                    GROUP BY S.SaleID, S.SaleDate
                    ORDER BY S.SaleDate DESC";

                OleDbDataAdapter da = new OleDbDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgv.DataSource = dt;
            }
        }

        private Panel CreateCard(string title, string value, Color color,
            int x, int y, int width, int height)
        {
            Panel card = new Panel
            {
                BackColor = color,
                Location = new Point(x, y),
                Size = new Size(width, height)
            };

            card.Controls.Add(new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            });

            card.Controls.Add(new Label
            {
                Text = value,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(10, 50),
                AutoSize = true
            });

            return card;
        }
    }
}
