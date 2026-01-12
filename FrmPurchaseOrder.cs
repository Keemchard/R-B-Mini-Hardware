

using System;
using System.Data;
using System.Data.OleDb;
using System.Linq;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmPurchaseOrder : Form
    {
        private DataTable itemsTable;

        public FrmPurchaseOrder()
        {
            InitializeComponent();
        }

        private void FrmPurchaseOrder_Load(object sender, EventArgs e)
        {
            LoadItems();
            SetupDgvOrder();

        }

        private void LoadItems()
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();
                OleDbDataAdapter da = new OleDbDataAdapter(
                    "SELECT ItemID, ItemName, [Description], StockPrice, QuantityInStock FROM Items", con);

                itemsTable = new DataTable();
                da.Fill(itemsTable);
            }

            // Only create distinct list for dropdown display
            var distinctItems = itemsTable.AsEnumerable()
                .GroupBy(r => r["ItemName"].ToString())
                .Select(g => g.First())
                .CopyToDataTable();

            cbItems.DataSource = distinctItems;
            cbItems.DisplayMember = "ItemName";
            cbItems.ValueMember = "ItemID"; // just for display
        }


        private void SetupDgvOrder()
        {
            dgvOrder.Columns.Clear();

            dgvOrder.Columns.Add("ItemID", "ItemID");
            dgvOrder.Columns["ItemID"].Visible = false;

            dgvOrder.Columns.Add("ItemName", "Item Name");
            dgvOrder.Columns.Add("Description", "Description");

            dgvOrder.Columns.Add("Price", "Price");
            dgvOrder.Columns["Price"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvOrder.Columns["Price"].DefaultCellStyle.Format = "C2";

            dgvOrder.Columns.Add("Quantity", "Quantity");
            dgvOrder.Columns["Quantity"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;

            dgvOrder.Columns.Add("SubTotal", "SubTotal");
            dgvOrder.Columns["SubTotal"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvOrder.Columns["SubTotal"].DefaultCellStyle.Format = "C2";

            // Make all columns fill the width
            dgvOrder.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvOrder.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.AllCells;
            dgvOrder.AllowUserToResizeColumns = true;
            dgvOrder.AllowUserToResizeRows = false;
        }



        private void UpdateTotal()
        {
            decimal total = 0;
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.Cells["SubTotal"].Value != null)
                    total += Convert.ToDecimal(row.Cells["SubTotal"].Value);
            }
            lblTotal.Text = "Total: ₱" + total.ToString("N2");
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cbItems.SelectedItem == null || cbDescription.SelectedItem == null)
            {
                MessageBox.Show("Please select item and description.");
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Invalid quantity.");
                return;
            }

            string itemName = cbItems.Text.Trim();
            string description = cbDescription.Text.Trim();

            // 🔒 ALWAYS find the REAL row from Items table
            DataRow itemRow = itemsTable.AsEnumerable()
                .FirstOrDefault(r =>
                    r["ItemName"].ToString() == itemName &&
                    r["Description"].ToString() == description);

            if (itemRow == null)
            {
                MessageBox.Show($"Item \"{itemName}\" with description \"{description}\" not found in inventory!");
                return;
            }

            int itemID = Convert.ToInt32(itemRow["ItemID"]);  // ✅ REAL ItemID
            int stock = Convert.ToInt32(itemRow["QuantityInStock"]);

            if (qty > stock)
            {
                MessageBox.Show($"Not enough stock. Available: {stock}");
                return;
            }

            decimal price = Convert.ToDecimal(itemRow["StockPrice"]);
            decimal subTotal = price * qty;

            // 🔁 Merge if same item + description already exists
            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.IsNewRow) continue;

                string rowItem = row.Cells["ItemName"].Value?.ToString() ?? "";
                string rowDesc = row.Cells["Description"].Value?.ToString() ?? "";

                if (rowItem == itemName && rowDesc == description)
                {
                    int currentQty = Convert.ToInt32(row.Cells["Quantity"].Value);
                    int newQty = currentQty + qty;

                    if (newQty > stock)
                    {
                        MessageBox.Show($"Total quantity exceeds stock. Available: {stock}");
                        return;
                    }

                    row.Cells["Quantity"].Value = newQty;
                    row.Cells["SubTotal"].Value = newQty * price;

                    UpdateTotal();
                    txtQuantity.Clear();
                    return;
                }
            }

            // ➕ Add new row
            dgvOrder.Rows.Add(
                itemID,
                itemName,
                description,
                price,
                qty,
                subTotal
            );

            UpdateTotal();
            txtQuantity.Clear();
        }



        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (dgvOrder.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select at least one row to remove.");
                return;
            }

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

            foreach (DataGridViewRow row in dgvOrder.Rows)
            {
                if (row.IsNewRow) continue;
                totalAmount += Convert.ToDecimal(row.Cells["SubTotal"].Value);
            }

            using (OleDbConnection conn = Database.GetConnection())
            {
                conn.Open();
                OleDbTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1️⃣ Insert Sale
                    OleDbCommand cmdSale = new OleDbCommand(
                        "INSERT INTO Sales (SaleDate, TotalAmount) VALUES (?, ?)",
                        conn, transaction);
                    cmdSale.Parameters.Add("?", OleDbType.Date).Value = DateTime.Now;
                    cmdSale.Parameters.Add("?", OleDbType.Currency).Value = totalAmount;
                    cmdSale.ExecuteNonQuery();

                    // 2️⃣ Get SaleID
                    OleDbCommand cmdIdentity = new OleDbCommand(
                        "SELECT @@IDENTITY", conn, transaction);
                    int saleID = Convert.ToInt32(cmdIdentity.ExecuteScalar());

                    // 3️⃣ Insert Sale Details
                    foreach (DataGridViewRow row in dgvOrder.Rows)
                    {
                        if (row.IsNewRow) continue;

                        int itemID = Convert.ToInt32(row.Cells["ItemID"].Value);
                        int qty = Convert.ToInt32(row.Cells["Quantity"].Value);
                        decimal price = Convert.ToDecimal(row.Cells["Price"].Value);
                        decimal subTotal = Convert.ToDecimal(row.Cells["SubTotal"].Value);
                        string description = row.Cells["Description"].Value?.ToString() ?? "";

                        // ✅ FK-SAFE insert
                        OleDbCommand cmdDetail = new OleDbCommand(
                            @"INSERT INTO SalesDetails 
                      (SaleID, ItemID, Description, Quantity, Price, SubTotal)
                      VALUES (?, ?, ?, ?, ?, ?)",
                            conn, transaction);

                        cmdDetail.Parameters.Add("?", OleDbType.Integer).Value = saleID;
                        cmdDetail.Parameters.Add("?", OleDbType.Integer).Value = itemID;
                        cmdDetail.Parameters.Add("?", OleDbType.VarChar).Value = description;
                        cmdDetail.Parameters.Add("?", OleDbType.Integer).Value = qty;
                        cmdDetail.Parameters.Add("?", OleDbType.Currency).Value = price;
                        cmdDetail.Parameters.Add("?", OleDbType.Currency).Value = subTotal;
                        cmdDetail.ExecuteNonQuery();

                        // 4️⃣ Update stock
                        OleDbCommand cmdStock = new OleDbCommand(
                            "UPDATE Items SET QuantityInStock = QuantityInStock - ? WHERE ItemID = ?",
                            conn, transaction);
                        cmdStock.Parameters.Add("?", OleDbType.Integer).Value = qty;
                        cmdStock.Parameters.Add("?", OleDbType.Integer).Value = itemID;
                        cmdStock.ExecuteNonQuery();
                    }

                    transaction.Commit();

                    MessageBox.Show("Purchase successful!");
                    dgvOrder.Rows.Clear();
                    lblTotal.Text = "Total: ₱0.00";

                    LoadItems(); // refresh stock
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Purchase failed:\n" + ex.Message);
                }
            }
        }


        private void cbItems_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDescriptionDropdown();
        }

        private void UpdateDescriptionDropdown()
        {
            cbDescription.Items.Clear();
            if (cbItems.SelectedItem == null) return;

            DataRowView drvItem = cbItems.SelectedItem as DataRowView;
            string selectedItemName = drvItem["ItemName"].ToString();

            // Get all rows matching this item name
            var rows = itemsTable.AsEnumerable()
                                .Where(r => r["ItemName"].ToString() == selectedItemName);

            foreach (var row in rows)
            {
                string desc = row["Description"].ToString();
                if (!cbDescription.Items.Contains(desc))
                    cbDescription.Items.Add(desc);
            }

            if (cbDescription.Items.Count > 0)
                cbDescription.SelectedIndex = 0;
        }



        private void cbDescription_SelectedIndexChanged(object sender, EventArgs e)
        {
            // optional: could update price if multiple descriptions have different prices in future
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
