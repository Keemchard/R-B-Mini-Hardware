//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Data;
//using System.Data.OleDb;
//using System.Drawing;
//using System.Text;
//using System.Windows.Forms;

//namespace RBMiniHardwareSalesSystem
//{
//    public partial class FrmAddItem : Form
//    {
//        public FrmAddItem()
//        {
//            InitializeComponent();
//        }

//        private void btnSave_Click(object sender, EventArgs e)
//        {

//            // validate inputs
//            if (string.IsNullOrWhiteSpace(txtItemName.Text) ||
//                string.IsNullOrWhiteSpace(txtUnit.Text) ||
//                string.IsNullOrWhiteSpace(txtPrice.Text))
//            {
//                MessageBox.Show("Please fill all fields!");
//                return;
//            }

//            // validate price
//            if (!decimal.TryParse(txtPrice.Text, out decimal sellingPrice))
//            {
//                MessageBox.Show("Invalid price!");
//                return;
//            }

//            using (OleDbConnection con = Database.GetConnection())
//            {
//                con.Open();

//                // Insert into ITEMS table
//                OleDbCommand cmd = new OleDbCommand(
//                    "INSERT INTO Items (ItemName, Unit, SellingPrice) VALUES (?, ?, ?)", con);

//                cmd.Parameters.AddWithValue("?", txtItemName.Text);
//                cmd.Parameters.AddWithValue("?", txtUnit.Text);
//                cmd.Parameters.AddWithValue("?", sellingPrice);

//                cmd.ExecuteNonQuery();
//            }

//            MessageBox.Show("Item added successfully!");
//            this.Close(); // Close Add Item form

//        }

//        private void btnCancel_Click(object sender, EventArgs e)
//        {
//            this.Close();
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
    public partial class FrmAddItem : Form
    {
        public FrmAddItem()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtItemName.Text) ||
                string.IsNullOrWhiteSpace(txtUnit.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtStock.Text))
            {
                MessageBox.Show("Please fill all fields!");
                return;
            }

            // Validate price
            if (!decimal.TryParse(txtPrice.Text, out decimal sellingPrice))
            {
                MessageBox.Show("Invalid price!");
                return;
            }

            // Validate stock
            if (!int.TryParse(txtStock.Text, out int stock) || stock < 0)
            {
                MessageBox.Show("Invalid stock quantity!");
                return;
            }

            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                // Insert into ITEMS table
                OleDbCommand cmd = new OleDbCommand(
                    "INSERT INTO Items (ItemName, Unit, SellingPrice, QuantityInStock) VALUES (?, ?, ?, ?)", con);

                cmd.Parameters.AddWithValue("?", txtItemName.Text);
                cmd.Parameters.AddWithValue("?", txtUnit.Text);
                cmd.Parameters.AddWithValue("?", sellingPrice);
                cmd.Parameters.AddWithValue("?", stock);

                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Item added successfully!");
            this.Close(); // Close Add Item form
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
