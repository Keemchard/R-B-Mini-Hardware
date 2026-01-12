


using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmHomeDashboard : Form
    {
        private Button _activeButton;

        public FrmHomeDashboard()
        {
            InitializeComponent();
            LoadDashboardSummary();
        }

        // ================= DASHBOARD SUMMARY =================
        private void LoadDashboardSummary()
        {
            panelContent.Controls.Clear();

            // Create a container panel
            Panel panelDashboard = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.White
            };

            panelContent.Controls.Add(panelDashboard);

            // Load summary from database
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                // Total items
                object itemsObj = new OleDbCommand("SELECT COUNT(*) FROM Items", con).ExecuteScalar();
                int totalItems = itemsObj == DBNull.Value ? 0 : Convert.ToInt32(itemsObj);

                // Total stock value
                object stockObj = new OleDbCommand("SELECT SUM(StockPrice) FROM Items", con).ExecuteScalar();
                decimal stockValue = stockObj == DBNull.Value ? 0 : Convert.ToDecimal(stockObj);

                // Total sales
                object totalSalesObj = new OleDbCommand("SELECT SUM(TotalAmount) FROM Sales", con).ExecuteScalar();
                decimal totalSales = totalSalesObj == DBNull.Value ? 0 : Convert.ToDecimal(totalSalesObj);

                // Today’s sales
                OleDbCommand cmdTodaySales = new OleDbCommand("SELECT SUM(TotalAmount) FROM Sales WHERE SaleDate = ?", con);
                cmdTodaySales.Parameters.AddWithValue("?", DateTime.Today);
                object todaySalesObj = cmdTodaySales.ExecuteScalar();
                decimal todaySales = todaySalesObj == DBNull.Value ? 0 : Convert.ToDecimal(todaySalesObj);

                // Create summary cards
                int cardWidth = 250;
                int cardHeight = 120;
                int spacing = 20;
                int x = spacing;
                int y = spacing;

                panelDashboard.Controls.Add(CreateCard("Total Items", totalItems.ToString(), Color.FromArgb(52, 152, 219), x, y, cardWidth, cardHeight));
                x += cardWidth + spacing;
                panelDashboard.Controls.Add(CreateCard("Stock Value (₱)", stockValue.ToString("N2"), Color.FromArgb(46, 204, 113), x, y, cardWidth, cardHeight));
                x += cardWidth + spacing;
                panelDashboard.Controls.Add(CreateCard("Total purchased inventory (₱)", totalSales.ToString("N2"), Color.FromArgb(231, 76, 60), x, y, cardWidth, cardHeight));
                x += cardWidth + spacing;
                panelDashboard.Controls.Add(CreateCard("Today's purchased inventory", todaySales.ToString("N2"), Color.FromArgb(155, 89, 182), x, y, cardWidth, cardHeight));

                // Reset x and y for recent transactions table
                x = spacing;
                y += cardHeight + spacing;

                // Label for recent transactions
                Label lblRecent = new Label
                {
                    Text = "Recent Transactions",
                    Font = new Font("Segoe UI", 14, FontStyle.Bold),
                    ForeColor = Color.FromArgb(44, 62, 80),
                    Location = new Point(x, y),
                    AutoSize = true
                };
                panelDashboard.Controls.Add(lblRecent);
                y += lblRecent.Height + 10;

                // DataGridView for recent transactions
                DataGridView dgvRecent = new DataGridView
                {
                    Width = 1000,
                    Height = 300,
                    Location = new Point(x, y),
                    ReadOnly = true,
                    AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                    BackgroundColor = Color.White
                };
                panelDashboard.Controls.Add(dgvRecent);

                // Load last 10 transactions
                string sqlRecent = @"
                    SELECT TOP 10 S.SaleID, S.SaleDate, SUM(SD.Subtotal) AS TotalAmount
                    FROM Sales S
                    INNER JOIN SalesDetails SD ON S.SaleID = SD.SaleID
                    GROUP BY S.SaleID, S.SaleDate
                    ORDER BY S.SaleDate DESC";
                OleDbDataAdapter da = new OleDbDataAdapter(sqlRecent, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvRecent.DataSource = dt;
            }
        }

        // ================= CREATE SUMMARY CARD =================
        private Panel CreateCard(string title, string value, Color color, int x, int y, int width, int height)
        {
            Panel card = new Panel
            {
                BackColor = color,
                Location = new Point(x, y),
                Size = new Size(width, height),
                BorderStyle = BorderStyle.None
            };

            Label lblTitle = new Label
            {
                Text = title,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                Location = new Point(10, 10),
                AutoSize = true
            };
            card.Controls.Add(lblTitle);

            Label lblValue = new Label
            {
                Text = value,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                Location = new Point(10, 50),
                AutoSize = true
            };
            card.Controls.Add(lblValue);

            return card;
        }

        // ================= MENU STATE =================
        private void ActivateButton(Button btn)
        {
            ResetMenuState();
            _activeButton = btn;
            btn.BackColor = Color.FromArgb(52, 73, 94);
            panelIndicator.Top = btn.Top;
            panelIndicator.Height = btn.Height;
            panelIndicator.Visible = true;
        }

        private void ResetMenuState()
        {
            panelIndicator.Visible = false;
            btnItems.BackColor = panelMenu.BackColor;
            btnInventory.BackColor = panelMenu.BackColor;
            btnTransactions.BackColor = panelMenu.BackColor;
            btnFastAndSlow.BackColor = panelMenu.BackColor;
        }

        // ================= BUTTON EVENTS =================
        private void btnItems_Click(object sender, EventArgs e)
        {
            //ActivateButton(btnItems);
            //LoadDashboardSummary();
            ActivateButton(btnItems);
            LoadFormInPanel(new FrmItems());
        }

        private void btnInventory_Click(object sender, EventArgs e)
        {
            ActivateButton(btnInventory);
            LoadFormInPanel(new FrmPurchaseOrder());
        }

        private void btnTransactions_Click(object sender, EventArgs e)
        {
            ActivateButton(btnTransactions);
            LoadFormInPanel(new FrmTransaction());
        }

        private void btnFastAndSlow_Click(object sender, EventArgs e)
        {
            ActivateButton(btnFastAndSlow);
            LoadFormInPanel(new FrmFastSlowMoving());
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FrmLogin login = new FrmLogin();
            login.Show();
            Close();
        }

        private void picLogo_Click(object sender, EventArgs e)
        {
            LoadDashboardSummary();
        }

        // ================= FORM IN PANEL =================
        private void LoadFormInPanel(Form frm)
        {
            panelContent.Controls.Clear();
            frm.TopLevel = false;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.Dock = DockStyle.Fill;
            panelContent.Controls.Add(frm);
            frm.Show();
        }
    }
}
