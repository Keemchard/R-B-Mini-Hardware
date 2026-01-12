//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Text;
//using System.Windows.Forms;

//namespace RBMiniHardwareSalesSystem
//{
//    public partial class FrmEditItem : Form
//    {
//        public FrmEditItem()
//        {
//            InitializeComponent();
//        }
//    }
//}

using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmEditItem : Form
    {
        private int itemId;

        public FrmEditItem(int id)
        {
            InitializeComponent();
            itemId = id;
            LoadItemDetails();
        }

        private void LoadItemDetails()
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();
                OleDbCommand cmd = new OleDbCommand(
                    "SELECT ItemName, [Description], Brand, Supplier, StockPrice, QuantityInStock, DateOfDelivery FROM Items WHERE ItemID = ?", con);
                cmd.Parameters.AddWithValue("?", itemId);

                OleDbDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    cmbItemName.Text = reader["ItemName"].ToString();
                    cmbDescription.Text = reader["Description"].ToString();
                    txtBrand.Text = reader["Brand"].ToString();
                    txtSupplier.Text = reader["Supplier"].ToString();
                    nudStockPrice.Value = Convert.ToDecimal(reader["StockPrice"]);
                    nudQuantity.Value = Convert.ToDecimal(reader["QuantityInStock"]);
                    dtpDateOfDelivery.Value = reader["DateOfDelivery"] != DBNull.Value
                        ? Convert.ToDateTime(reader["DateOfDelivery"])
                        : DateTime.Today;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(cmbItemName.Text) ||
                string.IsNullOrWhiteSpace(cmbDescription.Text) ||
                string.IsNullOrWhiteSpace(txtSupplier.Text) ||
                string.IsNullOrWhiteSpace(txtBrand.Text))
            {
                MessageBox.Show("Please fill all fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();
                OleDbCommand cmd = new OleDbCommand(
                    @"UPDATE Items SET 
                        ItemName = ?, 
                        [Description] = ?, 
                        Brand = ?,
                        Supplier = ?, 
                        StockPrice = ?, 
                        QuantityInStock = ?,
                        DateOfDelivery = ?
                      WHERE ItemID = ?", con);

                cmd.Parameters.AddWithValue("?", cmbItemName.Text);
                cmd.Parameters.AddWithValue("?", cmbDescription.Text);
                cmd.Parameters.AddWithValue("?", txtBrand.Text);
                cmd.Parameters.AddWithValue("?", txtSupplier.Text);
                cmd.Parameters.AddWithValue("?", Convert.ToDouble(nudStockPrice.Value));
                cmd.Parameters.AddWithValue("?", Convert.ToInt32(nudQuantity.Value));
                cmd.Parameters.AddWithValue("?", dtpDateOfDelivery.Value.Date);
                cmd.Parameters.AddWithValue("?", itemId);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Item updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }
    }
}
