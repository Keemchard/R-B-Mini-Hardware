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
    public partial class FrmPurchaseOrder : Form
    {
        public FrmPurchaseOrder()
        {
            InitializeComponent();
        }

        private void FrmPurchaseOrder_Load(object sender, EventArgs e)
        {
            // Load items into ComboBox
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();
                OleDbCommand cmd = new OleDbCommand("SELECT ItemID, ItemName, SellingPrice, QuantityInStock FROM Items", con);
                OleDbDataReader reader = cmd.ExecuteReader();

                DataTable dt = new DataTable();
                dt.Load(reader);

                cbItems.DataSource = dt;
                cbItems.DisplayMember = "ItemName";
                cbItems.ValueMember = "ItemID";
                cbItems.DisplayMember = "ItemNameWithStock"; // Create calculated column in DataTable

            }

            // Add columns to dgvOrder
            dgvOrder.Columns.Clear();
            dgvOrder.Columns.Add("ItemID", "ItemID");
            dgvOrder.Columns["ItemID"].Visible = false; // hide ID
            dgvOrder.Columns.Add("ItemName", "Item Name");
            dgvOrder.Columns.Add("Quantity", "Quantity");
            dgvOrder.Columns.Add("Price", "Price");
            dgvOrder.Columns.Add("SubTotal", "SubTotal");
        }

        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                total += Convert.ToDecimal(row.Cells["SubTotal"].Value);
            }
            lblTotal.Text = "Total: " + total.ToString("C");
        }


        private void btnAdd_Click(object sender, EventArgs e)
        {
            //if (cbItems.SelectedValue == null || string.IsNullOrWhiteSpace(txtQuantity.Text))
            //{
            //    MessageBox.Show("Select item and enter quantity!");
            //    return;
            //}

            //if (!int.TryParse(txtQuantity.Text, out int qty))
            //{
            //    MessageBox.Show("Invalid quantity!");
            //    return;
            //}

            //// Get selected item info
            //DataRowView drv = cbItems.SelectedItem as DataRowView;
            //string itemName = drv["ItemName"].ToString();
            //decimal price = Convert.ToDecimal(drv["SellingPrice"]);
            //decimal subTotal = price * qty;

            //// Add to DataGridView
            //dgvOrder.Rows.Add(drv["ItemID"], itemName, qty, price, subTotal);

            //UpdateTotal();

            //NOTE: NEW SEC
            //if (cbItems.SelectedValue == null || string.IsNullOrWhiteSpace(txtQuantity.Text))
            //{
            //    MessageBox.Show("Select item and enter quantity!");
            //    return;
            //}

            //if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            //{
            //    MessageBox.Show("Invalid quantity!");
            //    return;
            //}

            //// Get selected item info
            //DataRowView drv = cbItems.SelectedItem as DataRowView;
            //int itemID = Convert.ToInt32(drv["ItemID"]);
            //string itemName = drv["ItemName"].ToString();
            //decimal price = Convert.ToDecimal(drv["SellingPrice"]);
            //decimal subTotal = price * qty;

            //// Check if item already exists in the DataGridView
            //bool itemExists = false;
            //foreach (DataGridViewRow row in dgvOrder.Rows)
            //{
            //    if (Convert.ToInt32(row.Cells["ItemID"].Value) == itemID)
            //    {
            //        // Item exists, increment quantity and update subtotal
            //        int existingQty = Convert.ToInt32(row.Cells["Quantity"].Value);
            //        int newQty = existingQty + qty;
            //        row.Cells["Quantity"].Value = newQty;
            //        row.Cells["SubTotal"].Value = newQty * price;
            //        itemExists = true;
            //        break;
            //    }
            //}

            //// If item doesn't exist, add a new row
            //if (!itemExists)
            //{
            //    dgvOrder.Rows.Add(itemID, itemName, qty, price, subTotal);
            //}

            //UpdateTotal();
            //txtQuantity.Clear();


            if (cbItems.SelectedValue == null || string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("Select item and enter quantity!");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Invalid quantity!");
                return;
            }

            // Get selected item info
            DataRowView drv = cbItems.SelectedItem as DataRowView;
            int stock = Convert.ToInt32(drv["QuantityInStock"]);

            if (qty > stock)
            {
                MessageBox.Show($"Not enough stock available. Current stock: {stock}");
                return;
            }

            string itemName = drv["ItemName"].ToString();
            decimal price = Convert.ToDecimal(drv["SellingPrice"]);
            decimal subTotal = price * qty;

            // Add to DataGridView
            dgvOrder.Rows.Add(drv["ItemID"], itemName, qty, price, subTotal);

            UpdateTotal();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            //if (dgvOrder.SelectedRows.Count > 0)
            //{
            //    foreach (DataGridViewRow row in dgvOrder.SelectedRows)
            //    {
            //        dgvOrder.Rows.Remove(row);
            //    }
            //    UpdateTotal();
            //}
            //else
            //{
            //    MessageBox.Show("Please select a row to remove.");
            //}
            if (dgvOrder.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select at least one row to remove.");
                return;
            }

            // Remove selected rows safely
            // Loop backwards so removing rows doesn't affect the index
            for (int i = dgvOrder.SelectedRows.Count - 1; i >= 0; i--)
            {
                dgvOrder.Rows.RemoveAt(dgvOrder.SelectedRows[i].Index);
            }

            UpdateTotal();
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            if (dgvOrder.Rows.Count == 0)
            {
                MessageBox.Show("No items to purchase.");
                return;
            }

            decimal totalAmount = 0;

            // Calculate total amount
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.Cells["Quantity"].Value != null && row.Cells["Price"].Value != null)
                {
                    int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                    decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                    totalAmount += qty * price;
                }
            }

            //using (OleDbConnection conn = new OleDbConnection(
            //    @"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Users\Keemchard Tamio\Desktop\RBMiniHardwareProj\RBMiniHardwareSalesSystem\RBMiniHardware.accdb"))
            using (OleDbConnection conn = Database.GetConnection())
            {
                conn.Open();
                OleDbTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1️⃣ Insert into Sales table
                    OleDbCommand cmdSale = new OleDbCommand(
                        "INSERT INTO Sales (SaleDate, TotalAmount) VALUES (?, ?)", conn, transaction);

                    cmdSale.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;
                    cmdSale.Parameters.Add("?", OleDbType.Currency).Value = totalAmount;

                    cmdSale.ExecuteNonQuery();

                    // Get the generated SaleID
                    OleDbCommand cmdGetID = new OleDbCommand("SELECT @@IDENTITY", conn, transaction);
                    int saleID = Convert.ToInt32(cmdGetID.ExecuteScalar());

                    // 2️⃣ Insert into SalesDetails table
                    foreach (DataGridViewRow row in dgvOrder.Rows)
                    {
                        if (row.Cells["ItemID"].Value != null &&
                            row.Cells["Quantity"].Value != null &&
                            row.Cells["Price"].Value != null)
                        {
                            int itemID = Convert.ToInt32(row.Cells["ItemID"].Value);
                            int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                            decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                            decimal subTotal = qty * price;

                            OleDbCommand cmdDetail = new OleDbCommand(
                                "INSERT INTO SalesDetails (SaleID, ItemID, Quantity, Price, SubTotal) VALUES (?, ?, ?, ?, ?)",
                                conn, transaction);

                            cmdDetail.Parameters.Add("?", OleDbType.Integer).Value = saleID;
                            cmdDetail.Parameters.Add("?", OleDbType.Integer).Value = itemID;
                            cmdDetail.Parameters.Add("?", OleDbType.Integer).Value = qty;
                            cmdDetail.Parameters.Add("?", OleDbType.Currency).Value = price;
                            cmdDetail.Parameters.Add("?", OleDbType.Currency).Value = subTotal;

                            cmdDetail.ExecuteNonQuery();

                            // After inserting SalesDetails
                            OleDbCommand cmdUpdateStock = new OleDbCommand(
                                "UPDATE Items SET QuantityInStock = QuantityInStock - ? WHERE ItemID = ?",
                                conn, transaction);

                            cmdUpdateStock.Parameters.AddWithValue("?", qty);       // Quantity sold
                            cmdUpdateStock.Parameters.AddWithValue("?", itemID);    // Item ID
                            cmdUpdateStock.ExecuteNonQuery();

                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("Purchase successful!");
                    dgvOrder.Rows.Clear();
                    lblTotal.Text = "Total: $0.00";
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cbItems_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cbItems_SelectedIndexChanged_1(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
