namespace CharityHub.Forms
{
    partial class WarehouseForm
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
            tabProducts = new TabPage();
            tabReceive = new TabPage();
            tabHistory = new TabPage();
            dgvProducts = new DataGridView();
            grpProduct = new GroupBox();
            lblProductName = new Label();
            txtProductName = new TextBox();
            lblProductCategory = new Label();
            cmbProductCategory = new ComboBox();
            lblUnit = new Label();
            cmbUnit = new ComboBox();
            lblMinQuantity = new Label();
            nudMinQuantity = new NumericUpDown();
            lblProductDescription = new Label();
            txtProductDescription = new TextBox();
            lblStockInfo = new Label();
            btnNewProduct = new Button();
            btnSaveProduct = new Button();
            btnDeleteProduct = new Button();
            pnlProductsTop = new Panel();
            txtSearch = new TextBox();
            cmbCategoryFilter = new ComboBox();
            chkLowOnly = new CheckBox();
            btnSearch = new Button();
            dgvItems = new DataGridView();
            pnlConfirm = new Panel();
            btnConfirm = new Button();
            pnlItem = new Panel();
            lblProduct = new Label();
            cmbProduct = new ComboBox();
            lblQuantity = new Label();
            nudQuantity = new NumericUpDown();
            btnAddItem = new Button();
            btnRemoveItem = new Button();
            grpShipment = new GroupBox();
            lblDonor = new Label();
            cmbDonor = new ComboBox();
            lblDate = new Label();
            dtpReceiveDate = new DateTimePicker();
            lblNote = new Label();
            txtNote = new TextBox();
            dgvHistory = new DataGridView();
            pnlHistoryTop = new Panel();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            btnShowHistory = new Button();
            tabMain.SuspendLayout();
            tabProducts.SuspendLayout();
            tabReceive.SuspendLayout();
            tabHistory.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            grpProduct.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinQuantity).BeginInit();
            pnlProductsTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).BeginInit();
            pnlConfirm.SuspendLayout();
            pnlItem.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).BeginInit();
            grpShipment.SuspendLayout();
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
            tabMain.Controls.Add(tabProducts);
            tabMain.Controls.Add(tabReceive);
            tabMain.Controls.Add(tabHistory);
            tabMain.SelectedIndexChanged += tabMain_SelectedIndexChanged;
            //
            // tabProducts
            //
            tabProducts.Name = "tabProducts";
            tabProducts.Padding = new Padding(6);
            tabProducts.Text = "Товари і залишки";
            tabProducts.UseVisualStyleBackColor = true;
            tabProducts.Controls.Add(dgvProducts);
            tabProducts.Controls.Add(grpProduct);
            tabProducts.Controls.Add(pnlProductsTop);
            //
            // tabReceive
            //
            tabReceive.Name = "tabReceive";
            tabReceive.Padding = new Padding(6);
            tabReceive.Text = "Прийом вантажу";
            tabReceive.UseVisualStyleBackColor = true;
            tabReceive.Controls.Add(dgvItems);
            tabReceive.Controls.Add(pnlConfirm);
            tabReceive.Controls.Add(pnlItem);
            tabReceive.Controls.Add(grpShipment);
            //
            // tabHistory
            //
            tabHistory.Name = "tabHistory";
            tabHistory.Padding = new Padding(6);
            tabHistory.Text = "Історія складу";
            tabHistory.UseVisualStyleBackColor = true;
            tabHistory.Controls.Add(dgvHistory);
            tabHistory.Controls.Add(pnlHistoryTop);
            //
            // dgvProducts
            //
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.TabIndex = 0;
            dgvProducts.CellFormatting += dgvProducts_CellFormatting;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            //
            // grpProduct
            //
            grpProduct.BackColor = Color.White;
            grpProduct.Dock = DockStyle.Right;
            grpProduct.Name = "grpProduct";
            grpProduct.Padding = new Padding(8);
            grpProduct.Size = new Size(330, 560);
            grpProduct.TabIndex = 1;
            grpProduct.TabStop = false;
            grpProduct.Text = "Картка товару";
            grpProduct.Controls.Add(lblProductName);
            grpProduct.Controls.Add(txtProductName);
            grpProduct.Controls.Add(lblProductCategory);
            grpProduct.Controls.Add(cmbProductCategory);
            grpProduct.Controls.Add(lblUnit);
            grpProduct.Controls.Add(cmbUnit);
            grpProduct.Controls.Add(lblMinQuantity);
            grpProduct.Controls.Add(nudMinQuantity);
            grpProduct.Controls.Add(lblProductDescription);
            grpProduct.Controls.Add(txtProductDescription);
            grpProduct.Controls.Add(lblStockInfo);
            grpProduct.Controls.Add(btnNewProduct);
            grpProduct.Controls.Add(btnSaveProduct);
            grpProduct.Controls.Add(btnDeleteProduct);
            //
            // lblProductName
            //
            lblProductName.AutoSize = true;
            lblProductName.Location = new Point(15, 25);
            lblProductName.Name = "lblProductName";
            lblProductName.Text = "Назва *";
            //
            // txtProductName
            //
            txtProductName.Location = new Point(15, 45);
            txtProductName.Name = "txtProductName";
            txtProductName.Size = new Size(290, 25);
            txtProductName.TabIndex = 0;
            //
            // lblProductCategory
            //
            lblProductCategory.AutoSize = true;
            lblProductCategory.Location = new Point(15, 75);
            lblProductCategory.Name = "lblProductCategory";
            lblProductCategory.Text = "Категорія *";
            //
            // cmbProductCategory
            //
            cmbProductCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProductCategory.Items.AddRange(new object[] { "Продукти харчування", "Засоби гігієни", "Дитячі товари", "Побутові товари", "Одяг", "Медикаменти" });
            cmbProductCategory.Location = new Point(15, 95);
            cmbProductCategory.Name = "cmbProductCategory";
            cmbProductCategory.Size = new Size(290, 25);
            cmbProductCategory.TabIndex = 1;
            //
            // lblUnit
            //
            lblUnit.AutoSize = true;
            lblUnit.Location = new Point(15, 125);
            lblUnit.Name = "lblUnit";
            lblUnit.Text = "Одиниця виміру *";
            //
            // cmbUnit
            //
            cmbUnit.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUnit.Items.AddRange(new object[] { "шт.", "кг", "л", "палети", "упаковки" });
            cmbUnit.Location = new Point(15, 145);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new Size(135, 25);
            cmbUnit.TabIndex = 2;
            //
            // lblMinQuantity
            //
            lblMinQuantity.AutoSize = true;
            lblMinQuantity.Location = new Point(165, 125);
            lblMinQuantity.Name = "lblMinQuantity";
            lblMinQuantity.Text = "Мінімальний залишок";
            //
            // nudMinQuantity
            //
            nudMinQuantity.DecimalPlaces = 2;
            nudMinQuantity.Location = new Point(165, 145);
            nudMinQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            nudMinQuantity.Name = "nudMinQuantity";
            nudMinQuantity.Size = new Size(140, 25);
            nudMinQuantity.TabIndex = 3;
            //
            // lblProductDescription
            //
            lblProductDescription.AutoSize = true;
            lblProductDescription.Location = new Point(15, 175);
            lblProductDescription.Name = "lblProductDescription";
            lblProductDescription.Text = "Опис";
            //
            // txtProductDescription
            //
            txtProductDescription.Location = new Point(15, 195);
            txtProductDescription.Name = "txtProductDescription";
            txtProductDescription.Size = new Size(290, 25);
            txtProductDescription.TabIndex = 4;
            //
            // lblStockInfo
            //
            lblStockInfo.Location = new Point(15, 230);
            lblStockInfo.Name = "lblStockInfo";
            lblStockInfo.Size = new Size(290, 40);
            lblStockInfo.Text = "Кількість змінюється лише через прийом вантажу та формування наборів.";
            lblStockInfo.ForeColor = Color.Gray;
            //
            // btnNewProduct
            //
            btnNewProduct.BackColor = Color.White;
            btnNewProduct.FlatStyle = FlatStyle.Flat;
            btnNewProduct.Location = new Point(15, 280);
            btnNewProduct.Name = "btnNewProduct";
            btnNewProduct.Size = new Size(90, 34);
            btnNewProduct.TabIndex = 5;
            btnNewProduct.Text = "Новий";
            btnNewProduct.UseVisualStyleBackColor = false;
            btnNewProduct.Click += btnNewProduct_Click;
            //
            // btnSaveProduct
            //
            btnSaveProduct.BackColor = Color.FromArgb(22, 160, 133);
            btnSaveProduct.FlatStyle = FlatStyle.Flat;
            btnSaveProduct.ForeColor = Color.White;
            btnSaveProduct.Location = new Point(110, 280);
            btnSaveProduct.Name = "btnSaveProduct";
            btnSaveProduct.Size = new Size(100, 34);
            btnSaveProduct.TabIndex = 6;
            btnSaveProduct.Text = "Зберегти";
            btnSaveProduct.UseVisualStyleBackColor = false;
            btnSaveProduct.Click += btnSaveProduct_Click;
            //
            // btnDeleteProduct
            //
            btnDeleteProduct.BackColor = Color.FromArgb(192, 57, 43);
            btnDeleteProduct.FlatStyle = FlatStyle.Flat;
            btnDeleteProduct.ForeColor = Color.White;
            btnDeleteProduct.Location = new Point(215, 280);
            btnDeleteProduct.Name = "btnDeleteProduct";
            btnDeleteProduct.Size = new Size(90, 34);
            btnDeleteProduct.TabIndex = 7;
            btnDeleteProduct.Text = "Видалити";
            btnDeleteProduct.UseVisualStyleBackColor = false;
            btnDeleteProduct.Click += btnDeleteProduct_Click;
            //
            // pnlProductsTop
            //
            pnlProductsTop.Dock = DockStyle.Top;
            pnlProductsTop.Name = "pnlProductsTop";
            pnlProductsTop.Size = new Size(1020, 40);
            pnlProductsTop.TabIndex = 2;
            pnlProductsTop.Controls.Add(txtSearch);
            pnlProductsTop.Controls.Add(cmbCategoryFilter);
            pnlProductsTop.Controls.Add(chkLowOnly);
            pnlProductsTop.Controls.Add(btnSearch);
            //
            // txtSearch
            //
            txtSearch.Location = new Point(0, 6);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(220, 25);
            txtSearch.TabIndex = 0;
            txtSearch.PlaceholderText = "Назва товару";
            //
            // cmbCategoryFilter
            //
            cmbCategoryFilter.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbCategoryFilter.Items.AddRange(new object[] { "Усі категорії", "Продукти харчування", "Засоби гігієни", "Дитячі товари", "Побутові товари", "Одяг", "Медикаменти" });
            cmbCategoryFilter.Location = new Point(230, 6);
            cmbCategoryFilter.Name = "cmbCategoryFilter";
            cmbCategoryFilter.Size = new Size(200, 25);
            cmbCategoryFilter.TabIndex = 1;
            //
            // chkLowOnly
            //
            chkLowOnly.AutoSize = true;
            chkLowOnly.Location = new Point(445, 8);
            chkLowOnly.Name = "chkLowOnly";
            chkLowOnly.TabIndex = 2;
            chkLowOnly.Text = "Лише низькі залишки";
            chkLowOnly.UseVisualStyleBackColor = true;
            //
            // btnSearch
            //
            btnSearch.BackColor = Color.FromArgb(22, 160, 133);
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(610, 3);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 32);
            btnSearch.TabIndex = 3;
            btnSearch.Text = "Знайти";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            //
            // dgvItems
            //
            dgvItems.Dock = DockStyle.Fill;
            dgvItems.Name = "dgvItems";
            dgvItems.TabIndex = 0;
            //
            // pnlConfirm
            //
            pnlConfirm.Dock = DockStyle.Bottom;
            pnlConfirm.Name = "pnlConfirm";
            pnlConfirm.Size = new Size(1020, 56);
            pnlConfirm.TabIndex = 1;
            pnlConfirm.Controls.Add(btnConfirm);
            //
            // btnConfirm
            //
            btnConfirm.BackColor = Color.FromArgb(22, 160, 133);
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(0, 8);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(280, 42);
            btnConfirm.TabIndex = 0;
            btnConfirm.Text = "Підтвердити надходження";
            btnConfirm.UseVisualStyleBackColor = false;
            btnConfirm.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnConfirm.Click += btnConfirm_Click;
            //
            // pnlItem
            //
            pnlItem.Dock = DockStyle.Top;
            pnlItem.Name = "pnlItem";
            pnlItem.Size = new Size(1020, 48);
            pnlItem.TabIndex = 2;
            pnlItem.Controls.Add(lblProduct);
            pnlItem.Controls.Add(cmbProduct);
            pnlItem.Controls.Add(lblQuantity);
            pnlItem.Controls.Add(nudQuantity);
            pnlItem.Controls.Add(btnAddItem);
            pnlItem.Controls.Add(btnRemoveItem);
            //
            // lblProduct
            //
            lblProduct.AutoSize = true;
            lblProduct.Location = new Point(0, 16);
            lblProduct.Name = "lblProduct";
            lblProduct.Text = "Товар";
            //
            // cmbProduct
            //
            cmbProduct.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbProduct.Location = new Point(50, 12);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(340, 25);
            cmbProduct.TabIndex = 0;
            //
            // lblQuantity
            //
            lblQuantity.AutoSize = true;
            lblQuantity.Location = new Point(405, 16);
            lblQuantity.Name = "lblQuantity";
            lblQuantity.Text = "Кількість";
            //
            // nudQuantity
            //
            nudQuantity.DecimalPlaces = 2;
            nudQuantity.Location = new Point(470, 12);
            nudQuantity.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            nudQuantity.Name = "nudQuantity";
            nudQuantity.Size = new Size(100, 25);
            nudQuantity.TabIndex = 1;
            //
            // btnAddItem
            //
            btnAddItem.BackColor = Color.FromArgb(22, 160, 133);
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(585, 9);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(160, 32);
            btnAddItem.TabIndex = 2;
            btnAddItem.Text = "+ Додати в список";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += btnAddItem_Click;
            //
            // btnRemoveItem
            //
            btnRemoveItem.BackColor = Color.White;
            btnRemoveItem.FlatStyle = FlatStyle.Flat;
            btnRemoveItem.Location = new Point(755, 9);
            btnRemoveItem.Name = "btnRemoveItem";
            btnRemoveItem.Size = new Size(150, 32);
            btnRemoveItem.TabIndex = 3;
            btnRemoveItem.Text = "Прибрати рядок";
            btnRemoveItem.UseVisualStyleBackColor = false;
            btnRemoveItem.Click += btnRemoveItem_Click;
            //
            // grpShipment
            //
            grpShipment.BackColor = Color.White;
            grpShipment.Dock = DockStyle.Top;
            grpShipment.Name = "grpShipment";
            grpShipment.Padding = new Padding(8);
            grpShipment.Size = new Size(1020, 100);
            grpShipment.TabIndex = 3;
            grpShipment.TabStop = false;
            grpShipment.Text = "Вантаж";
            grpShipment.Controls.Add(lblDonor);
            grpShipment.Controls.Add(cmbDonor);
            grpShipment.Controls.Add(lblDate);
            grpShipment.Controls.Add(dtpReceiveDate);
            grpShipment.Controls.Add(lblNote);
            grpShipment.Controls.Add(txtNote);
            //
            // lblDonor
            //
            lblDonor.AutoSize = true;
            lblDonor.Location = new Point(15, 30);
            lblDonor.Name = "lblDonor";
            lblDonor.Text = "Донор *";
            //
            // cmbDonor
            //
            cmbDonor.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDonor.Location = new Point(100, 26);
            cmbDonor.Name = "cmbDonor";
            cmbDonor.Size = new Size(350, 25);
            cmbDonor.TabIndex = 0;
            //
            // lblDate
            //
            lblDate.AutoSize = true;
            lblDate.Location = new Point(470, 30);
            lblDate.Name = "lblDate";
            lblDate.Text = "Дата";
            //
            // dtpReceiveDate
            //
            dtpReceiveDate.Format = DateTimePickerFormat.Short;
            dtpReceiveDate.Location = new Point(515, 26);
            dtpReceiveDate.Name = "dtpReceiveDate";
            dtpReceiveDate.Size = new Size(140, 25);
            dtpReceiveDate.TabIndex = 1;
            //
            // lblNote
            //
            lblNote.AutoSize = true;
            lblNote.Location = new Point(15, 64);
            lblNote.Name = "lblNote";
            lblNote.Text = "Примітка";
            //
            // txtNote
            //
            txtNote.Location = new Point(100, 60);
            txtNote.Name = "txtNote";
            txtNote.Size = new Size(555, 25);
            txtNote.TabIndex = 2;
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
            pnlHistoryTop.Size = new Size(1020, 40);
            pnlHistoryTop.TabIndex = 1;
            pnlHistoryTop.Controls.Add(lblFrom);
            pnlHistoryTop.Controls.Add(dtpFrom);
            pnlHistoryTop.Controls.Add(lblTo);
            pnlHistoryTop.Controls.Add(dtpTo);
            pnlHistoryTop.Controls.Add(btnShowHistory);
            //
            // lblFrom
            //
            lblFrom.AutoSize = true;
            lblFrom.Location = new Point(0, 10);
            lblFrom.Name = "lblFrom";
            lblFrom.Text = "З";
            //
            // dtpFrom
            //
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(20, 6);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(130, 25);
            dtpFrom.TabIndex = 0;
            //
            // lblTo
            //
            lblTo.AutoSize = true;
            lblTo.Location = new Point(160, 10);
            lblTo.Name = "lblTo";
            lblTo.Text = "по";
            //
            // dtpTo
            //
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(185, 6);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(130, 25);
            dtpTo.TabIndex = 1;
            //
            // btnShowHistory
            //
            btnShowHistory.BackColor = Color.FromArgb(22, 160, 133);
            btnShowHistory.FlatStyle = FlatStyle.Flat;
            btnShowHistory.ForeColor = Color.White;
            btnShowHistory.Location = new Point(325, 3);
            btnShowHistory.Name = "btnShowHistory";
            btnShowHistory.Size = new Size(110, 32);
            btnShowHistory.TabIndex = 2;
            btnShowHistory.Text = "Показати";
            btnShowHistory.UseVisualStyleBackColor = false;
            btnShowHistory.Click += btnShowHistory_Click;
            //
            // WarehouseForm
            //
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 246, 248);
            ClientSize = new Size(1060, 660);
            FormBorderStyle = FormBorderStyle.None;
            Name = "WarehouseForm";
            Padding = new Padding(10);
            Text = "Склад";
            Controls.Add(tabMain);
            Load += WarehouseForm_Load;
            pnlHistoryTop.ResumeLayout(false);
            pnlHistoryTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvHistory).EndInit();
            grpShipment.ResumeLayout(false);
            grpShipment.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudQuantity).EndInit();
            pnlItem.ResumeLayout(false);
            pnlItem.PerformLayout();
            pnlConfirm.ResumeLayout(false);
            pnlConfirm.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvItems).EndInit();
            pnlProductsTop.ResumeLayout(false);
            pnlProductsTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudMinQuantity).EndInit();
            grpProduct.ResumeLayout(false);
            grpProduct.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            tabHistory.ResumeLayout(false);
            tabHistory.PerformLayout();
            tabReceive.ResumeLayout(false);
            tabReceive.PerformLayout();
            tabProducts.ResumeLayout(false);
            tabProducts.PerformLayout();
            tabMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabMain;
        private TabPage tabProducts;
        private TabPage tabReceive;
        private TabPage tabHistory;
        private DataGridView dgvProducts;
        private GroupBox grpProduct;
        private Label lblProductName;
        private TextBox txtProductName;
        private Label lblProductCategory;
        private ComboBox cmbProductCategory;
        private Label lblUnit;
        private ComboBox cmbUnit;
        private Label lblMinQuantity;
        private NumericUpDown nudMinQuantity;
        private Label lblProductDescription;
        private TextBox txtProductDescription;
        private Label lblStockInfo;
        private Button btnNewProduct;
        private Button btnSaveProduct;
        private Button btnDeleteProduct;
        private Panel pnlProductsTop;
        private TextBox txtSearch;
        private ComboBox cmbCategoryFilter;
        private CheckBox chkLowOnly;
        private Button btnSearch;
        private DataGridView dgvItems;
        private Panel pnlConfirm;
        private Button btnConfirm;
        private Panel pnlItem;
        private Label lblProduct;
        private ComboBox cmbProduct;
        private Label lblQuantity;
        private NumericUpDown nudQuantity;
        private Button btnAddItem;
        private Button btnRemoveItem;
        private GroupBox grpShipment;
        private Label lblDonor;
        private ComboBox cmbDonor;
        private Label lblDate;
        private DateTimePicker dtpReceiveDate;
        private Label lblNote;
        private TextBox txtNote;
        private DataGridView dgvHistory;
        private Panel pnlHistoryTop;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btnShowHistory;
    }
}
