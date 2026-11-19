namespace CharityHub.Forms
{
    partial class KitsForm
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
            grpItems = new GroupBox();
            dgvKitItems = new DataGridView();
            pnlItemAdd = new Panel();
            cmbItemProduct = new ComboBox();
            nudItemQuantity = new NumericUpDown();
            btnAddItem = new Button();
            btnRemoveItem = new Button();
            pnlLeft = new Panel();
            dgvKits = new DataGridView();
            grpKit = new GroupBox();
            lblKitName = new Label();
            txtKitName = new TextBox();
            lblAidType = new Label();
            cmbAidType = new ComboBox();
            btnNewKit = new Button();
            btnSaveKit = new Button();
            btnDeleteKit = new Button();
            grpPack = new GroupBox();
            lblReady = new Label();
            lblPackCount = new Label();
            nudPackCount = new NumericUpDown();
            btnCheck = new Button();
            btnPack = new Button();
            grpItems.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKitItems).BeginInit();
            pnlItemAdd.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudItemQuantity).BeginInit();
            pnlLeft.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKits).BeginInit();
            grpKit.SuspendLayout();
            grpPack.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudPackCount).BeginInit();
            SuspendLayout();
            //
            // grpItems
            //
            grpItems.BackColor = Color.White;
            grpItems.Dock = DockStyle.Fill;
            grpItems.Name = "grpItems";
            grpItems.Padding = new Padding(8);
            grpItems.TabIndex = 0;
            grpItems.TabStop = false;
            grpItems.Text = "Склад одного набору";
            grpItems.Controls.Add(dgvKitItems);
            grpItems.Controls.Add(pnlItemAdd);
            //
            // dgvKitItems
            //
            dgvKitItems.Dock = DockStyle.Fill;
            dgvKitItems.Name = "dgvKitItems";
            dgvKitItems.TabIndex = 0;
            //
            // pnlItemAdd
            //
            pnlItemAdd.Dock = DockStyle.Top;
            pnlItemAdd.Name = "pnlItemAdd";
            pnlItemAdd.Size = new Size(580, 46);
            pnlItemAdd.TabIndex = 1;
            pnlItemAdd.Controls.Add(cmbItemProduct);
            pnlItemAdd.Controls.Add(nudItemQuantity);
            pnlItemAdd.Controls.Add(btnAddItem);
            pnlItemAdd.Controls.Add(btnRemoveItem);
            //
            // cmbItemProduct
            //
            cmbItemProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbItemProduct.Location = new Point(0, 10);
            cmbItemProduct.Name = "cmbItemProduct";
            cmbItemProduct.Size = new Size(260, 25);
            cmbItemProduct.TabIndex = 0;
            //
            // nudItemQuantity
            //
            nudItemQuantity.DecimalPlaces = 2;
            nudItemQuantity.Location = new Point(270, 10);
            nudItemQuantity.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudItemQuantity.Name = "nudItemQuantity";
            nudItemQuantity.Size = new Size(80, 25);
            nudItemQuantity.TabIndex = 1;
            nudItemQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            //
            // btnAddItem
            //
            btnAddItem.BackColor = Color.FromArgb(22, 160, 133);
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(360, 7);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(100, 32);
            btnAddItem.TabIndex = 2;
            btnAddItem.Text = "Додати";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += btnAddItem_Click;
            //
            // btnRemoveItem
            //
            btnRemoveItem.BackColor = Color.White;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Location = new Point(470, 7);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(100, 32);
            btnRemoveItem.TabIndex = 3;
            btnRemoveItem.Text = "Прибрати";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;
            //
            // pnlLeft
            //
            pnlLeft.Dock = DockStyle.Left;
            pnlLeft.Name = "pnlLeft";
            pnlLeft.Size = new Size(440, 500);
            pnlLeft.TabIndex = 1;
            pnlLeft.Padding = new Padding(0, 0, 10, 0);
            pnlLeft.Controls.Add(dgvKits);
            pnlLeft.Controls.Add(grpKit);
            //
            // dgvKits
            //
            dgvKits.Dock = DockStyle.Fill;
            dgvKits.Name = "dgvKits";
            dgvKits.TabIndex = 0;
            dgvKits.SelectionChanged += dgvKits_SelectionChanged;
            //
            // grpKit
            //
            grpKit.BackColor = Color.White;
            grpKit.Dock = DockStyle.Bottom;
            grpKit.Name = "grpKit";
            grpKit.Padding = new Padding(8);
            grpKit.Size = new Size(430, 175);
            grpKit.TabIndex = 1;
            grpKit.TabStop = false;
            grpKit.Text = "Набір (шаблон)";
            grpKit.Controls.Add(lblKitName);
            grpKit.Controls.Add(txtKitName);
            grpKit.Controls.Add(lblAidType);
            grpKit.Controls.Add(cmbAidType);
            grpKit.Controls.Add(btnNewKit);
            grpKit.Controls.Add(btnSaveKit);
            grpKit.Controls.Add(btnDeleteKit);
            //
            // lblKitName
            //
            lblKitName.AutoSize = true;
            lblKitName.Location = new Point(15, 25);
            lblKitName.Name = "lblKitName";
            lblKitName.Text = "Назва *";
            //
            // txtKitName
            //
            txtKitName.Location = new Point(15, 45);
            txtKitName.Name = "txtKitName";
            txtKitName.Size = new Size(400, 25);
            txtKitName.TabIndex = 0;
            //
            // lblAidType
            //
            lblAidType.AutoSize = true;
            lblAidType.Location = new Point(15, 77);
            lblAidType.Name = "lblAidType";
            lblAidType.Text = "Тип допомоги *";
            //
            // cmbAidType
            //
            cmbAidType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAidType.Items.AddRange(new object[] { "Продуктовий набір", "Гігієнічний бокс", "Дитячий набір", "Індивідуальний набір" });
            cmbAidType.Location = new Point(15, 97);
            cmbAidType.Name = "cmbAidType";
            cmbAidType.Size = new Size(250, 25);
            cmbAidType.TabIndex = 1;
            //
            // btnNewKit
            //
            btnNewKit.BackColor = Color.White;
            btnNewKit.FlatStyle = FlatStyle.Flat;
            btnNewKit.Location = new Point(15, 132);
            btnNewKit.Name = "btnNewKit";
            btnNewKit.Size = new Size(120, 32);
            btnNewKit.TabIndex = 2;
            btnNewKit.Text = "Новий";
            btnNewKit.UseVisualStyleBackColor = false;
            btnNewKit.Click += btnNewKit_Click;
            //
            // btnSaveKit
            //
            btnSaveKit.BackColor = Color.FromArgb(22, 160, 133);
            btnSaveKit.FlatStyle = FlatStyle.Flat;
            btnSaveKit.ForeColor = Color.White;
            btnSaveKit.Location = new Point(145, 132);
            btnSaveKit.Name = "btnSaveKit";
            btnSaveKit.Size = new Size(130, 32);
            btnSaveKit.TabIndex = 3;
            btnSaveKit.Text = "Зберегти";
            btnSaveKit.UseVisualStyleBackColor = false;
            btnSaveKit.Click += btnSaveKit_Click;
            //
            // btnDeleteKit
            //
            btnDeleteKit.BackColor = Color.FromArgb(192, 57, 43);
            btnDeleteKit.FlatStyle = FlatStyle.Flat;
            btnDeleteKit.ForeColor = Color.White;
            btnDeleteKit.Location = new Point(285, 132);
            btnDeleteKit.Name = "btnDeleteKit";
            btnDeleteKit.Size = new Size(130, 32);
            btnDeleteKit.TabIndex = 4;
            btnDeleteKit.Text = "Видалити";
            btnDeleteKit.UseVisualStyleBackColor = false;
            btnDeleteKit.Click += btnDeleteKit_Click;
            //
            // grpPack
            //
            grpPack.BackColor = Color.White;
            grpPack.Dock = DockStyle.Bottom;
            grpPack.Name = "grpPack";
            grpPack.Padding = new Padding(8);
            grpPack.Size = new Size(1040, 90);
            grpPack.TabIndex = 2;
            grpPack.TabStop = false;
            grpPack.Text = "Формування наборів (товари списуються зі складу)";
            grpPack.Controls.Add(lblReady);
            grpPack.Controls.Add(lblPackCount);
            grpPack.Controls.Add(nudPackCount);
            grpPack.Controls.Add(btnCheck);
            grpPack.Controls.Add(btnPack);
            //
            // lblReady
            //
            lblReady.AutoSize = true;
            lblReady.Location = new Point(15, 40);
            lblReady.Name = "lblReady";
            lblReady.Text = "Готових наборів: 0";
            lblReady.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            //
            // lblPackCount
            //
            lblPackCount.AutoSize = true;
            lblPackCount.Location = new Point(300, 40);
            lblPackCount.Name = "lblPackCount";
            lblPackCount.Text = "Скільки сформувати:";
            //
            // nudPackCount
            //
            nudPackCount.Location = new Point(440, 36);
            nudPackCount.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            nudPackCount.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudPackCount.Name = "nudPackCount";
            nudPackCount.Size = new Size(90, 25);
            nudPackCount.TabIndex = 0;
            nudPackCount.Value = new decimal(new int[] { 10, 0, 0, 0 });
            //
            // btnCheck
            //
            btnCheck.BackColor = Color.White;
            btnCheck.FlatStyle = FlatStyle.Flat;
            btnCheck.Location = new Point(545, 32);
            btnCheck.Name = "btnCheck";
            btnCheck.Size = new Size(190, 34);
            btnCheck.TabIndex = 1;
            btnCheck.Text = "Перевірити наявність";
            btnCheck.UseVisualStyleBackColor = false;
            btnCheck.Click += btnCheck_Click;
            //
            // btnPack
            //
            btnPack.BackColor = Color.FromArgb(22, 160, 133);
            btnPack.FlatStyle = FlatStyle.Flat;
            btnPack.ForeColor = Color.White;
            btnPack.Location = new Point(745, 32);
            btnPack.Name = "btnPack";
            btnPack.Size = new Size(200, 34);
            btnPack.TabIndex = 2;
            btnPack.Text = "Сформувати набори";
            btnPack.UseVisualStyleBackColor = false;
            btnPack.Click += btnPack_Click;
            //
            // KitsForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            ClientSize = new Size(1060, 660);
            FormBorderStyle = FormBorderStyle.None;
            Name = "KitsForm";
            Padding = new Padding(10);
            Text = "Набори";
            Controls.Add(grpItems);
            Controls.Add(pnlLeft);
            Controls.Add(grpPack);
            Load += KitsForm_Load;
            ((System.ComponentModel.ISupportInitialize)nudPackCount).EndInit();
            grpPack.ResumeLayout(false);
            grpPack.PerformLayout();
            grpKit.ResumeLayout(false);
            grpKit.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKits).EndInit();
            pnlLeft.ResumeLayout(false);
            pnlLeft.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudItemQuantity).EndInit();
            pnlItemAdd.ResumeLayout(false);
            pnlItemAdd.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvKitItems).EndInit();
            grpItems.ResumeLayout(false);
            grpItems.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox grpItems;
        private DataGridView dgvKitItems;
        private Panel pnlItemAdd;
        private ComboBox cmbItemProduct;
        private NumericUpDown nudItemQuantity;
        private Button btnAddItem;
        private Button btnRemoveItem;
        private Panel pnlLeft;
        private DataGridView dgvKits;
        private GroupBox grpKit;
        private Label lblKitName;
        private TextBox txtKitName;
        private Label lblAidType;
        private ComboBox cmbAidType;
        private Button btnNewKit;
        private Button btnSaveKit;
        private Button btnDeleteKit;
        private GroupBox grpPack;
        private Label lblReady;
        private Label lblPackCount;
        private NumericUpDown nudPackCount;
        private Button btnCheck;
        private Button btnPack;
    }
}
