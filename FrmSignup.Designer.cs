//namespace RBMiniHardwareSalesSystem
//{
//    partial class FrmSignup
//    {
//        /// <summary>
//        /// Required designer variable.
//        /// </summary>
//        private System.ComponentModel.IContainer components = null;

//        /// <summary>
//        /// Clean up any resources being used.
//        /// </summary>
//        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
//        protected override void Dispose(bool disposing)
//        {
//            if (disposing && (components != null))
//            {
//                components.Dispose();
//            }
//            base.Dispose(disposing);
//        }

//        #region Windows Form Designer generated code

//        /// <summary>
//        /// Required method for Designer support - do not modify
//        /// the contents of this method with the code editor.
//        /// </summary>
//        private void InitializeComponent()
//        {
//            txtUsername = new TextBox();
//            txtPassword = new TextBox();
//            btnCreate = new Button();
//            SuspendLayout();
//            // 
//            // txtUsername
//            // 
//            txtUsername.Location = new Point(196, 98);
//            txtUsername.Name = "txtUsername";
//            txtUsername.PlaceholderText = "Enter Username";
//            txtUsername.Size = new Size(100, 23);
//            txtUsername.TabIndex = 0;
//            // 
//            // txtPassword
//            // 
//            txtPassword.Location = new Point(196, 151);
//            txtPassword.Name = "txtPassword";
//            txtPassword.PlaceholderText = "Enter Password";
//            txtPassword.Size = new Size(100, 23);
//            txtPassword.TabIndex = 1;
//            // 
//            // btnCreate
//            // 
//            btnCreate.Location = new Point(167, 220);
//            btnCreate.Name = "btnCreate";
//            btnCreate.Size = new Size(166, 23);
//            btnCreate.TabIndex = 2;
//            btnCreate.Text = "Create Account";
//            btnCreate.UseVisualStyleBackColor = true;
//            btnCreate.Click += btnCreate_Click;
//            // 
//            // FrmSignup
//            // 
//            AutoScaleDimensions = new SizeF(7F, 15F);
//            AutoScaleMode = AutoScaleMode.Font;
//            ClientSize = new Size(567, 444);
//            Controls.Add(btnCreate);
//            Controls.Add(txtPassword);
//            Controls.Add(txtUsername);
//            Name = "FrmSignup";
//            Text = "FrmSignup";
//            ResumeLayout(false);
//            PerformLayout();
//        }

//        #endregion

//        private TextBox txtUsername;
//        private TextBox txtPassword;
//        private Button btnCreate;
//    }
//}

namespace RBMiniHardwareSalesSystem
{
    partial class FrmSignup
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmSignup));
            header = new Panel();
            lblLogo = new Label();
            card = new Panel();
            txtUsername = new TextBox();
            txtPassword = new TextBox();
            btnCreate = new Button();
            pictureBox1 = new PictureBox();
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
            header.Size = new Size(816, 90);
            header.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblLogo.ForeColor = Color.Black;
            lblLogo.Location = new Point(126, 23);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(125, 37);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "SIGN UP";
            lblLogo.Click += lblLogo_Click;
            // 
            // card
            // 
            card.BackColor = Color.White;
            card.Controls.Add(lblLogo);
            card.Controls.Add(txtUsername);
            card.Controls.Add(txtPassword);
            card.Controls.Add(btnCreate);
            card.Location = new Point(12, 106);
            card.Name = "card";
            card.Size = new Size(394, 390);
            card.TabIndex = 1;
            // 
            // txtUsername
            // 
            txtUsername.Font = new Font("Segoe UI", 10F);
            txtUsername.Location = new Point(57, 97);
            txtUsername.Multiline = true;
            txtUsername.Name = "txtUsername";
            txtUsername.PlaceholderText = "Username";
            txtUsername.Size = new Size(274, 48);
            txtUsername.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.Font = new Font("Segoe UI", 10F);
            txtPassword.Location = new Point(57, 164);
            txtPassword.Multiline = true;
            txtPassword.Name = "txtPassword";
            txtPassword.PasswordChar = '●';
            txtPassword.PlaceholderText = "Password";
            txtPassword.Size = new Size(274, 48);
            txtPassword.TabIndex = 1;
            // 
            // btnCreate
            // 
            btnCreate.BackColor = Color.FromArgb(31, 60, 136);
            btnCreate.FlatStyle = FlatStyle.Flat;
            btnCreate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCreate.ForeColor = Color.White;
            btnCreate.Location = new Point(57, 294);
            btnCreate.Name = "btnCreate";
            btnCreate.Size = new Size(274, 51);
            btnCreate.TabIndex = 2;
            btnCreate.Text = "Create Account";
            btnCreate.UseVisualStyleBackColor = false;
            btnCreate.Click += btnCreate_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(443, 149);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(348, 302);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 2;
            pictureBox1.TabStop = false;
            // 
            // FrmSignup
            // 
            BackColor = Color.FromArgb(245, 247, 250);
            ClientSize = new Size(816, 508);
            Controls.Add(pictureBox1);
            Controls.Add(header);
            Controls.Add(card);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FrmSignup";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sign Up - RB Mini Hardware POS";
            card.ResumeLayout(false);
            card.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TextBox txtUsername;
        private System.Windows.Forms.TextBox txtPassword;
        private System.Windows.Forms.Button btnCreate;
        private Panel header;
        private Label lblLogo;
        private Panel card;
        private PictureBox pictureBox1;
    }
}
