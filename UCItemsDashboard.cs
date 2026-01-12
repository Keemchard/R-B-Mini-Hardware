//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Drawing;
//using System.Text;
//using System.Windows.Forms;

//namespace RBMiniHardwareSalesSystem
//{
//    public partial class UCItemsDashboard : Form
//    {
//        public UCItemsDashboard()
//        {
//            InitializeComponent();
//        }
//    }
//}


using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class UCItemsDashboard : UserControl
    {
        private int selectedItemId = 0;
        private Dictionary<string, decimal> priceMap = new Dictionary<string, decimal>();

        public UCItemsDashboard()
        {
            InitializeComponent();
            LoadItemConstants();
        }

        private void UCItemsDashboard_Load(object sender, EventArgs e)
        {
            LoadItems();
        }

        private void LoadItemConstants()
        {
            foreach (var item in ItemList.Items)
            {
                if (!cmbEditItemName.Items.Contains(item.Name))
                    cmbEditItemName.Items.Add(item.Name);

                string key = $"{item.Name}|{item.Description}";
                if (!priceMap.ContainsKey(key))
                    priceMap.Add(key, item.Price);
            }
        }

        private void LoadItems()
        {
            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();
                OleDbDataAdapter da = new OleDbDataAdapter(
                    @"SELECT ItemID, ItemName, [Description], Supplier, StockPrice, QuantityInStock FROM Items", con);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgvItems.DataSource = dt;
                dgvItems.Columns["ItemID"].Visible = false;
            }
        }

        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvItems.Rows[e.RowIndex];
            selectedItemId = Convert.ToInt32(row.Cells["ItemID"].Value);

            cmbEditItemName.Text = row.Cells["ItemName"].Value.ToString();
            cmbEditDescription.Text = row.Cells["Description"].Value.ToString();
            nudStockPrice.Value = Convert.ToDecimal(row.Cells["StockPrice"].Value);
            nudQuantity.Value = Convert.ToDecimal(row.Cells["QuantityInStock"].Value);
            txtSupplier.Text = row.Cells["Supplier"].Value.ToString();
        }

        private void btnUpdateItem_Click(object sender, EventArgs e)
        {
            if (selectedItemId == 0)
            {
                MessageBox.Show("Select an item first.");
                return;
            }

            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();
                OleDbCommand cmd = new OleDbCommand(
                    @"UPDATE Items SET ItemName=?, [Description]=?, Supplier=?, StockPrice=?, QuantityInStock=? WHERE ItemID=?", con);

                cmd.Parameters.AddWithValue("?", cmbEditItemName.Text);
                cmd.Parameters.AddWithValue("?", cmbEditDescription.Text);
                cmd.Parameters.AddWithValue("?", txtSupplier.Text);
                cmd.Parameters.AddWithValue("?", nudStockPrice.Value);
                cmd.Parameters.AddWithValue("?", nudQuantity.Value);
                cmd.Parameters.AddWithValue("?", selectedItemId);
                cmd.ExecuteNonQuery();
            }

            LoadItems();
            MessageBox.Show("Item updated successfully!");
        }
    }
}
