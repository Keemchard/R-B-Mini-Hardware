//namespace RBMiniHardwareSalesSystem
//{
//    partial class FrmFastSlowMoving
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
//            this.components = new System.ComponentModel.Container();
//            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
//            this.ClientSize = new System.Drawing.Size(800, 450);
//            this.Text = "FrmFastSlowMoving";
//        }

//        #endregion
//    }
//}

using System.Windows.Forms;
using System.Xml.Linq;

namespace RBMiniHardwareSalesSystem
{
    partial class FrmFastSlowMoving
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            dgvFastSlow = new DataGridView();
            this.btnMonthly = new Button();
            this.btnQuarterly = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvFastSlow).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.Location = new Point(20, 10);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(600, 35);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "FAST / SLOW MOVING PRODUCTS";
            // 
            // dgvFastSlow
            // 
            dgvFastSlow.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFastSlow.ColumnHeadersHeight = 29;
            dgvFastSlow.Location = new Point(24, 80);
            dgvFastSlow.Name = "dgvFastSlow";
            dgvFastSlow.ReadOnly = true;
            dgvFastSlow.RowHeadersWidth = 51;
            dgvFastSlow.Size = new Size(800, 400);
            dgvFastSlow.TabIndex = 1;
            // 
            // btnMonthly
            // 
            this.btnMonthly.Location = new Point(844, 80);
            this.btnMonthly.Name = "btnMonthly";
            this.btnMonthly.Size = new Size(128, 43);
            this.btnMonthly.TabIndex = 2;
            this.btnMonthly.Text = "Monthly";
            this.btnMonthly.Click += this.btnMonthly_Click;
            // 
            // btnQuarterly
            // 
            this.btnQuarterly.Location = new Point(844, 129);
            this.btnQuarterly.Name = "btnQuarterly";
            this.btnQuarterly.Size = new Size(128, 38);
            this.btnQuarterly.TabIndex = 3;
            this.btnQuarterly.Text = "Quarterly";
            this.btnQuarterly.Click += this.btnQuarterly_Click;
            // 
            // FrmFastSlowMoving
            // 
            ClientSize = new Size(991, 520);
            Controls.Add(lblTitle);
            Controls.Add(dgvFastSlow);
            Controls.Add(this.btnMonthly);
            Controls.Add(this.btnQuarterly);
            Name = "FrmFastSlowMoving";
            Text = "Fast / Slow Moving Products";
            Load += FrmFastSlowMoving_Load;
            ((System.ComponentModel.ISupportInitialize)dgvFastSlow).EndInit();
            ResumeLayout(false);
        }

        private Label lblTitle;
        private DataGridView dgvFastSlow;
        private Button btnMonthly;
        private Button btnQuarterly;
    }
}
