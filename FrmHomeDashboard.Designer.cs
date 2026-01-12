


namespace RBMiniHardwareSalesSystem
{
    partial class FrmHomeDashboard
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panelMenu;
        private Panel panelLogo;
        private Panel panelIndicator;
        private Panel panelContent;
        private Button btnItems;
        private Button btnInventory;
        private Button btnTransactions;
        private Button btnFastAndSlow;
        private Button btnLogout;
        private PictureBox picLogo;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmHomeDashboard));
            panelMenu = new Panel();
            btnFastAndSlow = new Button();
            btnTransactions = new Button();
            btnInventory = new Button();
            btnItems = new Button();
            panelIndicator = new Panel();
            panelLogo = new Panel();
            picLogo = new PictureBox();
            btnLogout = new Button();
            panelContent = new Panel();
            panelMenu.SuspendLayout();
            panelLogo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picLogo).BeginInit();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.FromArgb(44, 62, 80);
            panelMenu.Controls.Add(btnFastAndSlow);
            panelMenu.Controls.Add(btnTransactions);
            panelMenu.Controls.Add(btnInventory);
            panelMenu.Controls.Add(btnItems);
            panelMenu.Controls.Add(panelIndicator);
            panelMenu.Controls.Add(panelLogo);
            panelMenu.Controls.Add(btnLogout);
            panelMenu.Dock = DockStyle.Left;
            panelMenu.Location = new Point(0, 0);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(260, 700);
            panelMenu.TabIndex = 1;
            // 
            // btnFastAndSlow
            // 
            btnFastAndSlow.Dock = DockStyle.Top;
            btnFastAndSlow.FlatAppearance.BorderSize = 0;
            btnFastAndSlow.FlatStyle = FlatStyle.Flat;
            btnFastAndSlow.ForeColor = Color.White;
            btnFastAndSlow.Location = new Point(0, 300);
            btnFastAndSlow.Name = "btnFastAndSlow";
            btnFastAndSlow.Size = new Size(260, 50);
            btnFastAndSlow.TabIndex = 0;
            btnFastAndSlow.Text = "Fast & Slow Products";
            btnFastAndSlow.Click += btnFastAndSlow_Click;
            // 
            // btnTransactions
            // 
            btnTransactions.Dock = DockStyle.Top;
            btnTransactions.FlatAppearance.BorderSize = 0;
            btnTransactions.FlatStyle = FlatStyle.Flat;
            btnTransactions.ForeColor = Color.White;
            btnTransactions.Location = new Point(0, 250);
            btnTransactions.Name = "btnTransactions";
            btnTransactions.Size = new Size(260, 50);
            btnTransactions.TabIndex = 1;
            btnTransactions.Text = "Transactions";
            btnTransactions.Click += btnTransactions_Click;
            // 
            // btnInventory
            // 
            btnInventory.Dock = DockStyle.Top;
            btnInventory.FlatAppearance.BorderSize = 0;
            btnInventory.FlatStyle = FlatStyle.Flat;
            btnInventory.ForeColor = Color.White;
            btnInventory.Location = new Point(0, 200);
            btnInventory.Name = "btnInventory";
            btnInventory.Size = new Size(260, 50);
            btnInventory.TabIndex = 2;
            btnInventory.Text = "Acquired Inventory";
            btnInventory.Click += btnInventory_Click;
            // 
            // btnItems
            // 
            btnItems.Dock = DockStyle.Top;
            btnItems.FlatAppearance.BorderSize = 0;
            btnItems.FlatStyle = FlatStyle.Flat;
            btnItems.ForeColor = Color.White;
            btnItems.Location = new Point(0, 150);
            btnItems.Name = "btnItems";
            btnItems.Size = new Size(260, 50);
            btnItems.TabIndex = 3;
            btnItems.Text = "Items Dashboard";
            btnItems.Click += btnItems_Click;
            // 
            // panelIndicator
            // 
            panelIndicator.BackColor = Color.FromArgb(241, 196, 15);
            panelIndicator.Location = new Point(0, 0);
            panelIndicator.Name = "panelIndicator";
            panelIndicator.Size = new Size(5, 100);
            panelIndicator.TabIndex = 4;
            panelIndicator.Visible = false;
            // 
            // panelLogo
            // 
            panelLogo.BackColor = Color.FromArgb(39, 55, 70);
            panelLogo.Controls.Add(picLogo);
            panelLogo.Dock = DockStyle.Top;
            panelLogo.Location = new Point(0, 0);
            panelLogo.Name = "panelLogo";
            panelLogo.Size = new Size(260, 150);
            panelLogo.TabIndex = 5;
            // 
            // picLogo
            // 
            picLogo.Dock = DockStyle.Fill;
            picLogo.Image = (Image)resources.GetObject("picLogo.Image");
            picLogo.Location = new Point(0, 0);
            picLogo.Name = "picLogo";
            picLogo.Size = new Size(260, 150);
            picLogo.SizeMode = PictureBoxSizeMode.Zoom;
            picLogo.TabIndex = 0;
            picLogo.TabStop = false;
            picLogo.Click += picLogo_Click;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(192, 57, 43);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 655);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(260, 45);
            btnLogout.TabIndex = 6;
            btnLogout.Text = "Logout";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // panelContent
            // 
            panelContent.BackColor = Color.White;
            panelContent.Dock = DockStyle.Fill;
            panelContent.Location = new Point(260, 0);
            panelContent.Name = "panelContent";
            panelContent.Size = new Size(940, 700);
            panelContent.TabIndex = 0;
            // 
            // FrmHomeDashboard
            // 
            ClientSize = new Size(1200, 700);
            Controls.Add(panelContent);
            Controls.Add(panelMenu);
            Name = "FrmHomeDashboard";
            Text = "RB Mini Hardware - Dashboard";
            WindowState = FormWindowState.Maximized;
            panelMenu.ResumeLayout(false);
            panelLogo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)picLogo).EndInit();
            ResumeLayout(false);
        }
    }
}
