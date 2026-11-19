using System.Data;
using CharityHub.Data;
using CharityHub.Services;
using MySqlConnector;

namespace CharityHub.Forms
{
    /// <summary>
    /// Список отримувачів: пошук, фільтри, додавання, редагування, документи і видалення.
    /// Фільтри «ВПО» + «діти до 3 років» + «не отримували допомогу цього місяця» разом дають
    /// розширений пошук із завдання курсової.
    /// </summary>
    public partial class RecipientsForm : Form
    {
        public RecipientsForm()
        {
            InitializeComponent();
            Ui.SetupGrid(dgvRecipients);
        }

        private void RecipientsForm_Load(object sender, EventArgs e)
        {
            cmbCategory.SelectedIndex = 0;
            btnDelete.Enabled = AuthService.IsAdmin;   // видаляти може лише адміністратор
            LoadRecipients();
        }

        /// <summary>
        /// Завантажує список з урахуванням фільтрів.
        /// Запит складається з базової частини та умов WHERE, які додаються лише для вибраних фільтрів.
        /// </summary>
        private void LoadRecipients()
        {
            // Працівник бачить лише 4 останні цифри ІПН (захист персональних даних)
            string ipnColumn = AuthService.IsAdmin ? "r.ipn" : "CONCAT('******', RIGHT(r.ipn, 4))";

            string sql = $@"SELECT r.id,
                       CONCAT(r.last_name, ' ', r.first_name, ' ', IFNULL(r.middle_name, '')) AS `ПІБ`,
                       r.birth_date AS `Дата народження`, {ipnColumn} AS `ІПН`,
                       r.document_number AS `Документ`, r.phone AS `Телефон`,
                       IF(r.is_idp = 1, 'Так', 'Ні') AS `ВПО`, r.children_count AS `Дітей`,
                       IF(r.has_child_under3 = 1, 'Так', 'Ні') AS `Діти до 3 р.`, r.category AS `Категорія`
                FROM recipients r WHERE 1 = 1";
            List<MySqlParameter> parameters = new List<MySqlParameter>();

            if (txtSearch.Text.Trim() != "")
            {
                sql += " AND (CONCAT(r.last_name, ' ', r.first_name) LIKE @search OR r.ipn = @exact OR r.document_number = @exact)";
                parameters.Add(Db.P("@search", "%" + txtSearch.Text.Trim() + "%"));
                parameters.Add(Db.P("@exact", txtSearch.Text.Trim()));
            }
            if (cmbCategory.SelectedIndex > 0)
            {
                sql += " AND r.category = @category";
                parameters.Add(Db.P("@category", cmbCategory.Text));
            }
            if (chkIdp.Checked) sql += " AND r.is_idp = 1";
            if (chkUnder3.Checked) sql += " AND r.has_child_under3 = 1";
            if (chkNoAid.Checked)
                sql += @" AND NOT EXISTS (SELECT 1 FROM issuances i WHERE i.recipient_id = r.id
                              AND YEAR(i.issue_date) = YEAR(CURDATE()) AND MONTH(i.issue_date) = MONTH(CURDATE()))";

            sql += " ORDER BY r.last_name, r.first_name";

            try
            {
                dgvRecipients.DataSource = Db.GetTable(sql, parameters.ToArray());
                lblCount.Text = "Знайдено: " + dgvRecipients.Rows.Count;
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadRecipients();

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            cmbCategory.SelectedIndex = 0;
            chkIdp.Checked = false;
            chkUnder3.Checked = false;
            chkNoAid.Checked = false;
            LoadRecipients();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (RecipientEditForm form = new RecipientEditForm(0))
                if (form.ShowDialog() == DialogResult.OK) LoadRecipients();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            int id = Ui.SelectedId(dgvRecipients);
            if (id == 0) { Ui.Warning("Виберіть отримувача в таблиці."); return; }
            using (RecipientEditForm form = new RecipientEditForm(id))
                if (form.ShowDialog() == DialogResult.OK) LoadRecipients();
        }

        private void dgvRecipients_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) btnEdit_Click(sender, e);
        }

        private void btnDocuments_Click(object sender, EventArgs e)
        {
            int id = Ui.SelectedId(dgvRecipients);
            if (id == 0) { Ui.Warning("Виберіть отримувача в таблиці."); return; }
            using (DocumentsForm form = new DocumentsForm(id, 0))
                form.ShowDialog();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Ui.SelectedId(dgvRecipients);
            if (id == 0) { Ui.Warning("Виберіть отримувача в таблиці."); return; }
            if (!Ui.Confirm("Видалити вибраного отримувача?\nЯкщо він уже отримував допомогу, видалення буде заборонено.")) return;
            try
            {
                Db.Execute("DELETE FROM recipients WHERE id = @id", Db.P("@id", id));
                LoadRecipients();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);   // помилка 1451 — є пов'язані видачі
            }
        }
    }
}
