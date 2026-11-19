using System.Data;
using CharityHub.Data;
using CharityHub.Models;
using CharityHub.Services;

namespace CharityHub.Forms
{
    /// <summary>
    /// Три вкладки: «Волонтери» (облік волонтерів), «Проєкти та рейси» і «Облік годин».
    /// Загальна кількість годин рахується автоматично SQL-функцією SUM.
    /// </summary>
    public partial class VolunteersForm : Form
    {
        private int volunteerId;   // вибраний волонтер (0 — новий)
        private int projectId;     // вибраний проєкт (0 — новий)

        public VolunteersForm()
        {
            InitializeComponent();
            Ui.SetupGrid(dgvVolunteers);
            Ui.SetupGrid(dgvProjects);
            Ui.SetupGrid(dgvHours);
            Ui.SetupGrid(dgvTotals);
        }

        private void VolunteersForm_Load(object sender, EventArgs e)
        {
            dtpWorkDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);
            btnDeleteVolunteer.Enabled = AuthService.IsAdmin;
            btnDeleteProject.Enabled = AuthService.IsAdmin;
            ClearVolunteer();
            ClearProject();
            LoadVolunteers();
        }

        private void tabMain_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (tabMain.SelectedTab == tabVolunteers) LoadVolunteers();
            if (tabMain.SelectedTab == tabProjects) LoadProjects();
            if (tabMain.SelectedTab == tabHours) LoadHours();
        }

        // ======================= Волонтери =======================

        private void LoadVolunteers()
        {
            try
            {
                dgvVolunteers.DataSource = Db.GetTable(
                    @"SELECT v.id, CONCAT(v.last_name, ' ', v.first_name) AS `ПІБ`, v.phone AS `Телефон`,
                             v.skills AS `Навички`, v.status AS `Статус`,
                             IFNULL((SELECT SUM(h.hours) FROM volunteer_hours h WHERE h.volunteer_id = v.id), 0) AS `Годин`
                      FROM volunteers v
                      WHERE CONCAT(v.last_name, ' ', v.first_name) LIKE @search OR v.phone LIKE @search OR v.skills LIKE @search
                      ORDER BY v.last_name",
                    Db.P("@search", "%" + txtSearch.Text.Trim() + "%"));
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadVolunteers();

        private void dgvVolunteers_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvVolunteers.CurrentRow == null) return;
            volunteerId = Ui.SelectedId(dgvVolunteers);

            DataRow row = Db.GetTable("SELECT * FROM volunteers WHERE id = @id", Db.P("@id", volunteerId)).Rows[0];
            txtLastName.Text = row["last_name"].ToString();
            txtFirstName.Text = row["first_name"].ToString();
            txtMiddleName.Text = row["middle_name"].ToString();
            txtPhone.Text = row["phone"].ToString();
            txtEmail.Text = row["email"].ToString();
            txtSkills.Text = row["skills"].ToString();
            cmbStatus.Text = row["status"].ToString();
            grpVolunteer.Text = "Редагування волонтера";

            object total = Db.GetValue("SELECT IFNULL(SUM(hours), 0) FROM volunteer_hours WHERE volunteer_id = @id",
                Db.P("@id", volunteerId));
            lblTotalHours.Text = $"Усього відпрацьовано: {Convert.ToDecimal(total):0.#} год";
        }

        private void ClearVolunteer()
        {
            volunteerId = 0;
            grpVolunteer.Text = "Новий волонтер";
            txtLastName.Clear();
            txtFirstName.Clear();
            txtMiddleName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtSkills.Clear();
            cmbStatus.SelectedIndex = 0;
            lblTotalHours.Text = "Усього відпрацьовано: 0 год";
        }

        private void btnNewVolunteer_Click(object sender, EventArgs e)
        {
            dgvVolunteers.ClearSelection();
            ClearVolunteer();
        }

        private void btnSaveVolunteer_Click(object sender, EventArgs e)
        {
            if (txtLastName.Text.Trim() == "" || txtFirstName.Text.Trim() == "") { Ui.Warning("Вкажіть прізвище та ім'я."); return; }
            if (!Check.Phone(txtPhone.Text)) { Ui.Warning("Телефон має містити 10–15 цифр."); return; }
            if (!Check.Email(txtEmail.Text)) { Ui.Warning("Невірний формат email."); return; }

            string sql = volunteerId == 0
                ? @"INSERT INTO volunteers (last_name, first_name, middle_name, phone, email, skills, status, registration_date)
                    VALUES (@last, @first, @middle, @phone, @email, @skills, @status, CURDATE())"
                : @"UPDATE volunteers SET last_name = @last, first_name = @first, middle_name = @middle,
                        phone = @phone, email = @email, skills = @skills, status = @status
                    WHERE id = @id";
            try
            {
                Db.Execute(sql, Db.P("@last", txtLastName.Text.Trim()), Db.P("@first", txtFirstName.Text.Trim()),
                    Db.P("@middle", txtMiddleName.Text.Trim()), Db.P("@phone", txtPhone.Text.Trim()),
                    Db.P("@email", txtEmail.Text.Trim()), Db.P("@skills", txtSkills.Text.Trim()),
                    Db.P("@status", cmbStatus.Text), Db.P("@id", volunteerId));
                Ui.Info("Дані волонтера збережено.");
                LoadVolunteers();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnDeleteVolunteer_Click(object sender, EventArgs e)
        {
            if (volunteerId == 0) { Ui.Warning("Виберіть волонтера в таблиці."); return; }
            if (!Ui.Confirm("Видалити волонтера?\nЯкщо в нього є облік годин, видалення буде заборонено.")) return;
            try
            {
                Db.Execute("DELETE FROM volunteers WHERE id = @id", Db.P("@id", volunteerId));
                ClearVolunteer();
                LoadVolunteers();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        // ======================= Проєкти =======================

        private void LoadProjects()
        {
            try
            {
                dgvProjects.DataSource = Db.GetTable(
                    @"SELECT p.id, p.name AS `Назва`, p.location AS `Місце`, p.start_date AS `Початок`, p.status AS `Статус`,
                             IFNULL((SELECT SUM(h.hours) FROM volunteer_hours h WHERE h.project_id = p.id), 0) AS `Годин`
                      FROM projects p ORDER BY p.start_date DESC");
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void dgvProjects_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProjects.CurrentRow == null) return;
            projectId = Ui.SelectedId(dgvProjects);

            DataRow row = Db.GetTable("SELECT * FROM projects WHERE id = @id", Db.P("@id", projectId)).Rows[0];
            txtProjectName.Text = row["name"].ToString();
            txtLocation.Text = row["location"].ToString();
            dtpStart.Value = Convert.ToDateTime(row["start_date"]);
            cmbProjectStatus.Text = row["status"].ToString();
            txtProjectDescription.Text = row["description"].ToString();
            grpProject.Text = "Редагування проєкту";
        }

        private void ClearProject()
        {
            projectId = 0;
            grpProject.Text = "Новий проєкт / рейс";
            txtProjectName.Clear();
            txtLocation.Clear();
            dtpStart.Value = DateTime.Today;
            cmbProjectStatus.SelectedIndex = 1;
            txtProjectDescription.Clear();
        }

        private void btnNewProject_Click(object sender, EventArgs e)
        {
            dgvProjects.ClearSelection();
            ClearProject();
        }

        private void btnSaveProject_Click(object sender, EventArgs e)
        {
            if (txtProjectName.Text.Trim() == "") { Ui.Warning("Вкажіть назву проєкту."); return; }

            string sql = projectId == 0
                ? @"INSERT INTO projects (name, location, start_date, status, description)
                    VALUES (@name, @location, @start, @status, @description)"
                : @"UPDATE projects SET name = @name, location = @location, start_date = @start,
                        status = @status, description = @description
                    WHERE id = @id";
            try
            {
                Db.Execute(sql, Db.P("@name", txtProjectName.Text.Trim()), Db.P("@location", txtLocation.Text.Trim()),
                    Db.P("@start", dtpStart.Value.Date), Db.P("@status", cmbProjectStatus.Text),
                    Db.P("@description", txtProjectDescription.Text.Trim()), Db.P("@id", projectId));
                Ui.Info("Проєкт збережено.");
                LoadProjects();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnDeleteProject_Click(object sender, EventArgs e)
        {
            if (projectId == 0) { Ui.Warning("Виберіть проєкт у таблиці."); return; }
            if (!Ui.Confirm("Видалити проєкт разом з обліком годин на ньому?")) return;
            try
            {
                Db.Execute("DELETE FROM projects WHERE id = @id", Db.P("@id", projectId));
                ClearProject();
                LoadProjects();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        // ======================= Облік годин =======================

        private void LoadHours()
        {
            try
            {
                // Списки для вибору: лише активні волонтери і незавершені проєкти
                Ui.FillCombo(cmbHoursVolunteer, Db.GetTable(
                    "SELECT id, CONCAT(last_name, ' ', first_name) AS name FROM volunteers WHERE status <> 'Неактивний' ORDER BY last_name"));
                Ui.FillCombo(cmbHoursProject, Db.GetTable(
                    "SELECT id, name FROM projects WHERE status <> 'Завершений' ORDER BY name"));

                dgvHours.DataSource = Db.GetTable(
                    @"SELECT h.id, h.work_date AS `Дата`, CONCAT(v.last_name, ' ', v.first_name) AS `Волонтер`,
                             p.name AS `Проєкт`, h.hours AS `Годин`, h.description AS `Виконана робота`
                      FROM volunteer_hours h
                      JOIN volunteers v ON v.id = h.volunteer_id
                      JOIN projects p ON p.id = h.project_id
                      ORDER BY h.work_date DESC, h.id DESC");

                // Автоматичний підрахунок: сума годин кожного волонтера
                dgvTotals.DataSource = Db.GetTable(
                    @"SELECT CONCAT(v.last_name, ' ', v.first_name) AS `Волонтер`, SUM(h.hours) AS `Усього годин`
                      FROM volunteer_hours h JOIN volunteers v ON v.id = h.volunteer_id
                      GROUP BY v.id, v.last_name, v.first_name
                      ORDER BY `Усього годин` DESC");
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnAddHours_Click(object sender, EventArgs e)
        {
            int volunteer = Ui.ComboId(cmbHoursVolunteer);
            int project = Ui.ComboId(cmbHoursProject);

            // Перевірки введених даних
            if (volunteer == 0 || project == 0) { Ui.Warning("Виберіть волонтера і проєкт."); return; }
            if (nudHours.Value <= 0) { Ui.Warning("Кількість годин має бути більшою за 0."); return; }
            if (txtWorkDescription.Text.Trim() == "") { Ui.Warning("Опишіть виконану роботу."); return; }

            try
            {
                // За одну добу волонтер не може відпрацювати більше 24 годин
                decimal already = Convert.ToDecimal(Db.GetValue(
                    "SELECT IFNULL(SUM(hours), 0) FROM volunteer_hours WHERE volunteer_id = @v AND work_date = @date",
                    Db.P("@v", volunteer), Db.P("@date", dtpWorkDate.Value.Date)));
                if (already + nudHours.Value > 24)
                {
                    Ui.Warning($"За цей день у волонтера вже {already:0.#} год. Разом не може бути більше 24.");
                    return;
                }

                Db.Execute(@"INSERT INTO volunteer_hours (volunteer_id, project_id, work_date, hours, description)
                             VALUES (@v, @p, @date, @hours, @description)",
                    Db.P("@v", volunteer), Db.P("@p", project), Db.P("@date", dtpWorkDate.Value.Date),
                    Db.P("@hours", nudHours.Value), Db.P("@description", txtWorkDescription.Text.Trim()));
                txtWorkDescription.Clear();
                LoadHours();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnDeleteHours_Click(object sender, EventArgs e)
        {
            int id = Ui.SelectedId(dgvHours);
            if (id == 0) { Ui.Warning("Виберіть запис у таблиці."); return; }
            if (!Ui.Confirm("Видалити вибраний запис про години?")) return;
            Db.Execute("DELETE FROM volunteer_hours WHERE id = @id", Db.P("@id", id));
            LoadHours();
        }
    }
}
