namespace CharityHub.Forms
{
    partial class DocumentsForm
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
            dgvDocuments = new DataGridView();
            grpPreview = new GroupBox();
            picPreview = new PictureBox();
            pnlButtons = new Panel();
            lblDocType = new Label();
            cmbDocType = new ComboBox();
            btnUpload = new Button();
            btnOpen = new Button();
            btnDelete = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvDocuments).BeginInit();
            grpPreview.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).BeginInit();
            pnlButtons.SuspendLayout();
            SuspendLayout();
            //
            // dgvDocuments
            //
            dgvDocuments.Dock = DockStyle.Fill;
            dgvDocuments.Name = "dgvDocuments";
            dgvDocuments.TabIndex = 0;
            dgvDocuments.SelectionChanged += dgvDocuments_SelectionChanged;
            //
            // grpPreview
            //
            grpPreview.BackColor = Color.White;
            grpPreview.Dock = DockStyle.Right;
            grpPreview.Name = "grpPreview";
            grpPreview.Padding = new Padding(8);
            grpPreview.Size = new Size(330, 400);
            grpPreview.TabIndex = 1;
            grpPreview.TabStop = false;
            grpPreview.Text = "Перегляд";
            grpPreview.Controls.Add(picPreview);
            //
            // picPreview
            //
            picPreview.BackColor = Color.FromArgb(244, 246, 248);
            picPreview.Dock = DockStyle.Fill;
            picPreview.Name = "picPreview";
            picPreview.SizeMode = PictureBoxSizeMode.Zoom;
            picPreview.TabStop = false;
            //
            // pnlButtons
            //
            pnlButtons.Dock = DockStyle.Bottom;
            pnlButtons.Name = "pnlButtons";
            pnlButtons.Size = new Size(840, 56);
            pnlButtons.TabIndex = 2;
            pnlButtons.Controls.Add(lblDocType);
            pnlButtons.Controls.Add(cmbDocType);
            pnlButtons.Controls.Add(btnUpload);
            pnlButtons.Controls.Add(btnOpen);
            pnlButtons.Controls.Add(btnDelete);
            //
            // lblDocType
            //
            lblDocType.AutoSize = true;
            lblDocType.Location = new Point(0, 18);
            lblDocType.Name = "lblDocType";
            lblDocType.Text = "Тип файлу";
            //
            // cmbDocType
            //
            cmbDocType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDocType.Items.AddRange(new object[] { "Фото отримувача", "Скан документа", "Фотозвіт видачі", "Інше" });
            cmbDocType.Location = new Point(75, 14);
            cmbDocType.Name = "cmbDocType";
            cmbDocType.Size = new Size(180, 25);
            cmbDocType.TabIndex = 0;
            //
            // btnUpload
            //
            btnUpload.BackColor = Color.FromArgb(22, 160, 133);
            btnUpload.FlatStyle = FlatStyle.Flat;
            btnUpload.ForeColor = Color.White;
            btnUpload.Location = new Point(265, 10);
            btnUpload.Name = "btnUpload";
            btnUpload.Size = new Size(170, 36);
            btnUpload.TabIndex = 1;
            btnUpload.Text = "Завантажити файл…";
            btnUpload.UseVisualStyleBackColor = false;
            btnUpload.Click += btnUpload_Click;
            //
            // btnOpen
            //
            btnOpen.BackColor = Color.FromArgb(52, 73, 94);
            btnOpen.FlatStyle = FlatStyle.Flat;
            btnOpen.ForeColor = Color.White;
            btnOpen.Location = new Point(445, 10);
            btnOpen.Name = "btnOpen";
            btnOpen.Size = new Size(120, 36);
            btnOpen.TabIndex = 2;
            btnOpen.Text = "Відкрити";
            btnOpen.UseVisualStyleBackColor = false;
            btnOpen.Click += btnOpen_Click;
            //
            // btnDelete
            //
            btnDelete.BackColor = Color.FromArgb(192, 57, 43);
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(575, 10);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(120, 36);
            btnDelete.TabIndex = 3;
            btnDelete.Text = "Видалити";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            //
            // DocumentsForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            ClientSize = new Size(860, 500);
            Name = "DocumentsForm";
            Padding = new Padding(10);
            StartPosition = FormStartPosition.CenterParent;
            Text = "Документи та фото";
            Controls.Add(dgvDocuments);
            Controls.Add(grpPreview);
            Controls.Add(pnlButtons);
            Load += DocumentsForm_Load;
            pnlButtons.ResumeLayout(false);
            pnlButtons.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picPreview).EndInit();
            grpPreview.ResumeLayout(false);
            grpPreview.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvDocuments).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView dgvDocuments;
        private GroupBox grpPreview;
        private PictureBox picPreview;
        private Panel pnlButtons;
        private Label lblDocType;
        private ComboBox cmbDocType;
        private Button btnUpload;
        private Button btnOpen;
        private Button btnDelete;
    }
}
