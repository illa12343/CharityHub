namespace CharityHub.Forms
{
    partial class RecipientEditForm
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
            lblLastName = new Label();
            txtLastName = new TextBox();
            lblFirstName = new Label();
            txtFirstName = new TextBox();
            lblMiddleName = new Label();
            txtMiddleName = new TextBox();
            lblBirthDate = new Label();
            dtpBirthDate = new DateTimePicker();
            lblIpn = new Label();
            txtIpn = new TextBox();
            lblDocType = new Label();
            cmbDocType = new ComboBox();
            lblDocNumber = new Label();
            txtDocNumber = new TextBox();
            lblPhone = new Label();
            txtPhone = new TextBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
            grpSocial = new GroupBox();
            chkIdp = new CheckBox();
            lblChildren = new Label();
            nudChildren = new NumericUpDown();
            chkUnder3 = new CheckBox();
            lblCategory = new Label();
            cmbCategory = new ComboBox();
            lblRegDate = new Label();
            dtpRegDate = new DateTimePicker();
            lblNotes = new Label();
            txtNotes = new TextBox();
            btnSave = new Button();
            btnCancel = new Button();
            grpSocial.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudChildren).BeginInit();
            SuspendLayout();
            //
            // lblLastName
            //
            lblLastName.AutoSize = true;
            lblLastName.Location = new Point(20, 23);
            lblLastName.Name = "lblLastName";
            lblLastName.Text = "Прізвище *";
            //
            // txtLastName
            //
            txtLastName.Location = new Point(190, 20);
            txtLastName.Name = "txtLastName";
            txtLastName.Size = new Size(340, 25);
            txtLastName.TabIndex = 0;
            //
            // lblFirstName
            //
            lblFirstName.AutoSize = true;
            lblFirstName.Location = new Point(20, 59);
            lblFirstName.Name = "lblFirstName";
            lblFirstName.Text = "Ім'я *";
            //
            // txtFirstName
            //
            txtFirstName.Location = new Point(190, 56);
            txtFirstName.Name = "txtFirstName";
            txtFirstName.Size = new Size(340, 25);
            txtFirstName.TabIndex = 1;
            //
            // lblMiddleName
            //
            lblMiddleName.AutoSize = true;
            lblMiddleName.Location = new Point(20, 95);
            lblMiddleName.Name = "lblMiddleName";
            lblMiddleName.Text = "По батькові";
            //
            // txtMiddleName
            //
            txtMiddleName.Location = new Point(190, 92);
            txtMiddleName.Name = "txtMiddleName";
            txtMiddleName.Size = new Size(340, 25);
            txtMiddleName.TabIndex = 2;
            //
            // lblBirthDate
            //
            lblBirthDate.AutoSize = true;
            lblBirthDate.Location = new Point(20, 131);
            lblBirthDate.Name = "lblBirthDate";
            lblBirthDate.Text = "Дата народження *";
            //
            // dtpBirthDate
            //
            dtpBirthDate.Format = DateTimePickerFormat.Short;
            dtpBirthDate.Location = new Point(190, 128);
            dtpBirthDate.Name = "dtpBirthDate";
            dtpBirthDate.Size = new Size(160, 25);
            dtpBirthDate.TabIndex = 3;
            //
            // lblIpn
            //
            lblIpn.AutoSize = true;
            lblIpn.Location = new Point(20, 167);
            lblIpn.Name = "lblIpn";
            lblIpn.Text = "ІПН (10 цифр)";
            //
            // txtIpn
            //
            txtIpn.Location = new Point(190, 164);
            txtIpn.Name = "txtIpn";
            txtIpn.Size = new Size(160, 25);
            txtIpn.TabIndex = 4;
            txtIpn.MaxLength = 10;
            //
            // lblDocType
            //
            lblDocType.AutoSize = true;
            lblDocType.Location = new Point(20, 203);
            lblDocType.Name = "lblDocType";
            lblDocType.Text = "Тип документа *";
            //
            // cmbDocType
            //
            cmbDocType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDocType.Items.AddRange(new object[] { "Паспорт (книжечка)", "ID-картка", "Свідоцтво про народження", "Довідка ВПО", "Інше" });
            cmbDocType.Location = new Point(190, 200);
            cmbDocType.Name = "cmbDocType";
            cmbDocType.Size = new Size(340, 25);
            cmbDocType.TabIndex = 5;
            //
            // lblDocNumber
            //
            lblDocNumber.AutoSize = true;
            lblDocNumber.Location = new Point(20, 239);
            lblDocNumber.Name = "lblDocNumber";
            lblDocNumber.Text = "Номер документа *";
            //
            // txtDocNumber
            //
            txtDocNumber.Location = new Point(190, 236);
            txtDocNumber.Name = "txtDocNumber";
            txtDocNumber.Size = new Size(340, 25);
            txtDocNumber.TabIndex = 6;
            //
            // lblPhone
            //
            lblPhone.AutoSize = true;
            lblPhone.Location = new Point(20, 275);
            lblPhone.Name = "lblPhone";
            lblPhone.Text = "Телефон";
            //
            // txtPhone
            //
            txtPhone.Location = new Point(190, 272);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(340, 25);
            txtPhone.TabIndex = 7;
            //
            // lblAddress
            //
            lblAddress.AutoSize = true;
            lblAddress.Location = new Point(20, 311);
            lblAddress.Name = "lblAddress";
            lblAddress.Text = "Адреса";
            //
            // txtAddress
            //
            txtAddress.Location = new Point(190, 308);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(340, 25);
            txtAddress.TabIndex = 8;
            //
            // grpSocial
            //
            grpSocial.BackColor = Color.White;
            grpSocial.Location = new Point(20, 345);
            grpSocial.Name = "grpSocial";
            grpSocial.Padding = new Padding(8);
            grpSocial.Size = new Size(510, 165);
            grpSocial.TabIndex = 9;
            grpSocial.TabStop = false;
            grpSocial.Text = "Соціальний статус";
            grpSocial.Controls.Add(chkIdp);
            grpSocial.Controls.Add(lblChildren);
            grpSocial.Controls.Add(nudChildren);
            grpSocial.Controls.Add(chkUnder3);
            grpSocial.Controls.Add(lblCategory);
            grpSocial.Controls.Add(cmbCategory);
            grpSocial.Controls.Add(lblRegDate);
            grpSocial.Controls.Add(dtpRegDate);
            //
            // chkIdp
            //
            chkIdp.AutoSize = true;
            chkIdp.Location = new Point(15, 28);
            chkIdp.Name = "chkIdp";
            chkIdp.TabIndex = 0;
            chkIdp.Text = "Внутрішньо переміщена особа (ВПО)";
            chkIdp.UseVisualStyleBackColor = true;
            //
            // lblChildren
            //
            lblChildren.AutoSize = true;
            lblChildren.Location = new Point(15, 62);
            lblChildren.Name = "lblChildren";
            lblChildren.Text = "Кількість дітей";
            //
            // nudChildren
            //
            nudChildren.Location = new Point(150, 58);
            nudChildren.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            nudChildren.Name = "nudChildren";
            nudChildren.Size = new Size(70, 25);
            nudChildren.TabIndex = 1;
            //
            // chkUnder3
            //
            chkUnder3.AutoSize = true;
            chkUnder3.Location = new Point(240, 60);
            chkUnder3.Name = "chkUnder3";
            chkUnder3.TabIndex = 2;
            chkUnder3.Text = "Є діти віком до 3 років";
            chkUnder3.UseVisualStyleBackColor = true;
            //
            // lblCategory
            //
            lblCategory.AutoSize = true;
            lblCategory.Location = new Point(15, 96);
            lblCategory.Name = "lblCategory";
            lblCategory.Text = "Категорія *";
            //
            // cmbCategory
            //
            cmbCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategory.Items.AddRange(new object[] { "Багатодітна сім'я", "Особа з інвалідністю", "Пенсіонер", "Одинокий батько / мати", "Малозабезпечена сім'я", "Постраждалі від бойових дій", "Інше" });
            cmbCategory.Location = new Point(150, 92);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(340, 25);
            cmbCategory.TabIndex = 3;
            //
            // lblRegDate
            //
            lblRegDate.AutoSize = true;
            lblRegDate.Location = new Point(15, 130);
            lblRegDate.Name = "lblRegDate";
            lblRegDate.Text = "Дата реєстрації";
            //
            // dtpRegDate
            //
            dtpRegDate.Format = DateTimePickerFormat.Short;
            dtpRegDate.Location = new Point(150, 126);
            dtpRegDate.Name = "dtpRegDate";
            dtpRegDate.Size = new Size(160, 25);
            dtpRegDate.TabIndex = 4;
            //
            // lblNotes
            //
            lblNotes.AutoSize = true;
            lblNotes.Location = new Point(20, 523);
            lblNotes.Name = "lblNotes";
            lblNotes.Text = "Примітки";
            //
            // txtNotes
            //
            txtNotes.Location = new Point(190, 520);
            txtNotes.Multiline = true;
            txtNotes.Name = "txtNotes";
            txtNotes.Size = new Size(340, 50);
            txtNotes.TabIndex = 10;
            //
            // btnSave
            //
            btnSave.BackColor = Color.FromArgb(22, 160, 133);
            btnSave.FlatStyle = FlatStyle.Flat;
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(290, 585);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(120, 36);
            btnSave.TabIndex = 11;
            btnSave.Text = "Зберегти";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            //
            // btnCancel
            //
            btnCancel.BackColor = Color.White;
            btnCancel.FlatStyle = FlatStyle.Flat;
            btnCancel.Location = new Point(420, 585);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(110, 36);
            btnCancel.TabIndex = 12;
            btnCancel.Text = "Скасувати";
            btnCancel.UseVisualStyleBackColor = false;
            btnCancel.DialogResult = DialogResult.Cancel;
            //
            // RecipientEditForm
            //
            AcceptButton = btnSave;
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            CancelButton = btnCancel;
            ClientSize = new Size(560, 640);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RecipientEditForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Картка отримувача";
            Controls.Add(lblLastName);
            Controls.Add(txtLastName);
            Controls.Add(lblFirstName);
            Controls.Add(txtFirstName);
            Controls.Add(lblMiddleName);
            Controls.Add(txtMiddleName);
            Controls.Add(lblBirthDate);
            Controls.Add(dtpBirthDate);
            Controls.Add(lblIpn);
            Controls.Add(txtIpn);
            Controls.Add(lblDocType);
            Controls.Add(cmbDocType);
            Controls.Add(lblDocNumber);
            Controls.Add(txtDocNumber);
            Controls.Add(lblPhone);
            Controls.Add(txtPhone);
            Controls.Add(lblAddress);
            Controls.Add(txtAddress);
            Controls.Add(grpSocial);
            Controls.Add(lblNotes);
            Controls.Add(txtNotes);
            Controls.Add(btnSave);
            Controls.Add(btnCancel);
            Load += RecipientEditForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudChildren).EndInit();
            grpSocial.ResumeLayout(false);
            grpSocial.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label lblLastName;
        private TextBox txtLastName;
        private Label lblFirstName;
        private TextBox txtFirstName;
        private Label lblMiddleName;
        private TextBox txtMiddleName;
        private Label lblBirthDate;
        private DateTimePicker dtpBirthDate;
        private Label lblIpn;
        private TextBox txtIpn;
        private Label lblDocType;
        private ComboBox cmbDocType;
        private Label lblDocNumber;
        private TextBox txtDocNumber;
        private Label lblPhone;
        private TextBox txtPhone;
        private Label lblAddress;
        private TextBox txtAddress;
        private GroupBox grpSocial;
        private CheckBox chkIdp;
        private Label lblChildren;
        private NumericUpDown nudChildren;
        private CheckBox chkUnder3;
        private Label lblCategory;
        private ComboBox cmbCategory;
        private Label lblRegDate;
        private DateTimePicker dtpRegDate;
        private Label lblNotes;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;
    }
}
