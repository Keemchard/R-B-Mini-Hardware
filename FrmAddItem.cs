


using System;
using System.Collections.Generic;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmAddItem : Form
    {
        // Dictionary to map ItemName + Description → StockPrice
        private Dictionary<string, decimal> priceMap = new Dictionary<string, decimal>();

        public FrmAddItem()
        {
            InitializeComponent();
            LoadItemList();
        }

        private void LoadItemList()
        {
            foreach (var item in ItemList.Items)
            {
                // Add unique ItemName to combobox
                if (!cmbItemName.Items.Contains(item.Name))
                    cmbItemName.Items.Add(item.Name);

                // Map ItemName|Description -> StockPrice
                string key = $"{item.Name}|{item.Description}";
                if (!priceMap.ContainsKey(key))
                {
                    priceMap.Add(key, item.Price);
                }
            }
        }

        private void UpdateDescriptions()
        {
            cmbDescription.Items.Clear();
            string selectedItem = cmbItemName.Text;

            foreach (var key in priceMap.Keys)
            {
                var parts = key.Split('|');
                if (parts[0] == selectedItem && !cmbDescription.Items.Contains(parts[1]))
                    cmbDescription.Items.Add(parts[1]);
            }

            if (cmbDescription.Items.Count > 0)
                cmbDescription.SelectedIndex = 0;
        }

        private void UpdatePrice()
        {
            string selectedItem = cmbItemName.Text;
            string selectedDesc = cmbDescription.Text;
            string key = $"{selectedItem}|{selectedDesc}";

            if (priceMap.ContainsKey(key))
            {
                nudStockPrice.Value = priceMap[key];
            }
        }

        private void cmbItemName_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateDescriptions();
            UpdatePrice();
        }

        private void cmbDescription_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        private void cmbItemName_TextChanged(object sender, EventArgs e)
        {
            UpdateDescriptions();
            UpdatePrice();
        }

        private void cmbDescription_TextChanged(object sender, EventArgs e)
        {
            UpdatePrice();
        }

        //private void btnSave_Click(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrWhiteSpace(cmbItemName.Text) ||
        //        string.IsNullOrWhiteSpace(cmbDescription.Text) ||
        //        string.IsNullOrWhiteSpace(txtSupplier.Text))
        //    {
        //        MessageBox.Show("Please fill all fields!");
        //        return;
        //    }

        //    using (OleDbConnection con = Database.GetConnection())
        //    {
        //        con.Open();

        //        OleDbCommand cmd = new OleDbCommand(
        //            "INSERT INTO Items (ItemName, [Description], Supplier, StockPrice, QuantityInStock) VALUES (?, ?, ?, ?, ?)", con);

        //        cmd.Parameters.AddWithValue("?", cmbItemName.Text);
        //        cmd.Parameters.AddWithValue("?", cmbDescription.Text);
        //        cmd.Parameters.AddWithValue("?", txtSupplier.Text);
        //        cmd.Parameters.AddWithValue("?", nudStockPrice.Value);
        //        cmd.Parameters.AddWithValue("?", nudQuantity.Value);

        //        cmd.ExecuteNonQuery();
        //    }

        //    MessageBox.Show("Item added successfully!");
        //    this.Close();
        //}
        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate required fields
            if (string.IsNullOrWhiteSpace(cmbItemName.Text) ||
                string.IsNullOrWhiteSpace(cmbDescription.Text) ||
                string.IsNullOrWhiteSpace(txtSupplier.Text) ||
                string.IsNullOrWhiteSpace(txtBrand.Text))
            {
                MessageBox.Show("Please fill all fields!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validate DateOfDelivery
            if (!dtpDateOfDelivery.Checked)
            {
                MessageBox.Show("Please select Date of Delivery.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (OleDbConnection con = Database.GetConnection())
                {
                    con.Open();

                    OleDbCommand cmd = new OleDbCommand(
                        "INSERT INTO Items (ItemName, [Description], Supplier, StockPrice, QuantityInStock, Brand, DateOfDelivery) " +
                        "VALUES (?, ?, ?, ?, ?, ?, ?)", con);

                    cmd.Parameters.AddWithValue("?", cmbItemName.Text);                             // Short Text
                    cmd.Parameters.AddWithValue("?", cmbDescription.Text);                          // Short Text
                    cmd.Parameters.AddWithValue("?", txtSupplier.Text);                             // Short Text
                    cmd.Parameters.AddWithValue("?", Convert.ToDouble(nudStockPrice.Value));        // Currency as Double
                    cmd.Parameters.AddWithValue("?", Convert.ToInt32(nudQuantity.Value));           // Long Integer
                    cmd.Parameters.AddWithValue("?", txtBrand.Text);                                 // Short Text
                    cmd.Parameters.AddWithValue("?", dtpDateOfDelivery.Value.Date);                 // Date/Time only

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Item added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding item:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void lblDateOfDelivery_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}
