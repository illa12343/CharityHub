namespace CharityHub.Forms
{
    partial class RecipientsForm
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
            dgvRecipients = new DataGridView();
            pnlBottom = new Panel();
            btnAdd = new Button();
            btnEdit = new Button();
            btnDocuments = new Button();
            btnDelete = new Button();
            pnlTop = new Panel();
            lblSearch = new Label();
            txtSearch = new TextBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            btnSearch = new Button();
            btnReset = new Button();
            chkIdp = new CheckBox();
            chkUnder3 = new CheckBox();
            chkNoAid = new CheckBox();
            lblCount = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvRecipients).BeginInit();
            pnlBottom.SuspendLayout();
            pnlTop.SuspendLayout();
            SuspendLayout();
            //
            // dgvRecipients
            //
            dgvRecipients.Dock = DockStyle.Fill;
            dgvRecipients.Name = "dgvRecipients";
            dgvRecipients.TabIndex = 0;
            dgvRecipients.CellDoubleClick += dgvRecipients_CellDoubleClick;
            //
            // pnlBottom
            //
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1040, 52);
            pnlBottom.TabIndex = 1;
            pnlBottom.Controls.Add(btnAdd);
            pnlBottom.Controls.Add(btnEdit);
            pnlBottom.Controls.Add(btnDocuments);
            pnlBottom.Controls.Add(btnDelete);
            //
            // btnAdd
            //
            btnAdd.BackColor = Color.FromArgb(22, 160, 133);
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(0, 8);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(140, 36);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ Додати";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += btnAdd_Click;
            //
            // btnEdit
            //
            btnEdit.BackColor = Color.FromArgb(52, 73, 94);
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(150, 8);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(140, 36);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "Редагувати";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += btnEdit_Click;
            //
            // btnDocuments
            //
            btnDocuments.BackColor = Color.FromArgb(52, 73, 94);
            btnDocuments.FlatStyle = FlatStyle.Flat;
            btnDocuments.ForeColor = Color.White;
            btnDocuments.Location = new Point(300, 8);
            btnDocuments.Name = "btnDocuments";
            btnDocuments.Size = new Size(180, 36);
            btnDocuments.TabIndex = 2;
            btnDocuments.Text = "Документи та фото";
            btnDocuments.UseVisualStyleBackColor = false;
            btnDocuments.Click += btnDocuments_Click;
            //
            // btnDelete
            //
            btnDelete.BackColor = Color.FromArgb(192, 57, 43);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(900, 8);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(140, 36);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnDelete.Click += btnDelete_Click;
            //
            // pnlTop
            //
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1040, 82);
            pnlTop.TabIndex = 2;
            pnlTop.Controls.Add(lblSearch);
            pnlTop.Controls.Add(txtSearch);
            pnlTop.Controls.Add(lblCategory);
            pnlTop.Controls.Add(cmbCategory);
            pnlTop.Controls.Add(btnSearch);
            pnlTop.Controls.Add(btnReset);
            pnlTop.Controls.Add(chkIdp);
            pnlTop.Controls.Add(chkUnder3);
            pnlTop.Controls.Add(chkNoAid);
            pnlTop.Controls.Add(lblCount);
            //
            // lblSearch
            //
            lblSearch.AutoSize = true;
            lblSearch.Location = new Point(0, 10);
            lblSearch.Name = "lblSearch";
            lblSearch.Text = "Пошук (ПІБ, ІПН, документ):";
            //
            // txtSearch
            //
            txtSearch.Location = new Point(190, 6);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(250, 25);
            txtSearch.TabIndex = 0;
            //
            // lblCategory
            //
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(455, 10);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Категорія:";
            //
            // cmbCategory
            //
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[] { "Усі категорії", "Багатодітна сім'я", "Особа з інвалідністю", "Пенсіонер", "Одинокий батько / мати", "Малозабезпечена сім'я", "Постраждалі від бойових дій", "Інше" });
            cmbCategory.Location = new Point(530, 6);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(230, 25);
            cmbCategory.TabIndex = 1;
            //
            // btnSearch
            //
            btnSearch.BackColor = Color.FromArgb(22, 160, 133);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(775, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 32);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "Знайти";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            //
            // btnReset
            //
            btnReset.BackColor = Color.White;
            btnReset.FlatStyle = FlatStyle.Flat;
            btnReset.Location = new Point(895, 3);
            btnReset.Name = "btnReset";
            btnReset.Size = new Size(110, 32);
            btnReset.TabIndex = 3;
            btnReset.Text = "Скинути";
            btnReset.UseVisualStyleBackColor = false;
            btnReset.Click += btnReset_Click;
            //
            // chkIdp
            //
            chkIdp.AutoSize = true;
            chkIdp.Location = new Point(0, 48);
            chkIdp.Name = "chkIdp";
            chkIdp.TabIndex = 4;
            chkIdp.Text = "Лише ВПО";
            chkIdp.UseVisualStyleBackColor = true;
            //
            // chkUnder3
            //
            chkUnder3.AutoSize = true;
            chkUnder3.Location = new Point(110, 48);
            chkUnder3.Name = "chkUnder3";
            chkUnder3.TabIndex = 5;
            chkUnder3.Text = "Є діти до 3 років";
            chkUnder3.UseVisualStyleBackColor = true;
            //
            // chkNoAid
            //
            chkNoAid.AutoSize = true;
            chkNoAid.Location = new Point(270, 48);
            chkNoAid.Name = "chkNoAid";
            chkNoAid.TabIndex = 6;
            chkNoAid.Text = "Не отримували допомогу цього місяця";
            chkNoAid.UseVisualStyleBackColor = true;
            //
            // lblCount
            //
            lblCount.AutoSize = true;
            lblCount.Location = new Point(560, 49);
            lblCount.Name = "lblCount";
            lblCount.Text = "Знайдено: 0";
            lblCount.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold);
            //
            // RecipientsForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            ClientSize = new Size(1060, 660);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RecipientsForm";
            Padding = new Padding(10);
            Text = "Отримувачі";
            Controls.Add(dgvRecipients);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            Load += RecipientsForm_Load;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlBottom.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvRecipients).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvRecipients;
        private Panel pnlBottom;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnDocuments;
        private Button btnDelete;
        private Panel pnlTop;
        private Label lblSearch;
        private TextBox txtSearch;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Button btnSearch;
        private Button btnReset;
        private CheckBox chkIdp;
        private CheckBox chkUnder3;
        private CheckBox chkNoAid;
        private Label lblCount;
    }
}
