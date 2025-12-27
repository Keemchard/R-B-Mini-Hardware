using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmItems : Form
    {
        public FrmItems()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FrmLogin frm = new FrmLogin();
            frm.Show();
            this.Hide();
        }

        private void LoadItems()
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                OleDbDataAdapter da = new OleDbDataAdapter(
                    "SELECT * FROM Items", con);

                System.Data.DataTable dt = new System.Data.DataTable();
                da.Fill(dt);

                dgvItems.DataSource = dt;
            }
        }

        private void FrmItems_Load(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void txtSearch_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                OleDbDataAdapter da = new OleDbDataAdapter(
                    "SELECT * FROM Items WHERE ItemName LIKE ?", con);

                da.SelectCommand.Parameters.AddWithValue("?", "%" + txtSearch.Text + "%");

                System.Data.DataTable dt = new System.Data.DataTable();
                da.Fill(dt);

                dgvItems.DataSource = dt;
            }
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            FrmAddItem frm = new FrmAddItem();
            frm.ShowDialog(); // Modal so user must close before returning
            LoadItems(); // Refresh item list after adding
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            // open Purchase Order form as modal
            FrmPurchaseOrder frm = new FrmPurchaseOrder();
            frm.ShowDialog();

            // optional: reload items if needed after purchase
            LoadItems();
        }

        private void txtSearch_TextChanged_1(object sender, EventArgs e)
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                OleDbDataAdapter da = new OleDbDataAdapter(
                    "SELECT * FROM Items WHERE ItemName LIKE ?", con);

                da.SelectCommand.Parameters.AddWithValue("?", "%" + txtSearch.Text + "%");

                System.Data.DataTable dt = new System.Data.DataTable();
                da.Fill(dt);

                dgvItems.DataSource = dt;
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // Open login form
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();

            // Close current items form
            this.Close();
        }

        private void btnSalesMonitoring_Click(object sender, EventArgs e)
        {
            FrmSalesMonitoring frm = new FrmSalesMonitoring();
            frm.ShowDialog();
        }
    }
}
