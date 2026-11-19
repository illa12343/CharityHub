using System.Data;
using CharityHub.Data;
using CharityHub.Models;
using CharityHub.Services;

namespace CharityHub.Forms
{
    /// <summary>
    /// Донори: список із пошуком, картка для додавання / редагування
    /// та історія вантажів, які передав вибраний донор.
    /// </summary>
    public partial class DonorsForm : Form
    {
        private int donorId;   // 0 — створюємо нового донора

        public DonorsForm()
        {
            InitializeComponent();
            Ui.SetupGrid(dgvDonors);
            Ui.SetupGrid(dgvHistory);
        }

        private void DonorsForm_Load(object sender, EventArgs e)
        {
            btnDelete.Enabled = AuthService.IsAdmin;
            ClearCard();
            LoadDonors();
        }

        private void LoadDonors()
        {
            try
            {
                dgvDonors.DataSource = Db.GetTable(
                    @"SELECT id, name AS `Назва / ПІБ`, donor_type AS `Тип`, contact_person AS `Контактна особа`,
                             phone AS `Телефон`, email AS `Email`, registration_date AS `Зареєстровано`
                      FROM donors
                      WHERE name LIKE @search OR contact_person LIKE @search OR phone LIKE @search
                      ORDER BY name",
                    Db.P("@search", "%" + txtSearch.Text.Trim() + "%"));
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e) => LoadDonors();

        /// <summary>При виборі рядка показуємо дані донора в картці та його історію вантажів.</summary>
        private void dgvDonors_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvDonors.CurrentRow == null) return;
            donorId = Ui.SelectedId(dgvDonors);

            DataRow row = Db.GetTable("SELECT * FROM donors WHERE id = @id", Db.P("@id", donorId)).Rows[0];
            txtName.Text = row["name"].ToString();
            cmbType.Text = row["donor_type"].ToString();
            txtContact.Text = row["contact_person"].ToString();
            txtPhone.Text = row["phone"].ToString();
            txtEmail.Text = row["email"].ToString();
            txtAddress.Text = row["address"].ToString();
            txtNotes.Text = row["notes"].ToString();
            grpEdit.Text = "Редагування донора";

            dgvHistory.DataSource = Db.GetTable(
                @"SELECT m.movement_date AS `Дата`, p.name AS `Товар`, m.quantity AS `Кількість`, p.unit AS `Од.`
                  FROM stock_movements m JOIN products p ON p.id = m.product_id
                  WHERE m.donor_id = @id ORDER BY m.movement_date DESC",
                Db.P("@id", donorId));
        }

        private void ClearCard()
        {
            donorId = 0;
            grpEdit.Text = "Новий донор";
            txtName.Clear();
            cmbType.SelectedIndex = 0;
            txtContact.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAddress.Clear();
            txtNotes.Clear();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            dgvDonors.ClearSelection();
            dgvHistory.DataSource = null;
            ClearCard();
            txtName.Focus();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Перевірка введених даних
            if (txtName.Text.Trim() == "") { Ui.Warning("Вкажіть назву організації або ПІБ донора."); return; }
            if (!Check.Phone(txtPhone.Text)) { Ui.Warning("Телефон має містити 10–15 цифр."); return; }
            if (!Check.Email(txtEmail.Text)) { Ui.Warning("Невірний формат email."); return; }

            string sql = donorId == 0
                ? @"INSERT INTO donors (name, donor_type, contact_person, phone, email, address, notes, registration_date)
                    VALUES (@name, @type, @contact, @phone, @email, @address, @notes, CURDATE())"
                : @"UPDATE donors SET name = @name, donor_type = @type, contact_person = @contact, phone = @phone,
                        email = @email, address = @address, notes = @notes
                    WHERE id = @id";
            try
            {
                Db.Execute(sql, Db.P("@name", txtName.Text.Trim()), Db.P("@type", cmbType.Text),
                    Db.P("@contact", txtContact.Text.Trim()), Db.P("@phone", txtPhone.Text.Trim()),
                    Db.P("@email", txtEmail.Text.Trim()), Db.P("@address", txtAddress.Text.Trim()),
                    Db.P("@notes", txtNotes.Text.Trim()), Db.P("@id", donorId));
                Ui.Info("Дані донора збережено.");
                LoadDonors();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (donorId == 0) { Ui.Warning("Виберіть донора в таблиці."); return; }
            if (!Ui.Confirm("Видалити донора «" + txtName.Text + "»?")) return;
            try
            {
                Db.Execute("DELETE FROM donors WHERE id = @id", Db.P("@id", donorId));
                ClearCard();
                LoadDonors();
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);   // 1451 — від донора вже надходили вантажі
            }
        }
    }
}
