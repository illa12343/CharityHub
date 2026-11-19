using CharityHub.Data;
using CharityHub.Services;

namespace CharityHub.Forms
{
    /// <summary>
    /// Гуманітарні набори:
    ///  1) створюємо набір (назва + тип допомоги);
    ///  2) додаємо товари, з яких складається ОДИН набір;
    ///  3) формуємо потрібну кількість наборів — товари списуються зі складу (WarehouseService.PackKits).
    /// </summary>
    public partial class KitsForm : Form
    {
        private int kitId;   // вибраний набір (0 — новий)

        public KitsForm()
        {
            InitializeComponent();
            Ui.SetupGrid(dgvKits);
            Ui.SetupGrid(dgvKitItems);
        }

        private void KitsForm_Load(object sender, EventArgs e)
        {
            btnDeleteKit.Enabled = AuthService.IsAdmin;
            ClearKit();
            try
            {
                Ui.FillCombo(cmbItemProduct, Db.GetTable(
                    "SELECT id, CONCAT(name, ' (', unit, ')') AS name FROM products ORDER BY name"));
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
            LoadKits();
        }

        private void LoadKits()
        {
            try
            {
                dgvKits.DataSource = Db.GetTable(
                    @"SELECT id, name AS `Набір`, aid_type AS `Тип допомоги`, ready_quantity AS `Готових`
                      FROM kits ORDER BY aid_type, name");
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void dgvKits_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvKits.CurrentRow == null) return;
            kitId = Ui.SelectedId(dgvKits);
            txtKitName.Text = dgvKits.CurrentRow.Cells["Набір"].Value.ToString();
            cmbAidType.Text = dgvKits.CurrentRow.Cells["Тип допомоги"].Value.ToString();
            lblReady.Text = "Готових наборів: " + dgvKits.CurrentRow.Cells["Готових"].Value;
            grpKit.Text = "Редагування набору";
            LoadKitItems();
        }

        /// <summary>Склад набору + скільки кожного товару є на складі.</summary>
        private void LoadKitItems()
        {
            dgvKitItems.DataSource = Db.GetTable(
                @"SELECT k.id, p.name AS `Товар`, k.quantity AS `На 1 набір`, p.unit AS `Од.`, p.quantity AS `На складі`
                  FROM kit_items k JOIN products p ON p.id = k.product_id
                  WHERE k.kit_id = @kit ORDER BY p.name", Db.P("@kit", kitId));
        }

        private void ClearKit()
        {
            kitId = 0;
            grpKit.Text = "Новий набір";
            txtKitName.Clear();
            cmbAidType.SelectedIndex = 0;
            lblReady.Text = "Готових наборів: 0";
            dgvKitItems.DataSource = null;
        }

        /// <summary>
        /// Набір, який уже видавався людям, змінювати не можна:
        /// інакше звіт про передані товари показував би неправильний склад.
        /// </summary>
        private bool KitWasIssued()
        {
            return Convert.ToInt32(Db.GetValue("SELECT COUNT(*) FROM issuances WHERE kit_id = @kit", Db.P("@kit", kitId))) > 0;
        }

        private void btnNewKit_Click(object sender, EventArgs e)
        {
            dgvKits.ClearSelection();
            ClearKit();
        }

        private void btnSaveKit_Click(object sender, EventArgs e)
        {
            if (txtKitName.Text.Trim() == "") { Ui.Warning("Вкажіть назву набору."); return; }
            try
            {
                int savedId = kitId;
                if (kitId == 0)
                {
                    // LAST_INSERT_ID() повертає id щойно створеного набору
                    savedId = Convert.ToInt32(Db.GetValue(
                        "INSERT INTO kits (name, aid_type) VALUES (@name, @type); SELECT LAST_INSERT_ID();",
                        Db.P("@name", txtKitName.Text.Trim()), Db.P("@type", cmbAidType.Text)));
                }
                else if (KitWasIssued())
                    throw new Exception("Цей набір уже видавався — його не можна змінювати. Створіть новий набір.");
                else
                    Db.Execute("UPDATE kits SET name = @name, aid_type = @type WHERE id = @id",
                        Db.P("@name", txtKitName.Text.Trim()), Db.P("@type", cmbAidType.Text), Db.P("@id", kitId));
                LoadKits();
                SelectKit(savedId);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnDeleteKit_Click(object sender, EventArgs e)
        {
            if (kitId == 0) { Ui.Warning("Виберіть набір."); return; }
            if (!Ui.Confirm("Видалити набір «" + txtKitName.Text + "»?")) return;
            try
            {
                Db.Execute("DELETE FROM kits WHERE id = @id", Db.P("@id", kitId));
                ClearKit();
                LoadKits();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);   // 1451 — набір уже видавався
            }
        }

        /// <summary>Додає товар у склад набору (якщо товар уже є — оновлює кількість).</summary>
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (kitId == 0) { Ui.Warning("Спочатку виберіть або збережіть набір."); return; }
            if (nudItemQuantity.Value <= 0) { Ui.Warning("Кількість має бути більшою за 0."); return; }
            try
            {
                if (KitWasIssued()) throw new Exception("Цей набір уже видавався — його склад змінювати не можна.");
                Db.Execute(@"INSERT INTO kit_items (kit_id, product_id, quantity) VALUES (@kit, @product, @qty)
                             ON DUPLICATE KEY UPDATE quantity = @qty",
                    Db.P("@kit", kitId), Db.P("@product", Ui.ComboId(cmbItemProduct)), Db.P("@qty", nudItemQuantity.Value));
                LoadKitItems();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnRemoveItem_Click(object sender, EventArgs e)
        {
            int itemId = Ui.SelectedId(dgvKitItems);
            if (itemId == 0) return;
            try
            {
                if (KitWasIssued()) throw new Exception("Цей набір уже видавався — його склад змінювати не можна.");
                Db.Execute("DELETE FROM kit_items WHERE id = @id", Db.P("@id", itemId));
                LoadKitItems();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        // ======================= Формування наборів =======================

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (kitId == 0) { Ui.Warning("Виберіть набір."); return; }
            string shortage = WarehouseService.CheckShortage(kitId, (int)nudPackCount.Value);
            if (shortage == null)
                Ui.Info($"Товарів достатньо для {nudPackCount.Value} наборів.");
            else
                Ui.Warning("Не вистачає товарів:\n\n" + shortage);
        }

        private void btnPack_Click(object sender, EventArgs e)
        {
            if (kitId == 0) { Ui.Warning("Виберіть набір."); return; }
            if (!Ui.Confirm($"Сформувати {nudPackCount.Value} наборів? Товари буде списано зі складу.")) return;
            try
            {
                WarehouseService.PackKits(kitId, (int)nudPackCount.Value);
                Ui.Info("Набори сформовано, товари списано зі складу.");
                int selected = kitId;
                LoadKits();
                SelectKit(selected);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        /// <summary>Після оновлення списку знову виділяємо той самий набір.</summary>
        private void SelectKit(int id)
        {
            foreach (DataGridViewRow row in dgvKits.Rows)
                if (Convert.ToInt32(row.Cells["id"].Value) == id)
                    dgvKits.CurrentCell = row.Cells["Набір"];
        }
    }
}
