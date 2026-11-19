using System.Data;
using CharityHub.Data;
using CharityHub.Models;
using CharityHub.Services;

namespace CharityHub.Forms
{
    /// <summary>
    /// Склад: три вкладки.
    ///  • «Товари і залишки» — довідник товарів, пошук, фільтр, червоні рядки при низькому залишку.
    ///  • «Прийом вантажу» — список товарів від донора; після підтвердження залишки збільшуються.
    ///  • «Історія складу» — усі надходження та списання за період.
    /// </summary>
    public partial class WarehouseForm : Form
    {
        private int productId;                                     // вибраний товар (0 — новий)
        private List<ShipmentItem> shipment = new List<ShipmentItem>();   // товари поточного вантажу

        public WarehouseForm()
        {
            InitializeComponent();
            Ui.SetupGrid(dgvProducts);
            Ui.SetupGrid(dgvItems);
            Ui.SetupGrid(dgvHistory);
        }

        private void WarehouseForm_Load(object sender, EventArgs e)
        {
            cmbCategoryFilter.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            btnDeleteProduct.Enabled = AuthService.IsAdmin;
            ClearProduct();
            LoadProducts();
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabProducts) LoadProducts();
            if (tabMain.SelectedTab == tabReceive) LoadReceiveLists();
            if (tabMain.SelectedTab == tabHistory) LoadHistory();
        }

        // ======================= Товари і залишки =======================

        private void LoadProducts()
        {
            string sql = @"SELECT id, name AS `Назва`, category AS `Категорія`, quantity AS `Залишок`, unit AS `Од.`,
                                  min_quantity AS `Мінімум`, description AS `Опис`
                           FROM products WHERE name LIKE @search";
            if (cmbCategoryFilter.SelectedIndex > 0) sql += " AND category = @category";
            if (chkLowOnly.Checked) sql += " AND quantity <= min_quantity";
            sql += " ORDER BY category, name";
            try
            {
                dgvProducts.DataSource = Db.GetTable(sql, Db.P("@search", "%" + txtSearch.Text.Trim() + "%"),
                    Db.P("@category", cmbCategoryFilter.Text));
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadProducts();

        /// <summary>Рядки, де залишок не більший за мінімальний, показуємо червоним.</summary>
        private void dgvProducts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridViewRow row = dgvProducts.Rows[e.RowIndex];
            decimal quantity = Convert.ToDecimal(row.Cells["Залишок"].Value);
            decimal minimum = Convert.ToDecimal(row.Cells["Мінімум"].Value);
            if (quantity <= minimum) e.CellStyle.ForeColor = Ui.Red;
        }

        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null) return;
            productId = Ui.SelectedId(dgvProducts);

            DataRow row = Db.GetTable("SELECT * FROM products WHERE id = @id", Db.P("@id", productId)).Rows[0];
            txtProductName.Text = row["name"].ToString();
            cmbProductCategory.Text = row["category"].ToString();
            cmbUnit.Text = row["unit"].ToString();
            nudMinQuantity.Value = Convert.ToDecimal(row["min_quantity"]);
            txtProductDescription.Text = row["description"].ToString();
            grpProduct.Text = "Редагування товару";
        }

        private void ClearProduct()
        {
            productId = 0;
            grpProduct.Text = "Новий товар";
            txtProductName.Clear();
            cmbProductCategory.SelectedIndex = 0;
            cmbUnit.SelectedIndex = 0;
            nudMinQuantity.Value = 0;
            txtProductDescription.Clear();
        }

        private void btnNewProduct_Click(object sender, EventArgs e)
        {
            dgvProducts.ClearSelection();
            ClearProduct();
        }

        /// <summary>Новий товар створюється з нульовим залишком — кількість додається прийомом вантажу.</summary>
        private void btnSaveProduct_Click(object sender, EventArgs e)
        {
            if (txtProductName.Text.Trim() == "") { Ui.Warning("Вкажіть назву товару."); return; }

            string sql = productId == 0
                ? @"INSERT INTO products (name, category, unit, min_quantity, description, quantity)
                    VALUES (@name, @category, @unit, @min, @description, 0)"
                : @"UPDATE products SET name = @name, category = @category, unit = @unit,
                        min_quantity = @min, description = @description
                    WHERE id = @id";
            try
            {
                Db.Execute(sql, Db.P("@name", txtProductName.Text.Trim()), Db.P("@category", cmbProductCategory.Text),
                    Db.P("@unit", cmbUnit.Text), Db.P("@min", nudMinQuantity.Value),
                    Db.P("@description", txtProductDescription.Text.Trim()), Db.P("@id", productId));
                Ui.Info("Товар збережено.");
                LoadProducts();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnDeleteProduct_Click(object sender, EventArgs e)
        {
            if (productId == 0) { Ui.Warning("Виберіть товар у таблиці."); return; }
            if (!Ui.Confirm("Видалити товар «" + txtProductName.Text + "»?")) return;
            try
            {
                Db.Execute("DELETE FROM products WHERE id = @id", Db.P("@id", productId));
                ClearProduct();
                LoadProducts();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);   // 1451 — товар уже є в історії складу або в наборі
            }
        }

        // ======================= Прийом вантажу =======================

        private void LoadReceiveLists()
        {
            try
            {
                dtpReceiveDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
                Ui.FillCombo(cmbDonor, Db.GetTable("SELECT id, name FROM donors ORDER BY name"));
                Ui.FillCombo(cmbProduct, Db.GetTable(
                    "SELECT id, CONCAT(name, ' (', unit, ')') AS name FROM products ORDER BY name"));
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        /// <summary>Додає товар у список вантажу (поки що лише в пам'яті програми, не в базу).</summary>
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            int id = Ui.ComboId(cmbProduct);
            if (id == 0) { Ui.Warning("Виберіть товар."); return; }
            if (nudQuantity.Value <= 0) { Ui.Warning("Вкажіть кількість більшу за 0."); return; }

            // Якщо товар уже є у списку — просто збільшуємо його кількість
            ShipmentItem existing = shipment.Find(item => item.ProductId == id);
            if (existing != null)
                existing.Quantity += nudQuantity.Value;
            else
                shipment.Add(new ShipmentItem { ProductId = id, ProductName = cmbProduct.Text, Quantity = nudQuantity.Value });

            nudQuantity.Value = 0;
            ShowShipment();
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            if (dgvItems.CurrentRow == null) return;
            string name = dgvItems.CurrentRow.Cells["Товар"].Value.ToString();
            shipment.RemoveAll(item => item.ProductName == name);
            ShowShipment();
        }

        /// <summary>Показує поточний список вантажу в таблиці.</summary>
        private void ShowShipment()
        {
            DataTable table = new DataTable();
            table.Columns.Add("Товар");
            table.Columns.Add("Кількість", typeof(decimal));
            foreach (ShipmentItem item in shipment)
                table.Rows.Add(item.ProductName, item.Quantity);
            dgvItems.DataSource = table;
        }

        /// <summary>Підтвердження: WarehouseService у транзакції збільшує залишки і пише історію.</summary>
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                WarehouseService.ReceiveShipment(Ui.ComboId(cmbDonor), dtpReceiveDate.Value, txtNote.Text.Trim(), shipment);
                Ui.Info("Надходження збережено. Залишки на складі збільшено.");
                shipment.Clear();
                ShowShipment();
                txtNote.Clear();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        // ======================= Історія складу =======================

        private void LoadHistory()
        {
            try
            {
                dgvHistory.DataSource = Db.GetTable(
                    @"SELECT m.movement_date AS `Дата`, IF(m.movement_type = 'IN', 'Надходження', 'Списання') AS `Операція`,
                             p.name AS `Товар`, m.quantity AS `Кількість`, p.unit AS `Од.`,
                             IFNULL(d.name, '') AS `Донор`, m.note AS `Примітка`, u.full_name AS `Користувач`
                      FROM stock_movements m
                      JOIN products p ON p.id = m.product_id
                      LEFT JOIN donors d ON d.id = m.donor_id
                      JOIN users u ON u.id = m.user_id
                      WHERE m.movement_date BETWEEN @from AND @to
                      ORDER BY m.movement_date DESC, m.id DESC",
                    Db.P("@from", dtpFrom.Value.Date), Db.P("@to", dtpTo.Value.Date));
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnShowHistory_Click(object sender, EventArgs e) => LoadHistory();
    }
}
