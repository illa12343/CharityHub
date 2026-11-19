namespace CharityHub.Forms
{
    partial class DonorsForm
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
            dgvDonors = new DataGridView();
            grpHistory = new GroupBox();
            dgvHistory = new DataGridView();
            grpEdit = new GroupBox();
            lblName = new Label();
            txtName = new TextBox();
            lblType = new Label();
            cmbType = new ComboBox();
            lblContact = new Label();
            txtContact = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnNew = new Button();
            btnSave = new Button();
            btnDelete = new Button();
            pnlTop = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            btnSearch = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDonors).BeginInit();
            grpHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            grpEdit.SuspendLayout();
            pnlTop.SuspendLayout();
            SuspendLayout();
            //
            // dgvDonors
            //
            dgvDonors.Dock = DockStyle.Fill;
            dgvDonors.Name = "dgvDonors";
            dgvDonors.TabIndex = 0;
            dgvDonors.SelectionChanged += dgvDonors_SelectionChanged;
            //
            // grpHistory
            //
            grpHistory.BackColor = Color.White;
            grpHistory.Dock = DockStyle.Bottom;
            grpHistory.Name = "grpHistory";
            grpHistory.Padding = new Padding(8);
            grpHistory.Size = new Size(670, 200);
            grpHistory.TabIndex = 1;
            grpHistory.TabStop = false;
            grpHistory.Text = "Історія переданих вантажів";
            grpHistory.Controls.Add(dgvHistory);
            //
            // dgvHistory
            //
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.TabIndex = 0;
            //
            // grpEdit
            //
            grpEdit.BackColor = Color.White;
            grpEdit.Dock = DockStyle.Right;
            grpEdit.Name = "grpEdit";
            grpEdit.Padding = new Padding(8);
            grpEdit.Size = new Size(350, 600);
            grpEdit.TabIndex = 2;
            grpEdit.TabStop = false;
            grpEdit.Text = "Картка донора";
            grpEdit.Controls.Add(lblName);
            grpEdit.Controls.Add(txtName);
            grpEdit.Controls.Add(lblType);
            grpEdit.Controls.Add(cmbType);
            grpEdit.Controls.Add(lblContact);
            grpEdit.Controls.Add(txtContact);
            grpEdit.Controls.Add(lblPhone);
            grpEdit.Controls.Add(txtPhone);
            grpEdit.Controls.Add(lblEmail);
            grpEdit.Controls.Add(txtEmail);
            grpEdit.Controls.Add(lblAddress);
            grpEdit.Controls.Add(txtAddress);
            grpEdit.Controls.Add(lblNotes);
            grpEdit.Controls.Add(txtNotes);
            grpEdit.Controls.Add(btnNew);
            grpEdit.Controls.Add(btnSave);
            grpEdit.Controls.Add(btnDelete);
            //
            // lblName
            //
            lblName.AutoSize = true;
            lblName.Location = new Point(15, 25);
            lblName.Name = "lblName";
            lblName.Text = "Назва організації / ПІБ *";
            //
            // txtName
            //
            txtName.Location = new Point(15, 45);
            txtName.Name = "txtName";
            txtName.Size = new Size(300, 25);
            txtName.TabIndex = 0;
            //
            // lblType
            //
            lblType.AutoSize = true;
            lblType.Location = new Point(15, 75);
            lblType.Name = "lblType";
            lblType.Text = "Тип донора *";
            //
            // cmbType
            //
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Items.AddRange(new object[] { "Фізична особа", "Юридична особа", "Благодійний фонд", "Міжнародна організація", "Релігійна організація" });
            cmbType.Location = new Point(15, 95);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(300, 25);
            cmbType.TabIndex = 1;
            //
            // lblContact
            //
            lblContact.AutoSize = true;
            lblContact.Location = new Point(15, 125);
            lblContact.Name = "lblContact";
            lblContact.Text = "Контактна особа";
            //
            // txtContact
            //
            txtContact.Location = new Point(15, 145);
            txtContact.Name = "txtContact";
            txtContact.Size = new Size(300, 25);
            txtContact.TabIndex = 2;
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(15, 175);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Телефон";
            //
            // txtPhone
            //
            txtPhone.Location = new Point(15, 195);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(145, 25);
            txtPhone.TabIndex = 3;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Location = new Point(170, 175);
            lblEmail.Name = "lblEmail";
            lblEmail.Text = "Email";
            //
            // txtEmail
            //
            txtEmail.Location = new Point(170, 195);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(145, 25);
            txtEmail.TabIndex = 4;
            //
            // lblAddress
            //
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(15, 225);
            lblAddress.Name = "lblAddress";
            lblAddress.Text = "Адреса";
            //
            // txtAddress
            //
            txtAddress.Location = new Point(15, 245);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(300, 25);
            txtAddress.TabIndex = 5;
            //
            // lblNotes
            //
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(15, 275);
            lblNotes.Name = "lblNotes";
            lblNotes.Text = "Примітки";
            //
            // txtNotes
            //
            txtNotes.Location = new Point(15, 295);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(300, 60);
            txtNotes.TabIndex = 6;
            //
            // btnNew
            //
            btnNew.BackColor = Color.White;
            btnNew.FlatStyle = FlatStyle.Flat;
            btnNew.Location = new Point(15, 370);
            btnNew.Name = "btnNew";
            btnNew.Size = new Size(95, 34);
            btnNew.TabIndex = 7;
            btnNew.Text = "Новий";
            btnNew.UseVisualStyleBackColor = false;
            btnNew.Click += btnNew_Click;
            //
            // btnSave
            //
            btnSave.BackColor = Color.FromArgb(22, 160, 133);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(115, 370);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(100, 34);
            btnSave.TabIndex = 8;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            //
            // btnDelete
            //
            btnDelete.BackColor = Color.FromArgb(192, 57, 43);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(220, 370);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(95, 34);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            //
            // pnlTop
            //
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1040, 44);
            pnlTop.TabIndex = 3;
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(btnSearch);
            //
            // lblSearch
            //
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(0, 10);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Пошук:";
            //
            // txtSearch
            //
            txtSearch.Location = new Point(55, 6);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(260, 25);
            txtSearch.TabIndex = 0;
            //
            // btnSearch
            //
            btnSearch.BackColor = Color.FromArgb(22, 160, 133);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(325, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 32);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "Знайти";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            //
            // DonorsForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            ClientSize = new Size(1060, 660);
            FormBorderStyle = FormBorderStyle.None;
            Name = "DonorsForm";
            Padding = new Padding(10);
            Text = "Донори";
            Controls.Add(dgvDonors);
            Controls.Add(grpHistory);
            Controls.Add(grpEdit);
            Controls.Add(pnlTop);
            Load += DonorsForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            grpEdit.ResumeLayout(false);
            grpEdit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            grpHistory.ResumeLayout(false);
            grpHistory.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDonors).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDonors;
        private GroupBox grpHistory;
        private DataGridView dgvHistory;
        private GroupBox grpEdit;
        private Label lblName;
        private TextBox txtName;
        private Label lblType;
        private ComboBox cmbType;
        private Label lblContact;
        private TextBox txtContact;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblAddress;
        private TextBox txtAddress;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnNew;
        private Button btnSave;
        private Button btnDelete;
        private Panel pnlTop;
        private Label lblSearch;
        private TextBox txtSearch;
        private Button btnSearch;
    }
}
