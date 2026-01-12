

//using System;
//using System.Collections.Generic;
//using System.Data;
//using System.Data.OleDb;
//using System.Drawing;
//using System.Windows.Forms;

//namespace RBMiniHardwareSalesSystem
//{
//    public partial class FrmItems : Form
//    {
//        private int selectedItemId = 0;
//        private Dictionary<string, decimal> priceMap = new Dictionary<string, decimal>();

//        public FrmItems()
//        {
//            InitializeComponent();
//            LoadItemConstants();
//        }

//        // ================= LOAD ITEM CONSTANTS =================
//        private void LoadItemConstants()
//        {
//            foreach (var item in ItemList.Items)
//            {
//                if (!cmbEditItemName.Items.Contains(item.Name))
//                    cmbEditItemName.Items.Add(item.Name);

//                string key = $"{item.Name}|{item.Description}";
//                if (!priceMap.ContainsKey(key))
//                    priceMap.Add(key, item.Price);
//            }
//        }

//        private void UpdateDescriptions()
//        {
//            cmbEditDescription.Items.Clear();
//            string selectedItem = cmbEditItemName.Text;

//            foreach (var key in priceMap.Keys)
//            {
//                var parts = key.Split('|');
//                if (parts[0] == selectedItem && !cmbEditDescription.Items.Contains(parts[1]))
//                    cmbEditDescription.Items.Add(parts[1]);
//            }

//            if (cmbEditDescription.Items.Count > 0)
//                cmbEditDescription.SelectedIndex = 0;
//        }

//        private void UpdatePrice()
//        {
//            string selectedItem = cmbEditItemName.Text;
//            string selectedDesc = cmbEditDescription.Text;
//            string key = $"{selectedItem}|{selectedDesc}";

//            if (priceMap.ContainsKey(key))
//                nudStockPrice.Value = priceMap[key];
//        }

//        // ================= FORM LOAD =================
//        private void FrmItems_Load(object sender, EventArgs e)
//        {
//            LoadItems();
//        }

//        // ================= LOAD ITEMS =================
//        //private void LoadItems()
//        //{
//        //    using (OleDbConnection con = Database.GetConnection())
//        //    {
//        //        con.Open();

//        //        OleDbDataAdapter da = new OleDbDataAdapter(
//        //            @"SELECT ItemID, ItemName, [Description], Brand, Supplier, StockPrice, QuantityInStock, DateOfDelivery FROM Items", con);

//        //        DataTable dt = new DataTable();
//        //        da.Fill(dt);

//        //        dgvItems.DataSource = dt;

//        //        dgvItems.Columns["ItemID"].Visible = false;
//        //        dgvItems.Columns["ItemName"].HeaderText = "Item Name";
//        //        dgvItems.Columns["Description"].HeaderText = "Description";
//        //        dgvItems.Columns["Brand"].HeaderText = "Brand";
//        //        dgvItems.Columns["Supplier"].HeaderText = "Supplier";
//        //        dgvItems.Columns["StockPrice"].HeaderText = "Inventory Cost";
//        //        dgvItems.Columns["QuantityInStock"].HeaderText = "Stock Qty";
//        //        dgvItems.Columns["DateOfDelivery"].HeaderText = "Delivery Date";

//        //        // Low stock formatting
//        //        foreach (DataGridViewRow row in dgvItems.Rows)
//        //        {
//        //            if (row.Cells["QuantityInStock"].Value != DBNull.Value)
//        //            {
//        //                int qty = Convert.ToInt32(row.Cells["QuantityInStock"].Value);
//        //                if (qty < 10)
//        //                {
//        //                    row.Cells["QuantityInStock"].Style.ForeColor = Color.Red;
//        //                    row.Cells["QuantityInStock"].Style.Font = new Font(dgvItems.Font, FontStyle.Bold);
//        //                }
//        //            }
//        //        }
//        //    }
//        //}

//        private void LoadItems()
//        {
//            using (OleDbConnection con = Database.GetConnection())
//            {
//                con.Open();

//                OleDbDataAdapter da = new OleDbDataAdapter(
//                    @"SELECT ItemID, ItemName, [Description], Brand, Supplier, StockPrice, QuantityInStock, DateOfDelivery FROM Items", con);

//                DataTable dt = new DataTable();
//                da.Fill(dt);

//                dgvItems.DataSource = dt;

//                dgvItems.Columns["ItemID"].Visible = false;
//                dgvItems.Columns["ItemName"].HeaderText = "Item Name";
//                dgvItems.Columns["Description"].HeaderText = "Description";
//                dgvItems.Columns["Brand"].HeaderText = "Brand";
//                dgvItems.Columns["Supplier"].HeaderText = "Supplier";
//                dgvItems.Columns["StockPrice"].HeaderText = "Inventory Cost";
//                dgvItems.Columns["QuantityInStock"].HeaderText = "Stock Qty";
//                dgvItems.Columns["DateOfDelivery"].HeaderText = "Delivery Date";

//                // Add Edit button column (only once)
//                if (!dgvItems.Columns.Contains("Edit"))
//                {
//                    DataGridViewButtonColumn editCol = new DataGridViewButtonColumn();
//                    editCol.Name = "Edit";
//                    editCol.HeaderText = "";
//                    editCol.Text = "Edit";
//                    editCol.UseColumnTextForButtonValue = true;
//                    editCol.Width = 60;
//                    dgvItems.Columns.Add(editCol);
//                }
//            }
//        }


//        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
//        {
//            if (e.RowIndex < 0) return;

//            DataGridViewRow row = dgvItems.Rows[e.RowIndex];

//            selectedItemId = Convert.ToInt32(row.Cells["ItemID"].Value);

//            cmbEditItemName.Text = row.Cells["ItemName"].Value.ToString();
//            cmbEditDescription.Text = row.Cells["Description"].Value.ToString();
//            txtSupplier.Text = row.Cells["Supplier"].Value.ToString();
//            nudStockPrice.Value = Convert.ToDecimal(row.Cells["StockPrice"].Value);
//            nudQuantity.Value = Convert.ToDecimal(row.Cells["QuantityInStock"].Value);

//            // ================= Date of Delivery =================
//            if (row.Cells["DateOfDelivery"].Value != DBNull.Value)
//                dtpDateOfDelivery.Value = Convert.ToDateTime(row.Cells["DateOfDelivery"].Value);
//            else
//                dtpDateOfDelivery.Value = DateTime.Today; // or any default value

//        }



//        // ================= SEARCH =================
//        private void txtSearch_TextChanged(object sender, EventArgs e)
//        {
//            using (OleDbConnection con = Database.GetConnection())
//            {
//                con.Open();

//                OleDbDataAdapter da = new OleDbDataAdapter(
//                    "SELECT ItemID, ItemName, [Description], Brand, Supplier, StockPrice, QuantityInStock, DateOfDelivery FROM Items WHERE ItemName LIKE ?", con);

//                da.SelectCommand.Parameters.AddWithValue("?", "%" + txtSearch.Text + "%");

//                DataTable dt = new DataTable();
//                da.Fill(dt);

//                dgvItems.DataSource = dt;
//                dgvItems.Columns["ItemID"].Visible = false;
//            }
//        }

//        // ================= UPDATE ITEM =================
//        private void btnUpdateItem_Click(object sender, EventArgs e)
//        {
//            if (selectedItemId == 0)
//            {
//                MessageBox.Show("Please select an item first.");
//                return;
//            }

//            using (OleDbConnection con = Database.GetConnection())
//            {
//                con.Open();

//                OleDbCommand cmd = new OleDbCommand(
//                    @"UPDATE Items SET 
//                        ItemName = ?, 
//                        [Description] = ?, 
//                        Brand = ?,
//                        Supplier = ?, 
//                        StockPrice = ?, 
//                        QuantityInStock = ?,
//                        DateOfDelivery = ?
//                      WHERE ItemID = ?", con);

//                cmd.Parameters.AddWithValue("?", cmbEditItemName.Text);
//                cmd.Parameters.AddWithValue("?", cmbEditDescription.Text);
//                cmd.Parameters.AddWithValue("?", txtBrand.Text);
//                cmd.Parameters.AddWithValue("?", txtSupplier.Text);
//                cmd.Parameters.AddWithValue("?", nudStockPrice.Value);
//                cmd.Parameters.AddWithValue("?", nudQuantity.Value);
//                cmd.Parameters.AddWithValue("?", dtpDateOfDelivery.Value);
//                cmd.Parameters.AddWithValue("?", selectedItemId);

//                cmd.ExecuteNonQuery();
//            }

//            MessageBox.Show("Item updated successfully!");
//            LoadItems();
//        }

//        // ================= COMBOBOX EVENTS =================
//        private void cmbEditItemName_SelectedIndexChanged(object sender, EventArgs e) => UpdateDescriptions();
//        private void cmbEditItemName_TextChanged(object sender, EventArgs e) { UpdateDescriptions(); UpdatePrice(); }
//        private void cmbEditDescription_SelectedIndexChanged(object sender, EventArgs e) => UpdatePrice();
//        private void cmbEditDescription_TextChanged(object sender, EventArgs e) => UpdatePrice();

//        // ================= BUTTON EVENTS =================
//        private void btnAddItem_Click(object sender, EventArgs e)
//        {
//            FrmAddItem frm = new FrmAddItem();
//            frm.ShowDialog();
//            LoadItems();
//        }

//        private void btnPurchase_Click(object sender, EventArgs e)
//        {
//            FrmPurchaseOrder frm = new FrmPurchaseOrder();
//            frm.ShowDialog();
//            LoadItems();
//        }

//        private void btnCOGSMonitoring_Click(object sender, EventArgs e)
//        {
//            FrmCOGSMonitoring frm = new FrmCOGSMonitoring();
//            frm.ShowDialog();
//        }

//        private void btnLogout_Click(object sender, EventArgs e)
//        {
//            FrmLogin frmLogin = new FrmLogin();
//            frmLogin.Show();
//            Close();
//        }

//        private void groupBox1_Enter(object sender, EventArgs e)
//        {

//        }
//    }
//}



using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmItems : Form
    {
        public FrmItems()
        {
            InitializeComponent();
        }

        // ================= FORM LOAD =================
        private void FrmItems_Load(object sender, EventArgs e)
        {
            LoadItems();
        }

        // ================= LOAD ITEMS =================
        private void LoadItems()
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                OleDbDataAdapter da = new OleDbDataAdapter(
                    @"SELECT ItemID, ItemName, [Description], Brand, Supplier, StockPrice, QuantityInStock, DateOfDelivery FROM Items", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvItems.DataSource = dt;

                dgvItems.Columns["ItemID"].Visible = false;
                dgvItems.Columns["ItemName"].HeaderText = "Item Name";
                dgvItems.Columns["Description"].HeaderText = "Description";
                dgvItems.Columns["Brand"].HeaderText = "Brand";
                dgvItems.Columns["Supplier"].HeaderText = "Supplier";
                dgvItems.Columns["StockPrice"].HeaderText = "Inventory Cost";
                dgvItems.Columns["QuantityInStock"].HeaderText = "Stock Qty";
                dgvItems.Columns["DateOfDelivery"].HeaderText = "Delivery Date";

                // Add Edit button column (if not exists)
                if (!dgvItems.Columns.Contains("Edit"))
                {
                    DataGridViewButtonColumn editButton = new DataGridViewButtonColumn();
                    editButton.Name = "Edit";
                    editButton.HeaderText = "Action";
                    editButton.Text = "Edit";
                    editButton.UseColumnTextForButtonValue = true;
                    dgvItems.Columns.Add(editButton);
                }

                // Low stock formatting
                foreach (DataGridViewRow row in dgvItems.Rows)
                {
                    if (row.Cells["QuantityInStock"].Value != DBNull.Value)
                    {
                        int qty = Convert.ToInt32(row.Cells["QuantityInStock"].Value);
                        if (qty < 10)
                        {
                            row.Cells["QuantityInStock"].Style.ForeColor = Color.Red;
                            row.Cells["QuantityInStock"].Style.Font = new Font(dgvItems.Font, FontStyle.Bold);
                        }
                    }
                }
            }
        }

        // ================= CELL CLICK =================
        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            // If Edit button clicked
            if (dgvItems.Columns[e.ColumnIndex].Name == "Edit")
            {
                int itemId = Convert.ToInt32(dgvItems.Rows[e.RowIndex].Cells["ItemID"].Value);
                FrmEditItem editForm = new FrmEditItem(itemId);
                editForm.ShowDialog();
                LoadItems();
            }
        }

        // ================= SEARCH =================
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                OleDbDataAdapter da = new OleDbDataAdapter(
                    "SELECT ItemID, ItemName, [Description], Brand, Supplier, StockPrice, QuantityInStock, DateOfDelivery FROM Items WHERE ItemName LIKE ?", con);

                da.SelectCommand.Parameters.AddWithValue("?", "%" + txtSearch.Text + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvItems.DataSource = dt;
                dgvItems.Columns["ItemID"].Visible = false;

                // Add Edit button column (if not exists)
                if (!dgvItems.Columns.Contains("Edit"))
                {
                    DataGridViewButtonColumn editButton = new DataGridViewButtonColumn();
                    editButton.Name = "Edit";
                    editButton.HeaderText = "Action";
                    editButton.Text = "Edit";
                    editButton.UseColumnTextForButtonValue = true;
                    dgvItems.Columns.Add(editButton);
                }
            }
        }

        // ================= BUTTON EVENTS =================
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            FrmAddItem frm = new FrmAddItem();
            frm.ShowDialog();
            LoadItems();
        }

        private void btnPurchase_Click(object sender, EventArgs e)
        {
            FrmPurchaseOrder frm = new FrmPurchaseOrder();
            frm.ShowDialog();
            LoadItems();
        }

        private void btnCOGSMonitoring_Click(object sender, EventArgs e)
        {
            FrmTransaction frm = new FrmTransaction();
            frm.ShowDialog();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            FrmLogin frmLogin = new FrmLogin();
            frmLogin.Show();
            Close();
        }
    }
}
