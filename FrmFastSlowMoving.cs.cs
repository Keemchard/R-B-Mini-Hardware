//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Text;
//using System.Windows.Forms;

//namespace RBMiniHardwareSalesSystem
//{
//    public partial class FrmFastSlowMoving : Form
//    {
//        public FrmFastSlowMoving()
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
    public partial class FrmFastSlowMoving : Form
    {
        private string period = "MONTH"; // default: this month

        public FrmFastSlowMoving()
        {
            InitializeComponent();
        }

        private void FrmFastSlowMoving_Load(object sender, EventArgs e)
        {
            LoadFastSlow(period);
        }

        // ===================== LOAD FAST / SLOW =====================
        private void LoadFastSlow(string selectedPeriod)
        {
            period = selectedPeriod;

            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                string dateFilter =
                    period == "MONTH"
                        ? "Month(S.SaleDate)=Month(Date()) AND Year(S.SaleDate)=Year(Date())"
                        : "S.SaleDate >= DateAdd('m', -3, Date())";

                string sql = $@"
                    SELECT 
                        I.ItemID,
                        I.ItemName,
                        SD.Description,
                        SUM(SD.Quantity) AS TotalSold
                    FROM (SalesDetails SD
                    INNER JOIN Sales S ON SD.SaleID = S.SaleID)
                    INNER JOIN Items I ON SD.ItemID = I.ItemID
                    WHERE {dateFilter}
                    GROUP BY I.ItemID, I.ItemName, SD.Description
                    ORDER BY SUM(SD.Quantity) DESC";

                OleDbDataAdapter da = new OleDbDataAdapter(sql, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvFastSlow.DataSource = dt;

                HighlightPeriodButtons();
            }
        }

        // ===================== HIGHLIGHT BUTTONS =====================
        private void HighlightPeriodButtons()
        {
            btnMonthly.BackColor = period == "MONTH" ? Color.LightGreen : SystemColors.Control;
            btnQuarterly.BackColor = period == "QUARTER" ? Color.LightGreen : SystemColors.Control;
        }

        // ===================== EVENTS =====================
        private void btnMonthly_Click(object sender, EventArgs e) => LoadFastSlow("MONTH");
        private void btnQuarterly_Click(object sender, EventArgs e) => LoadFastSlow("QUARTER");
        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
