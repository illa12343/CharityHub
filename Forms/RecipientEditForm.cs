using System.Data;
using CharityHub.Data;
using CharityHub.Models;
using CharityHub.Services;

namespace CharityHub.Forms
{
    /// <summary>
    /// Картка отримувача: додавання (id = 0) або редагування (id > 0).
    /// Порядок збереження: поля → об'єкт Recipient → Validate() → INSERT або UPDATE.
    /// </summary>
    public partial class RecipientEditForm : Form
    {
        private readonly int recipientId;
        private string realIpn;        // справжній ІПН, коли працівнику показано маску

        public RecipientEditForm(int id)
        {
            InitializeComponent();
            recipientId = id;
        }

        private void RecipientEditForm_Load(object sender, EventArgs e)
        {
            dtpBirthDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);   // не пізніше кінця сьогоднішнього дня
            dtpRegDate.MaxDate = DateTime.Today.AddDays(1).AddSeconds(-1);   // не пізніше кінця сьогоднішнього дня

            if (recipientId == 0)
            {
                Text = "Новий отримувач";
                dtpBirthDate.Value = DateTime.Today.AddYears(-30);
                cmbDocType.SelectedIndex = 1;
                return;
            }

            Text = "Редагування отримувача";
            DataRow row = Db.GetTable("SELECT * FROM recipients WHERE id = @id", Db.P("@id", recipientId)).Rows[0];
            txtLastName.Text = row["last_name"].ToString();
            txtFirstName.Text = row["first_name"].ToString();
            txtMiddleName.Text = row["middle_name"].ToString();
            dtpBirthDate.Value = Convert.ToDateTime(row["birth_date"]);
            cmbDocType.Text = row["document_type"].ToString();
            txtDocNumber.Text = row["document_number"].ToString();
            txtPhone.Text = row["phone"].ToString();
            txtAddress.Text = row["address"].ToString();
            chkIdp.Checked = Convert.ToBoolean(row["is_idp"]);
            nudChildren.Value = Convert.ToInt32(row["children_count"]);
            chkUnder3.Checked = Convert.ToBoolean(row["has_child_under3"]);
            cmbCategory.Text = row["category"].ToString();
            dtpRegDate.Value = Convert.ToDateTime(row["registration_date"]);
            txtNotes.Text = row["notes"].ToString();

            // Працівнику ІПН показується замаскованим і не редагується
            realIpn = row["ipn"].ToString();
            if (!AuthService.IsAdmin && realIpn.Length == 10)
            {
                txtIpn.Text = "******" + realIpn.Substring(6);
                txtIpn.ReadOnly = true;
            }
            else
            {
                txtIpn.Text = realIpn;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Recipient r = new Recipient
            {
                LastName = txtLastName.Text.Trim(),
                FirstName = txtFirstName.Text.Trim(),
                MiddleName = txtMiddleName.Text.Trim(),
                BirthDate = dtpBirthDate.Value.Date,
                Ipn = txtIpn.ReadOnly ? realIpn : txtIpn.Text.Trim(),
                DocumentType = cmbDocType.Text,
                DocumentNumber = txtDocNumber.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                IsIdp = chkIdp.Checked,
                ChildrenCount = (int)nudChildren.Value,
                HasChildUnder3 = chkUnder3.Checked,
                Category = cmbCategory.Text,
                RegistrationDate = dtpRegDate.Value.Date,
                Notes = txtNotes.Text.Trim()
            };

            string error = r.Validate();
            if (error != null) { Ui.Warning(error); return; }

            string sql = recipientId == 0
                ? @"INSERT INTO recipients (last_name, first_name, middle_name, birth_date, ipn, document_type, document_number,
                        phone, address, is_idp, children_count, has_child_under3, category, registration_date, notes)
                    VALUES (@last, @first, @middle, @birth, @ipn, @doctype, @docnum,
                        @phone, @address, @idp, @children, @under3, @category, @regdate, @notes)"
                : @"UPDATE recipients SET last_name = @last, first_name = @first, middle_name = @middle, birth_date = @birth,
                        ipn = @ipn, document_type = @doctype, document_number = @docnum, phone = @phone, address = @address,
                        is_idp = @idp, children_count = @children, has_child_under3 = @under3, category = @category,
                        registration_date = @regdate, notes = @notes
                    WHERE id = @id";
            try
            {
                Db.Execute(sql,
                    Db.P("@last", r.LastName), Db.P("@first", r.FirstName), Db.P("@middle", r.MiddleName),
                    Db.P("@birth", r.BirthDate), Db.P("@ipn", r.Ipn == "" ? null : r.Ipn),   // порожній ІПН → NULL
                    Db.P("@doctype", r.DocumentType), Db.P("@docnum", r.DocumentNumber), Db.P("@phone", r.Phone),
                    Db.P("@address", r.Address), Db.P("@idp", r.IsIdp), Db.P("@children", r.ChildrenCount),
                    Db.P("@under3", r.HasChildUnder3), Db.P("@category", r.Category),
                    Db.P("@regdate", r.RegistrationDate), Db.P("@notes", r.Notes), Db.P("@id", recipientId));
                DialogResult = DialogResult.OK;
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);   // помилка 1062 — такий ІПН або документ уже є
            }
        }
    }
}
