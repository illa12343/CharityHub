namespace CharityHub.Forms
{
    partial class DashboardForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            grpRecent = new GroupBox();
            dgvRecent = new DataGridView();
            grpLowStock = new GroupBox();
            dgvLowStock = new DataGridView();
            pnlCards = new Panel();
            lblRecipients = new Label();
            lblVolunteers = new Label();
            lblDonors = new Label();
            lblProducts = new Label();
            lblIssued = new Label();
            lblProjects = new Label();
            grpRecent.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).BeginInit();
            grpLowStock.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLowStock).BeginInit();
            pnlCards.SuspendLayout();
            SuspendLayout();
            //
            // grpRecent
            //
            grpRecent.BackColor = Color.White;
            grpRecent.Dock = DockStyle.Fill;
            grpRecent.Name = "grpRecent";
            grpRecent.Padding = new Padding(8);
            grpRecent.TabIndex = 0;
            grpRecent.TabStop = false;
            grpRecent.Text = "Останні видачі допомоги";
            grpRecent.Controls.Add(dgvRecent);
            //
            // dgvRecent
            //
            dgvRecent.Dock = DockStyle.Fill;
            dgvRecent.Name = "dgvRecent";
            dgvRecent.TabIndex = 0;
            //
            // grpLowStock
            //
            grpLowStock.BackColor = Color.White;
            grpLowStock.Dock = DockStyle.Right;
            grpLowStock.Name = "grpLowStock";
            grpLowStock.Padding = new Padding(8);
            grpLowStock.ForeColor = Color.FromArgb(192, 57, 43);
            grpLowStock.Size = new Size(430, 500);
            grpLowStock.TabIndex = 1;
            grpLowStock.TabStop = false;
            grpLowStock.Text = "Попередження: низькі залишки на складі";
            grpLowStock.Controls.Add(dgvLowStock);
            //
            // dgvLowStock
            //
            dgvLowStock.Dock = DockStyle.Fill;
            dgvLowStock.Name = "dgvLowStock";
            dgvLowStock.TabIndex = 0;
            //
            // pnlCards
            //
            pnlCards.Dock = DockStyle.Top;
            pnlCards.Name = "pnlCards";
            pnlCards.Size = new Size(1040, 112);
            pnlCards.TabIndex = 2;
            pnlCards.Controls.Add(lblRecipients);
            pnlCards.Controls.Add(lblVolunteers);
            pnlCards.Controls.Add(lblDonors);
            pnlCards.Controls.Add(lblProducts);
            pnlCards.Controls.Add(lblIssued);
            pnlCards.Controls.Add(lblProjects);
            //
            // lblRecipients
            //
            lblRecipients.Location = new Point(0, 6);
            lblRecipients.Name = "lblRecipients";
            lblRecipients.Size = new Size(162, 92);
            lblRecipients.Text = "Отримувачі\n0";
            lblRecipients.BackColor = Color.White;
            lblRecipients.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRecipients.ForeColor = Color.FromArgb(30, 42, 58);
            lblRecipients.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblVolunteers
            //
            lblVolunteers.Location = new Point(172, 6);
            lblVolunteers.Name = "lblVolunteers";
            lblVolunteers.Size = new Size(162, 92);
            lblVolunteers.Text = "Волонтери\n0";
            lblVolunteers.BackColor = Color.White;
            lblVolunteers.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblVolunteers.ForeColor = Color.FromArgb(30, 42, 58);
            lblVolunteers.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblDonors
            //
            lblDonors.Location = new Point(344, 6);
            lblDonors.Name = "lblDonors";
            lblDonors.Size = new Size(162, 92);
            lblDonors.Text = "Донори\n0";
            lblDonors.BackColor = Color.White;
            lblDonors.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblDonors.ForeColor = Color.FromArgb(30, 42, 58);
            lblDonors.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblProducts
            //
            lblProducts.Location = new Point(516, 6);
            lblProducts.Name = "lblProducts";
            lblProducts.Size = new Size(162, 92);
            lblProducts.Text = "Товари на складі\n0";
            lblProducts.BackColor = Color.White;
            lblProducts.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProducts.ForeColor = Color.FromArgb(30, 42, 58);
            lblProducts.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblIssued
            //
            lblIssued.Location = new Point(688, 6);
            lblIssued.Name = "lblIssued";
            lblIssued.Size = new Size(162, 92);
            lblIssued.Text = "Видано за місяць\n0";
            lblIssued.BackColor = Color.White;
            lblIssued.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblIssued.ForeColor = Color.FromArgb(30, 42, 58);
            lblIssued.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblProjects
            //
            lblProjects.Location = new Point(860, 6);
            lblProjects.Name = "lblProjects";
            lblProjects.Size = new Size(162, 92);
            lblProjects.Text = "Активні проєкти\n0";
            lblProjects.BackColor = Color.White;
            lblProjects.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblProjects.ForeColor = Color.FromArgb(30, 42, 58);
            lblProjects.TextAlign = ContentAlignment.MiddleCenter;
            //
            // DashboardForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            ClientSize = new Size(1060, 660);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DashboardForm";
            Padding = new Padding(10);
            Text = "Головна панель";
            Controls.Add(grpRecent);
            Controls.Add(grpLowStock);
            Controls.Add(pnlCards);
            Load += DashboardForm_Load;
            pnlCards.ResumeLayout(false);
            pnlCards.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvLowStock).EndInit();
            grpLowStock.ResumeLayout(false);
            grpLowStock.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecent).EndInit();
            grpRecent.ResumeLayout(false);
            grpRecent.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpRecent;
        private DataGridView dgvRecent;
        private GroupBox grpLowStock;
        private DataGridView dgvLowStock;
        private Panel pnlCards;
        private Label lblRecipients;
        private Label lblVolunteers;
        private Label lblDonors;
        private Label lblProducts;
        private Label lblIssued;
        private Label lblProjects;
    }
}
