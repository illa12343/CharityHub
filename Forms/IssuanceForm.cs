using CharityHub.Data;
using CharityHub.Services;
using MySqlConnector;

namespace CharityHub.Forms
{
    /// <summary>
    /// Видача гуманітарної допомоги.
    /// Вкладка «Нова видача»: знайти отримувача → вибрати набір → (фото) → перевірити → видати.
    /// Вкладка «Історія видач»: пошук і фільтри за типом допомоги та датою, перегляд фотозвітів.
    /// </summary>
    public partial class IssuanceForm : Form
    {
        private byte[] photo;          // вибране фото для фотозвіту (ще не збережене)
        private string photoName;

        public IssuanceForm()
        {
            InitializeComponent();
            Ui.SetupGrid(dgvHistory);
        }

        private void IssuanceForm_Load(object sender, EventArgs e)
        {
            dtpIssueDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            cmbHistoryType.SelectedIndex = 0;
            dtpFrom.Value = DateTime.Today.AddMonths(-1);
            LoadRecipients();
            LoadKits();
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabHistory) LoadHistory();
        }

        // ======================= Нова видача =======================

        /// <summary>Список отримувачів для вибору (з пошуком за ПІБ, ІПН або документом).</summary>
        private void LoadRecipients()
        {
            try
            {
                string search = txtFind.Text.Trim();
                Ui.FillCombo(cmbRecipient, Db.GetTable(
                    @"SELECT id, CONCAT(last_name, ' ', first_name, ' ', IFNULL(middle_name, ''), '  |  док. ', document_number) AS name
                      FROM recipients
                      WHERE CONCAT(last_name, ' ', first_name) LIKE @like OR ipn = @exact OR document_number = @exact
                      ORDER BY last_name",
                    Db.P("@like", "%" + search + "%"), Db.P("@exact", search)));
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        /// <summary>Набори з типом допомоги і кількістю готових.</summary>
        private void LoadKits()
        {
            try
            {
                Ui.FillCombo(cmbKit, Db.GetTable(
                    "SELECT id, CONCAT(name, '  —  ', aid_type, '  (готових: ', ready_quantity, ')') AS name FROM kits ORDER BY aid_type"));
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnFind_Click(object sender, EventArgs e)
        {
            LoadRecipients();
            if (cmbRecipient.Items.Count == 0)
                Ui.Warning("Отримувача не знайдено. Спочатку зареєструйте його в розділі «Отримувачі».");
        }

        /// <summary>Перевірка правила 30 днів без збереження.</summary>
        private void btnCheck_Click(object sender, EventArgs e)
        {
            int recipient = Ui.ComboId(cmbRecipient);
            int kit = Ui.ComboId(cmbKit);
            if (recipient == 0 || kit == 0) { Ui.Warning("Виберіть отримувача і набір."); return; }
            try
            {
                string reason = AidService.CheckRepeat(recipient, kit, dtpIssueDate.Value.Date);
                ShowResult(reason == null ? "✔ Видачу дозволено: за останні 30 днів такого типу допомоги не було." : reason,
                           reason == null);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        /// <summary>Видача. Усі перевірки ще раз виконуються в AidService у транзакції.</summary>
        private void btnIssue_Click(object sender, EventArgs e)
        {
            try
            {
                int id = AidService.Issue(Ui.ComboId(cmbRecipient), Ui.ComboId(cmbKit), dtpIssueDate.Value.Date,
                                          (int)nudQuantity.Value, txtComment.Text.Trim(), photo, photoName);
                ShowResult($"✔ Допомогу видано (операція №{id})." + (photo != null ? " Фотозвіт збережено." : ""), true);
                txtComment.Clear();
                ClearPhoto();
                LoadKits();   // оновлюємо кількість готових наборів
            }
            catch (MySqlException ex)
            {
                Ui.ShowError(ex);
            }
            catch (Exception ex)
            {
                // Порушення правила (30 днів, немає готових наборів) — показуємо червоним у формі
                ShowResult(ex.Message, false);
            }
        }

        private void ShowResult(string text, bool success)
        {
            lblResult.Text = text;
            lblResult.ForeColor = success ? Ui.Teal : Ui.Red;
        }

        private void btnPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "Зображення (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";
                if (dialog.ShowDialog() != DialogResult.OK) return;
                try
                {
                    photo = FileService.ReadFile(dialog.FileName);   // перевірка типу і розміру
                    photoName = Path.GetFileName(dialog.FileName);
                    picPhoto.Image = FileService.ToImage(photo);
                }
                catch (Exception ex)
                {
                    ClearPhoto();
                    Ui.ShowError(ex);
                }
            }
        }

        private void btnClearPhoto_Click(object sender, EventArgs e) => ClearPhoto();

        private void ClearPhoto()
        {
            photo = null;
            photoName = null;
            picPhoto.Image = null;
        }

        // ======================= Історія видач =======================

        private void LoadHistory()
        {
            string sql = @"SELECT i.id, i.issue_date AS `Дата`, CONCAT(r.last_name, ' ', r.first_name) AS `Отримувач`,
                                  r.document_number AS `Документ`, k.aid_type AS `Тип допомоги`, k.name AS `Набір`,
                                  i.quantity AS `К-сть`, u.full_name AS `Видав`, i.comment AS `Коментар`,
                                  (SELECT COUNT(*) FROM documents d WHERE d.issuance_id = i.id) AS `Фото`
                           FROM issuances i
                           JOIN recipients r ON r.id = i.recipient_id
                           JOIN kits k ON k.id = i.kit_id
                           JOIN users u ON u.id = i.user_id
                           WHERE i.issue_date BETWEEN @from AND @to
                             AND CONCAT(r.last_name, ' ', r.first_name) LIKE @search";
            if (cmbHistoryType.SelectedIndex > 0) sql += " AND k.aid_type = @type";
            sql += " ORDER BY i.issue_date DESC, i.id DESC";
            try
            {
                dgvHistory.DataSource = Db.GetTable(sql, Db.P("@from", dtpFrom.Value.Date), Db.P("@to", dtpTo.Value.Date),
                    Db.P("@search", "%" + txtHistorySearch.Text.Trim() + "%"), Db.P("@type", cmbHistoryType.Text));
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnShowHistory_Click(object sender, EventArgs e) => LoadHistory();

        private void btnHistoryDocuments_Click(object sender, EventArgs e)
        {
            int id = Ui.SelectedId(dgvHistory);
            if (id == 0) { Ui.Warning("Виберіть видачу в таблиці."); return; }
            using (DocumentsForm form = new DocumentsForm(0, id))
                form.ShowDialog();
            LoadHistory();
        }
    }
}
