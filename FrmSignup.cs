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
//    public partial class FrmSignup : Form
//    {
//        public FrmSignup()
//        {
//            InitializeComponent();

//        }

//        private void btnCreate_Click(object sender, EventArgs e)
//        {
//            using (OleDbConnection con = Database.GetConnection())
//            {
//                con.Open();

//                OleDbCommand cmd = new OleDbCommand(
//                    "INSERT INTO Users (Username, [Password]) VALUES (?, ?)", con);

//                cmd.Parameters.AddWithValue("?", txtUsername.Text);
//                cmd.Parameters.AddWithValue("?", txtPassword.Text);

//                cmd.ExecuteNonQuery();

//                MessageBox.Show("Account created successfully!");

//                FrmLogin frm = new FrmLogin();
//                frm.Show();
//                this.Hide();
//            }
//        }
//    }
//}


using System;
using System.Data.OleDb;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmSignup : Form
    {
        public FrmSignup()
        {
            InitializeComponent();
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text.Trim();

            // 1️⃣ Validate inputs
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please enter username and password.", "Validation",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (password.Length < 4)
            {
                MessageBox.Show("Password must be at least 4 characters long.",
                    "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (OleDbConnection con = Database.GetConnection())
            {
                try
                {
                    con.Open();

                    // 2️⃣ Check if username already exists
                    OleDbCommand checkCmd = new OleDbCommand(
                        "SELECT COUNT(*) FROM Users WHERE Username = ?", con);
                    checkCmd.Parameters.AddWithValue("?", username);

                    int exists = Convert.ToInt32(checkCmd.ExecuteScalar());

                    if (exists > 0)
                    {
                        MessageBox.Show("Username already exists. Please choose another.",
                            "Duplicate Username", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }

                    // 3️⃣ Insert new user
                    OleDbCommand insertCmd = new OleDbCommand(
                        "INSERT INTO Users (Username, [Password]) VALUES (?, ?)", con);
                    insertCmd.Parameters.AddWithValue("?", username);
                    insertCmd.Parameters.AddWithValue("?", password);

                    insertCmd.ExecuteNonQuery();

                    MessageBox.Show("Account created successfully!",
                        "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // 4️⃣ Return to Login
                    FrmLogin frm = new FrmLogin();
                    frm.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error creating account:\n" + ex.Message,
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void lblLogo_Click(object sender, EventArgs e)
        {

        }
    }
}
