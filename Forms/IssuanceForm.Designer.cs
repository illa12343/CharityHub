namespace CharityHub.Forms
{
    partial class IssuanceForm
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
            tabMain = new TabControl();
            tabIssue = new TabPage();
            tabHistory = new TabPage();
            grpRecipient = new GroupBox();
            lblFind = new Label();
            txtFind = new TextBox();
            btnFind = new Button();
            cmbRecipient = new ComboBox();
            grpAid = new GroupBox();
            lblKit = new Label();
            cmbKit = new ComboBox();
            lblIssueDate = new Label();
            dtpIssueDate = new DateTimePicker();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            lblComment = new Label();
            txtComment = new TextBox();
            grpPhoto = new GroupBox();
            picPhoto = new PictureBox();
            btnPhoto = new Button();
            btnClearPhoto = new Button();
            lblResult = new Label();
            btnCheck = new Button();
            btnIssue = new Button();
            dgvHistory = new DataGridView();
            pnlHistoryTop = new Panel();
            txtHistorySearch = new TextBox();
            cmbHistoryType = new ComboBox();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnShowHistory = new Button();
            btnHistoryDocuments = new Button();
            tabMain.SuspendLayout();
            tabIssue.SuspendLayout();
            tabHistory.SuspendLayout();
            grpRecipient.SuspendLayout();
            grpAid.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            grpPhoto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPhoto).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).BeginInit();
            pnlHistoryTop.SuspendLayout();
            SuspendLayout();
            //
            // tabMain
            //
            tabMain.Dock = DockStyle.Fill;
            tabMain.Name = "tabMain";
            tabMain.SelectedIndex = 0;
            tabMain.TabIndex = 0;
            tabMain.Controls.Add(tabIssue);
            tabMain.Controls.Add(tabHistory);
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            //
            // tabIssue
            //
            tabIssue.Name = "tabIssue";
            tabIssue.Padding = new Padding(6);
            tabIssue.Text = "Нова видача";
            tabIssue.UseVisualStyleBackColor = true;
            tabIssue.Controls.Add(grpRecipient);
            tabIssue.Controls.Add(grpAid);
            tabIssue.Controls.Add(grpPhoto);
            tabIssue.Controls.Add(lblResult);
            tabIssue.Controls.Add(btnCheck);
            tabIssue.Controls.Add(btnIssue);
            //
            // tabHistory
            //
            tabHistory.Name = "tabHistory";
            tabHistory.Padding = new Padding(6);
            tabHistory.Text = "Історія видач";
            tabHistory.UseVisualStyleBackColor = true;
            tabHistory.Controls.Add(dgvHistory);
            tabHistory.Controls.Add(pnlHistoryTop);
            //
            // grpRecipient
            //
            grpRecipient.BackColor = Color.White;
            grpRecipient.Location = new Point(12, 12);
            grpRecipient.Name = "grpRecipient";
            grpRecipient.Padding = new Padding(8);
            grpRecipient.Size = new Size(560, 130);
            grpRecipient.TabIndex = 0;
            grpRecipient.TabStop = false;
            grpRecipient.Text = "1. Отримувач";
            grpRecipient.Controls.Add(lblFind);
            grpRecipient.Controls.Add(txtFind);
            grpRecipient.Controls.Add(btnFind);
            grpRecipient.Controls.Add(cmbRecipient);
            //
            // lblFind
            //
            lblFind.AutoSize = true;
            lblFind.Location = new Point(15, 28);
            lblFind.Name = "lblFind";
            lblFind.Text = "Пошук (ПІБ, ІПН або номер документа)";
            //
            // txtFind
            //
            txtFind.Location = new Point(15, 50);
            txtFind.Name = "txtFind";
            txtFind.Size = new Size(400, 25);
            txtFind.TabIndex = 0;
            //
            // btnFind
            //
            btnFind.BackColor = Color.FromArgb(52, 73, 94);
            btnFind.FlatStyle = FlatStyle.Flat;
            btnFind.ForeColor = Color.White;
            btnFind.Location = new Point(425, 47);
            btnFind.Name = "btnFind";
            btnFind.Size = new Size(120, 32);
            btnFind.TabIndex = 1;
            btnFind.Text = "Знайти";
            btnFind.UseVisualStyleBackColor = false;
            btnFind.Click += btnFind_Click;
            //
            // cmbRecipient
            //
            cmbRecipient.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRecipient.Location = new Point(15, 90);
            cmbRecipient.Name = "cmbRecipient";
            cmbRecipient.Size = new Size(530, 25);
            cmbRecipient.TabIndex = 2;
            //
            // grpAid
            //
            grpAid.BackColor = Color.White;
            grpAid.Location = new Point(12, 150);
            grpAid.Name = "grpAid";
            grpAid.Padding = new Padding(8);
            grpAid.Size = new Size(560, 190);
            grpAid.TabIndex = 1;
            grpAid.TabStop = false;
            grpAid.Text = "2. Допомога";
            grpAid.Controls.Add(lblKit);
            grpAid.Controls.Add(cmbKit);
            grpAid.Controls.Add(lblIssueDate);
            grpAid.Controls.Add(dtpIssueDate);
            grpAid.Controls.Add(lblQuantity);
            grpAid.Controls.Add(nudQuantity);
            grpAid.Controls.Add(lblComment);
            grpAid.Controls.Add(txtComment);
            //
            // lblKit
            //
            lblKit.AutoSize = true;
            lblKit.Location = new Point(15, 32);
            lblKit.Name = "lblKit";
            lblKit.Text = "Набір *";
            //
            // cmbKit
            //
            cmbKit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbKit.Location = new Point(150, 28);
            cmbKit.Name = "cmbKit";
            cmbKit.Size = new Size(395, 25);
            cmbKit.TabIndex = 0;
            //
            // lblIssueDate
            //
            lblIssueDate.AutoSize = true;
            lblIssueDate.Location = new Point(15, 70);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Text = "Дата видачі";
            //
            // dtpIssueDate
            //
            dtpIssueDate.Format = DateTimePickerFormat.Short;
            dtpIssueDate.Location = new Point(150, 66);
            dtpIssueDate.Name = "dtpIssueDate";
            dtpIssueDate.Size = new Size(150, 25);
            dtpIssueDate.TabIndex = 1;
            //
            // lblQuantity
            //
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(320, 70);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "Кількість";
            //
            // nudQuantity
            //
            nudQuantity.Location = new Point(400, 66);
            nudQuantity.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(80, 25);
            nudQuantity.TabIndex = 2;
            nudQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // lblComment
            //
            lblComment.AutoSize = true;
            lblComment.Location = new Point(15, 108);
            lblComment.Name = "lblComment";
            lblComment.Text = "Коментар";
            //
            // txtComment
            //
            txtComment.Location = new Point(150, 104);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(395, 60);
            txtComment.TabIndex = 3;
            //
            // grpPhoto
            //
            grpPhoto.BackColor = Color.White;
            grpPhoto.Location = new Point(585, 12);
            grpPhoto.Name = "grpPhoto";
            grpPhoto.Padding = new Padding(8);
            grpPhoto.Size = new Size(430, 328);
            grpPhoto.TabIndex = 2;
            grpPhoto.TabStop = false;
            grpPhoto.Text = "3. Фотозвіт (необов'язково)";
            grpPhoto.Controls.Add(picPhoto);
            grpPhoto.Controls.Add(btnPhoto);
            grpPhoto.Controls.Add(btnClearPhoto);
            //
            // picPhoto
            //
            picPhoto.BackColor = Color.FromArgb(244, 246, 248);
            picPhoto.BorderStyle = BorderStyle.FixedSingle;
            picPhoto.Location = new Point(15, 28);
            picPhoto.Name = "picPhoto";
            picPhoto.Size = new Size(400, 245);
            picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
            picPhoto.TabStop = false;
            //
            // btnPhoto
            //
            btnPhoto.BackColor = Color.FromArgb(52, 73, 94);
            btnPhoto.FlatStyle = FlatStyle.Flat;
            btnPhoto.ForeColor = Color.White;
            btnPhoto.Location = new Point(15, 282);
            btnPhoto.Name = "btnPhoto";
            btnPhoto.Size = new Size(200, 34);
            btnPhoto.TabIndex = 0;
            btnPhoto.Text = "Вибрати фото…";
            btnPhoto.UseVisualStyleBackColor = false;
            btnPhoto.Click += btnPhoto_Click;
            //
            // btnClearPhoto
            //
            btnClearPhoto.BackColor = Color.White;
            btnClearPhoto.FlatStyle = FlatStyle.Flat;
            btnClearPhoto.Location = new Point(220, 282);
            btnClearPhoto.Name = "btnClearPhoto";
            btnClearPhoto.Size = new Size(195, 34);
            btnClearPhoto.TabIndex = 1;
            btnClearPhoto.Text = "Прибрати фото";
            btnClearPhoto.UseVisualStyleBackColor = false;
            btnClearPhoto.Click += btnClearPhoto_Click;
            //
            // lblResult
            //
            lblResult.Location = new Point(12, 355);
            lblResult.Name = "lblResult";
            lblResult.Size = new Size(700, 110);
            lblResult.Text = "Виберіть отримувача і набір.";
            lblResult.BackColor = Color.White;
            lblResult.BorderStyle = BorderStyle.FixedSingle;
            lblResult.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblResult.Padding = new Padding(8);
            //
            // btnCheck
            //
            btnCheck.BackColor = Color.White;
            btnCheck.FlatStyle = FlatStyle.Flat;
            btnCheck.Location = new Point(730, 355);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(285, 40);
            btnCheck.TabIndex = 3;
            btnCheck.Text = "Перевірити право на отримання";
            btnCheck.UseVisualStyleBackColor = false;
            btnCheck.Click += btnCheck_Click;
            //
            // btnIssue
            //
            btnIssue.BackColor = Color.FromArgb(22, 160, 133);
            btnIssue.FlatStyle = FlatStyle.Flat;
            btnIssue.ForeColor = Color.White;
            btnIssue.Location = new Point(730, 405);
            btnIssue.Name = "btnIssue";
            btnIssue.Size = new Size(285, 60);
            btnIssue.TabIndex = 4;
            btnIssue.Text = "Видати допомогу";
            btnIssue.UseVisualStyleBackColor = false;
            btnIssue.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnIssue.Click += btnIssue_Click;
            //
            // dgvHistory
            //
            dgvHistory.Dock = DockStyle.Fill;
            dgvHistory.Name = "dgvHistory";
            dgvHistory.TabIndex = 0;
            //
            // pnlHistoryTop
            //
            pnlHistoryTop.Dock = DockStyle.Top;
            pnlHistoryTop.Name = "pnlHistoryTop";
            pnlHistoryTop.Size = new Size(1020, 44);
            pnlHistoryTop.TabIndex = 1;
            pnlHistoryTop.Controls.Add(txtHistorySearch);
            pnlHistoryTop.Controls.Add(cmbHistoryType);
            pnlHistoryTop.Controls.Add(lblFrom);
            pnlHistoryTop.Controls.Add(dtpFrom);
            pnlHistoryTop.Controls.Add(lblTo);
            pnlHistoryTop.Controls.Add(dtpTo);
            pnlHistoryTop.Controls.Add(btnShowHistory);
            pnlHistoryTop.Controls.Add(btnHistoryDocuments);
            //
            // txtHistorySearch
            //
            txtHistorySearch.Location = new Point(0, 8);
            txtHistorySearch.Name = "txtHistorySearch";
            txtHistorySearch.Size = new Size(210, 25);
            txtHistorySearch.TabIndex = 0;
            txtHistorySearch.PlaceholderText = "ПІБ отримувача";
            //
            // cmbHistoryType
            //
            cmbHistoryType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbHistoryType.Items.AddRange(new object[] { "Усі типи", "Продуктовий набір", "Гігієнічний бокс", "Дитячий набір", "Індивідуальний набір" });
            cmbHistoryType.Location = new Point(220, 8);
            cmbHistoryType.Name = "cmbHistoryType";
            cmbHistoryType.Size = new Size(190, 25);
            cmbHistoryType.TabIndex = 1;
            //
            // lblFrom
            //
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(420, 12);
            lblFrom.Name = "lblFrom";
            lblFrom.Text = "з";
            //
            // dtpFrom
            //
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(437, 8);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(120, 25);
            dtpFrom.TabIndex = 2;
            //
            // lblTo
            //
            lblTo.AutoSize = true;
            lblTo.Location = new Point(565, 12);
            lblTo.Name = "lblTo";
            lblTo.Text = "по";
            //
            // dtpTo
            //
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(590, 8);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(120, 25);
            dtpTo.TabIndex = 3;
            //
            // btnShowHistory
            //
            btnShowHistory.BackColor = Color.FromArgb(22, 160, 133);
            btnShowHistory.FlatStyle = FlatStyle.Flat;
            btnShowHistory.ForeColor = Color.White;
            btnShowHistory.Location = new Point(720, 5);
            btnShowHistory.Name = "btnShowHistory";
            btnShowHistory.Size = new Size(105, 32);
            btnShowHistory.TabIndex = 4;
            btnShowHistory.Text = "Показати";
            btnShowHistory.UseVisualStyleBackColor = false;
            btnShowHistory.Click += btnShowHistory_Click;
            //
            // btnHistoryDocuments
            //
            btnHistoryDocuments.BackColor = Color.FromArgb(52, 73, 94);
            btnHistoryDocuments.FlatStyle = FlatStyle.Flat;
            btnHistoryDocuments.ForeColor = Color.White;
            btnHistoryDocuments.Location = new Point(835, 5);
            btnHistoryDocuments.Name = "btnHistoryDocuments";
            btnHistoryDocuments.Size = new Size(180, 32);
            btnHistoryDocuments.TabIndex = 5;
            btnHistoryDocuments.Text = "Фотозвіт / документи";
            btnHistoryDocuments.UseVisualStyleBackColor = false;
            btnHistoryDocuments.Click += btnHistoryDocuments_Click;
            //
            // IssuanceForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            ClientSize = new Size(1060, 660);
            FormBorderStyle = FormBorderStyle.None;
            Name = "IssuanceForm";
            Padding = new Padding(10);
            Text = "Видача допомоги";
            Controls.Add(tabMain);
            Load += IssuanceForm_Load;
            pnlHistoryTop.ResumeLayout(false);
            pnlHistoryTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            ((System.ComponentModel.ISupportInitialize)picPhoto).EndInit();
            grpPhoto.ResumeLayout(false);
            grpPhoto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            grpAid.ResumeLayout(false);
            grpAid.PerformLayout();
            grpRecipient.ResumeLayout(false);
            grpRecipient.PerformLayout();
            tabHistory.ResumeLayout(false);
            tabHistory.PerformLayout();
            tabIssue.ResumeLayout(false);
            tabIssue.PerformLayout();
            tabMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabIssue;
        private TabPage tabHistory;
        private GroupBox grpRecipient;
        private Label lblFind;
        private TextBox txtFind;
        private Button btnFind;
        private ComboBox cmbRecipient;
        private GroupBox grpAid;
        private Label lblKit;
        private ComboBox cmbKit;
        private Label lblIssueDate;
        private DateTimePicker dtpIssueDate;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Label lblComment;
        private TextBox txtComment;
        private GroupBox grpPhoto;
        private PictureBox picPhoto;
        private Button btnPhoto;
        private Button btnClearPhoto;
        private Label lblResult;
        private Button btnCheck;
        private Button btnIssue;
        private DataGridView dgvHistory;
        private Panel pnlHistoryTop;
        private TextBox txtHistorySearch;
        private ComboBox cmbHistoryType;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnShowHistory;
        private Button btnHistoryDocuments;
    }
}
