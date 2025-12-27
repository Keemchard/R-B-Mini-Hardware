using System;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmSalesMonitoring : Form
    {
        public FrmSalesMonitoring()
        {
            InitializeComponent();
        }

        private void FrmSalesMonitoring_Load(object sender, EventArgs e)
        {
            LoadDailySales();
            LoadWeeklySales();
            LoadMonthlySales();
            LoadSalesList();
        }

        private void LoadDailySales()
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                OleDbCommand cmd = new OleDbCommand(
                    @"SELECT SUM(TotalAmount)
              FROM Sales
              WHERE SaleDate >= Date()
              AND SaleDate < Date() + 1", con);

                object result = cmd.ExecuteScalar();
                lblDailySales.Text = "Daily Sales: ₱ " +
                    (result == DBNull.Value ? "0.00" : Convert.ToDecimal(result).ToString("N2"));
            }
        }


        private void LoadWeeklySales()
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                OleDbCommand cmd = new OleDbCommand(
                    @"SELECT SUM(TotalAmount) 
                      FROM Sales
                      WHERE SaleDate >= Date() - Weekday(Date()) + 1
                      AND SaleDate < Date() - Weekday(Date()) + 8", con);

                object result = cmd.ExecuteScalar();
                lblWeeklySales.Text = "Weekly Sales: ₱ " +
                    (result == DBNull.Value ? "0.00" : Convert.ToDecimal(result).ToString("N2"));
            }
        }

        private void LoadMonthlySales()
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                OleDbCommand cmd = new OleDbCommand(
                    @"SELECT SUM(TotalAmount)
                      FROM Sales
                      WHERE Month(SaleDate)=Month(Date())
                      AND Year(SaleDate)=Year(Date())", con);

                object result = cmd.ExecuteScalar();
                lblMonthlySales.Text = "Monthly Sales: ₱ " +
                    (result == DBNull.Value ? "0.00" : Convert.ToDecimal(result).ToString("N2"));
            }
        }

        private void LoadSalesList()
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                OleDbDataAdapter da = new OleDbDataAdapter(
                    @"SELECT SaleID, SaleDate, TotalAmount 
                      FROM Sales 
                      ORDER BY SaleDate DESC", con);

                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvSales.DataSource = dt;
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDailySales();
            LoadWeeklySales();
            LoadMonthlySales();
            LoadSalesList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblMonthlySales_Click(object sender, EventArgs e)
        {

        }
    }
}
