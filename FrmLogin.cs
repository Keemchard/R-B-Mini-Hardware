//using System;
//using System.Data.OleDb;
//using System.Windows.Forms;

//namespace RBMiniHardwareSalesSystem
//{
//    public partial class FrmLogin : Form
//    {
//        public FrmLogin()
//        {
//            InitializeComponent(); // this links to the Designer controls
//        }

//        private void btnLogin_Click(object sender, EventArgs e)
//        {
//            string username = txtUsername.Text.Trim();
//            string password = txtPassword.Text.Trim();

//            if (username == "" || password == "")
//            {
//                MessageBox.Show("Please enter username and password.");
//                return;
//            }

//            using (OleDbConnection conn = Database.GetConnection())
//            {
//                try
//                {
//                    conn.Open();
//                    string query = "SELECT * FROM Users WHERE Username=@username AND Password=@password";
//                    using (OleDbCommand cmd = new OleDbCommand(query, conn))
//                    {
//                        cmd.Parameters.AddWithValue("@username", username);
//                        cmd.Parameters.AddWithValue("@password", password);

//                        OleDbDataReader reader = cmd.ExecuteReader();
//                        if (reader.HasRows)
//                        {
//                            MessageBox.Show("Login successful!");
//                            // TODO: Open main form
//                        }
//                        else
//                        {
//                            MessageBox.Show("Invalid username or password.");
//                        }
//                    }
//                }
//                catch (Exception ex)
//                {
//                    MessageBox.Show("Database error: " + ex.Message);
//                }
//            }
//        }

//        private void InitializeComponent()
//        {
//            txtUsername = new TextBox();
//            txtPassword = new TextBox();
//            btnLogin = new Button();
//            btnSignup = new Button();
//            SuspendLayout();
//            // 
//            // txtUsername
//            // 
//            txtUsername.Location = new Point(198, 128);
//            txtUsername.Name = "txtUsername";
//            txtUsername.PlaceholderText = "Username";
//            txtUsername.Size = new Size(100, 23);
//            txtUsername.TabIndex = 0;
//            // 
//            // txtPassword
//            // 
//            txtPassword.Location = new Point(198, 178);
//            txtPassword.Name = "txtPassword";
//            txtPassword.PlaceholderText = "Password";
//            txtPassword.Size = new Size(100, 23);
//            txtPassword.TabIndex = 1;
//            // 
//            // btnLogin
//            // 
//            btnLogin.Location = new Point(151, 228);
//            btnLogin.Name = "btnLogin";
//            btnLogin.Size = new Size(75, 23);
//            btnLogin.TabIndex = 2;
//            btnLogin.Text = "Login";
//            btnLogin.UseVisualStyleBackColor = true;
//            btnLogin.Click += btnLogin_Click_1;
//            // 
//            // btnSignup
//            // 
//            btnSignup.Location = new Point(270, 228);
//            btnSignup.Name = "btnSignup";
//            btnSignup.Size = new Size(75, 23);
//            btnSignup.TabIndex = 3;
//            btnSignup.Text = "Signup";
//            btnSignup.UseVisualStyleBackColor = true;
//            btnSignup.Click += btnSignup_Click_1;
//            // 
//            // FrmLogin
//            // 
//            ClientSize = new Size(520, 464);
//            Controls.Add(btnSignup);
//            Controls.Add(btnLogin);
//            Controls.Add(txtPassword);
//            Controls.Add(txtUsername);
//            Name = "FrmLogin";
//            ResumeLayout(false);
//            PerformLayout();

//        }

//        private void btnSignup_Click(object sender, EventArgs e)
//        {
//            MessageBox.Show("Signup clicked.");
//        }

//        private void btnLogin_Click_1(object sender, EventArgs e)
//        {
//            using (OleDbConnection con = Database.GetConnection())
//            {
//                con.Open();

//                OleDbCommand cmd = new OleDbCommand(
//                    "SELECT COUNT(*) FROM Users WHERE Username=? AND [Password]=?", con);

//                cmd.Parameters.AddWithValue("?", txtUsername.Text);
//                cmd.Parameters.AddWithValue("?", txtPassword.Text);

//                int count = (int)cmd.ExecuteScalar();

//                if (count > 0)
//                {
//                    FrmItems frm = new FrmItems();
//                    frm.Show();
//                    this.Hide();
//                }
//                else
//                {
//                    MessageBox.Show("Invalid username or password");
//                }
//            }
//        }

//        private TextBox txtUsername;
//        private Button btnLogin;
//        private Button btnSignup;
//        private TextBox txtPassword;

//        private void btnSignup_Click_1(object sender, EventArgs e)
//        {
//            FrmSignup frm = new FrmSignup();
//            frm.Show();
//            this.Hide();
//        }
//    }
//}

using System;
using System.Data.OleDb;
using System.Drawing;
using System.Windows.Forms;

namespace RBMiniHardwareSalesSystem
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter username and password.");
                return;
            }

            using (OleDbConnection con = Database.GetConnection())
            {
                con.Open();

                OleDbCommand cmd = new OleDbCommand(
                    "SELECT COUNT(*) FROM Users WHERE Username=? AND [Password]=?", con);

                cmd.Parameters.AddWithValue("?", txtUsername.Text);
                cmd.Parameters.AddWithValue("?", txtPassword.Text);

                int count = (int)cmd.ExecuteScalar();

                if (count > 0)
                {
                    FrmItems frm = new FrmItems();
                    frm.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Invalid username or password!");
                }
            }
        }

        private void btnSignup_Click(object sender, EventArgs e)
        {
            FrmSignup frm = new FrmSignup();
            frm.Show();
            this.Hide();
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmLogin));
            header = new Panel();
            card = new Panel();
            label1 = new Label();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnLogin = new Button();
            btnSignup = new Button();
            pictureBox1 = new PictureBox();
            contextMenuStrip1 = new ContextMenuStrip(components);
            card.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // header
            // 
            header.BackColor = Color.FromArgb(31, 60, 136);
            header.Dock = DockStyle.Top;
            header.Location = new Point(0, 0);
            header.Name = "header";
            header.Size = new Size(796, 68);
            header.TabIndex = 0;
            // 
            // card
            // 
            card.BackColor = Color.White;
            card.Controls.Add(label1);
            card.Controls.Add(txtUsername);
            card.Controls.Add(txtPassword);
            card.Controls.Add(btnLogin);
            card.Controls.Add(btnSignup);
            card.Location = new Point(12, 83);
            card.Name = "card";
            card.Size = new Size(391, 386);
            card.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            label1.Location = new Point(151, 24);
            label1.Name = "label1";
            label1.Size = new Size(80, 30);
            label1.TabIndex = 4;
            label1.Text = "LOGIN";
            label1.Click += label1_Click;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(42, 84);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(302, 47);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(42, 148);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(302, 47);
            txtPassword.TabIndex = 1;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(31, 60, 136);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(42, 243);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(302, 51);
            btnLogin.TabIndex = 2;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnSignup
            // 
            btnSignup.FlatStyle = FlatStyle.Flat;
            btnSignup.Font = new Font("Segoe UI", 9F);
            btnSignup.Location = new Point(42, 306);
            btnSignup.Name = "btnSignup";
            btnSignup.Size = new Size(302, 46);
            btnSignup.TabIndex = 3;
            btnSignup.Text = "Create Account";
            btnSignup.Click += btnSignup_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(420, 107);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(364, 333);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            pictureBox1.Click += pictureBox1_Click_1;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // FrmLogin
            // 
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(796, 481);
            Controls.Add(pictureBox1);
            Controls.Add(header);
            Controls.Add(card);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login - RB Mini Hardware POS";
            card.ResumeLayout(false);
            card.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        private TextBox txtUsername;
        private TextBox txtPassword;
        private Button btnLogin;
        private Panel header;
        private Panel card;
        private PictureBox pictureBox1;
        private Label label1;
        private ContextMenuStrip contextMenuStrip1;
        private System.ComponentModel.IContainer components;
        private Button btnSignup;

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
