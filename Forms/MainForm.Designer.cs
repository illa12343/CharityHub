namespace CharityHub.Forms
{
    partial class MainForm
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
            pnlMenu = new Panel();
            lblAppName = new Label();
            btnDashboard = new Button();
            btnRecipients = new Button();
            btnDonors = new Button();
            btnVolunteers = new Button();
            btnWarehouse = new Button();
            btnKits = new Button();
            btnIssuance = new Button();
            btnReports = new Button();
            btnLogout = new Button();
            pnlHeader = new Panel();
            lblUser = new Label();
            lblPageTitle = new Label();
            pnlContent = new Panel();
            pnlMenu.SuspendLayout();
            pnlHeader.SuspendLayout();
            SuspendLayout();
            //
            // pnlMenu
            //
            pnlMenu.BackColor = Color.FromArgb(30, 42, 58);
            pnlMenu.Controls.Add(btnLogout);
            pnlMenu.Controls.Add(btnReports);
            pnlMenu.Controls.Add(btnIssuance);
            pnlMenu.Controls.Add(btnKits);
            pnlMenu.Controls.Add(btnWarehouse);
            pnlMenu.Controls.Add(btnVolunteers);
            pnlMenu.Controls.Add(btnDonors);
            pnlMenu.Controls.Add(btnRecipients);
            pnlMenu.Controls.Add(btnDashboard);
            pnlMenu.Controls.Add(lblAppName);
            pnlMenu.Dock = DockStyle.Left;
            pnlMenu.Location = new Point(0, 0);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new Size(210, 720);
            pnlMenu.TabIndex = 2;
            //
            // lblAppName
            //
            lblAppName.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblAppName.ForeColor = Color.White;
            lblAppName.Location = new Point(0, 15);
            lblAppName.Name = "lblAppName";
            lblAppName.Size = new Size(210, 50);
            lblAppName.Text = "Charity Hub";
            lblAppName.TextAlign = ContentAlignment.MiddleCenter;
            //
            // btnDashboard
            //
            btnDashboard.BackColor = Color.FromArgb(30, 42, 58);
            btnDashboard.FlatAppearance.BorderSize = 0;
            btnDashboard.FlatStyle = FlatStyle.Flat;
            btnDashboard.Font = new Font("Segoe UI", 10.5F);
            btnDashboard.ForeColor = Color.White;
            btnDashboard.Location = new Point(0, 80);
            btnDashboard.Name = "btnDashboard";
            btnDashboard.Padding = new Padding(20, 0, 0, 0);
            btnDashboard.Size = new Size(210, 44);
            btnDashboard.TabIndex = 0;
            btnDashboard.Text = "Головна панель";
            btnDashboard.TextAlign = ContentAlignment.MiddleLeft;
            btnDashboard.Click += btnDashboard_Click;
            //
            // btnRecipients
            //
            btnRecipients.BackColor = Color.FromArgb(30, 42, 58);
            btnRecipients.FlatAppearance.BorderSize = 0;
            btnRecipients.FlatStyle = FlatStyle.Flat;
            btnRecipients.Font = new Font("Segoe UI", 10.5F);
            btnRecipients.ForeColor = Color.White;
            btnRecipients.Location = new Point(0, 126);
            btnRecipients.Name = "btnRecipients";
            btnRecipients.Padding = new Padding(20, 0, 0, 0);
            btnRecipients.Size = new Size(210, 44);
            btnRecipients.TabIndex = 1;
            btnRecipients.Text = "Отримувачі";
            btnRecipients.TextAlign = ContentAlignment.MiddleLeft;
            btnRecipients.Click += btnRecipients_Click;
            //
            // btnDonors
            //
            btnDonors.BackColor = Color.FromArgb(30, 42, 58);
            btnDonors.FlatAppearance.BorderSize = 0;
            btnDonors.FlatStyle = FlatStyle.Flat;
            btnDonors.Font = new Font("Segoe UI", 10.5F);
            btnDonors.ForeColor = Color.White;
            btnDonors.Location = new Point(0, 172);
            btnDonors.Name = "btnDonors";
            btnDonors.Padding = new Padding(20, 0, 0, 0);
            btnDonors.Size = new Size(210, 44);
            btnDonors.TabIndex = 2;
            btnDonors.Text = "Донори";
            btnDonors.TextAlign = ContentAlignment.MiddleLeft;
            btnDonors.Click += btnDonors_Click;
            //
            // btnVolunteers
            //
            btnVolunteers.BackColor = Color.FromArgb(30, 42, 58);
            btnVolunteers.FlatAppearance.BorderSize = 0;
            btnVolunteers.FlatStyle = FlatStyle.Flat;
            btnVolunteers.Font = new Font("Segoe UI", 10.5F);
            btnVolunteers.ForeColor = Color.White;
            btnVolunteers.Location = new Point(0, 218);
            btnVolunteers.Name = "btnVolunteers";
            btnVolunteers.Padding = new Padding(20, 0, 0, 0);
            btnVolunteers.Size = new Size(210, 44);
            btnVolunteers.TabIndex = 3;
            btnVolunteers.Text = "Волонтери та години";
            btnVolunteers.TextAlign = ContentAlignment.MiddleLeft;
            btnVolunteers.Click += btnVolunteers_Click;
            //
            // btnWarehouse
            //
            btnWarehouse.BackColor = Color.FromArgb(30, 42, 58);
            btnWarehouse.FlatAppearance.BorderSize = 0;
            btnWarehouse.FlatStyle = FlatStyle.Flat;
            btnWarehouse.Font = new Font("Segoe UI", 10.5F);
            btnWarehouse.ForeColor = Color.White;
            btnWarehouse.Location = new Point(0, 264);
            btnWarehouse.Name = "btnWarehouse";
            btnWarehouse.Padding = new Padding(20, 0, 0, 0);
            btnWarehouse.Size = new Size(210, 44);
            btnWarehouse.TabIndex = 4;
            btnWarehouse.Text = "Склад";
            btnWarehouse.TextAlign = ContentAlignment.MiddleLeft;
            btnWarehouse.Click += btnWarehouse_Click;
            //
            // btnKits
            //
            btnKits.BackColor = Color.FromArgb(30, 42, 58);
            btnKits.FlatAppearance.BorderSize = 0;
            btnKits.FlatStyle = FlatStyle.Flat;
            btnKits.Font = new Font("Segoe UI", 10.5F);
            btnKits.ForeColor = Color.White;
            btnKits.Location = new Point(0, 310);
            btnKits.Name = "btnKits";
            btnKits.Padding = new Padding(20, 0, 0, 0);
            btnKits.Size = new Size(210, 44);
            btnKits.TabIndex = 5;
            btnKits.Text = "Набори";
            btnKits.TextAlign = ContentAlignment.MiddleLeft;
            btnKits.Click += btnKits_Click;
            //
            // btnIssuance
            //
            btnIssuance.BackColor = Color.FromArgb(30, 42, 58);
            btnIssuance.FlatAppearance.BorderSize = 0;
            btnIssuance.FlatStyle = FlatStyle.Flat;
            btnIssuance.Font = new Font("Segoe UI", 10.5F);
            btnIssuance.ForeColor = Color.White;
            btnIssuance.Location = new Point(0, 356);
            btnIssuance.Name = "btnIssuance";
            btnIssuance.Padding = new Padding(20, 0, 0, 0);
            btnIssuance.Size = new Size(210, 44);
            btnIssuance.TabIndex = 6;
            btnIssuance.Text = "Видача допомоги";
            btnIssuance.TextAlign = ContentAlignment.MiddleLeft;
            btnIssuance.Click += btnIssuance_Click;
            //
            // btnReports
            //
            btnReports.BackColor = Color.FromArgb(30, 42, 58);
            btnReports.FlatAppearance.BorderSize = 0;
            btnReports.FlatStyle = FlatStyle.Flat;
            btnReports.Font = new Font("Segoe UI", 10.5F);
            btnReports.ForeColor = Color.White;
            btnReports.Location = new Point(0, 402);
            btnReports.Name = "btnReports";
            btnReports.Padding = new Padding(20, 0, 0, 0);
            btnReports.Size = new Size(210, 44);
            btnReports.TabIndex = 7;
            btnReports.Text = "Звіти Excel";
            btnReports.TextAlign = ContentAlignment.MiddleLeft;
            btnReports.Click += btnReports_Click;
            //
            // btnLogout
            //
            btnLogout.BackColor = Color.FromArgb(44, 62, 80);
            btnLogout.Dock = DockStyle.Bottom;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.ForeColor = Color.White;
            btnLogout.Location = new Point(0, 676);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(210, 44);
            btnLogout.TabIndex = 9;
            btnLogout.Text = "Вийти з облікового запису";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            //
            // pnlHeader
            //
            pnlHeader.BackColor = Color.White;
            pnlHeader.Controls.Add(lblUser);
            pnlHeader.Controls.Add(lblPageTitle);
            pnlHeader.Dock = DockStyle.Top;
            pnlHeader.Location = new Point(210, 0);
            pnlHeader.Name = "pnlHeader";
            pnlHeader.Size = new Size(1070, 54);
            pnlHeader.TabIndex = 1;
            //
            // lblPageTitle
            //
            lblPageTitle.AutoSize = true;
            lblPageTitle.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            lblPageTitle.ForeColor = Color.FromArgb(30, 42, 58);
            lblPageTitle.Location = new Point(16, 12);
            lblPageTitle.Name = "lblPageTitle";
            lblPageTitle.Text = "Головна панель";
            //
            // lblUser
            //
            lblUser.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUser.Location = new Point(650, 17);
            lblUser.Name = "lblUser";
            lblUser.Size = new Size(400, 22);
            lblUser.Text = "Користувач";
            lblUser.TextAlign = ContentAlignment.MiddleRight;
            //
            // pnlContent
            //
            pnlContent.BackColor = Color.FromArgb(244, 246, 248);
            pnlContent.Dock = DockStyle.Fill;
            pnlContent.Location = new Point(210, 54);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(1070, 666);
            pnlContent.TabIndex = 0;
            //
            // MainForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(pnlContent);
            Controls.Add(pnlHeader);
            Controls.Add(pnlMenu);
            MinimumSize = new Size(1200, 720);
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Charity Hub — CRM благодійного фонду (v2.1)";
            WindowState = FormWindowState.Maximized;
            Load += MainForm_Load;
            pnlMenu.ResumeLayout(false);
            pnlHeader.ResumeLayout(false);
            pnlHeader.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlMenu;
        private Label lblAppName;
        private Button btnDashboard;
        private Button btnRecipients;
        private Button btnDonors;
        private Button btnVolunteers;
        private Button btnWarehouse;
        private Button btnKits;
        private Button btnIssuance;
        private Button btnReports;
        private Button btnLogout;
        private Panel pnlHeader;
        private Label lblPageTitle;
        private Label lblUser;
        private Panel pnlContent;
    }
}
