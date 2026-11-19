using System.Data;
using System.Diagnostics;
using CharityHub.Data;
using CharityHub.Services;

namespace CharityHub.Forms
{
    /// <summary>
    /// Документи та фото одного отримувача (recipientId) або однієї видачі (issuanceId).
    /// Файл зберігається в базі в полі LONGBLOB як масив байтів.
    /// Скан-копії документів (персональні дані) може відкривати лише адміністратор.
    /// </summary>
    public partial class DocumentsForm : Form
    {
        private readonly int recipientId;
        private readonly int issuanceId;

        public DocumentsForm(int recipientId, int issuanceId)
        {
            InitializeComponent();
            Ui.SetupGrid(dgvDocuments);
            this.recipientId = recipientId;
            this.issuanceId = issuanceId;
        }

        private void DocumentsForm_Load(object sender, EventArgs e)
        {
            cmbDocType.SelectedIndex = issuanceId > 0 ? 2 : 0;
            btnDelete.Enabled = AuthService.IsAdmin;
            LoadDocuments();
        }

        private void LoadDocuments()
        {
            // Список без самих файлів (file_data не читаємо — це швидше)
            dgvDocuments.DataSource = Db.GetTable(
                @"SELECT id, doc_type AS `Тип`, file_name AS `Файл`, uploaded_at AS `Завантажено`
                  FROM documents
                  WHERE (@recipient > 0 AND recipient_id = @recipient) OR (@issuance > 0 AND issuance_id = @issuance)
                  ORDER BY uploaded_at DESC",
                Db.P("@recipient", recipientId), Db.P("@issuance", issuanceId));
        }

        /// <summary>Читає файл із бази. Перевіряє доступ: скани документів — лише для адміністратора.</summary>
        private DataRow GetSelectedFile()
        {
            int id = Ui.SelectedId(dgvDocuments);
            if (id == 0) return null;
            DataRow row = Db.GetTable("SELECT * FROM documents WHERE id = @id", Db.P("@id", id)).Rows[0];
            if (row["doc_type"].ToString() == "Скан документа" && !AuthService.IsAdmin)
                return null;
            return row;
        }

        /// <summary>При виборі файлу показуємо зображення в PictureBox.</summary>
        private void dgvDocuments_SelectionChanged(object sender, EventArgs e)
        {
            picPreview.Image = null;
            try
            {
                DataRow row = GetSelectedFile();
                if (row != null && FileService.IsImage(row["file_name"].ToString()))
                    picPreview.Image = FileService.ToImage((byte[])row["file_data"]);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        private void btnUpload_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = FileService.DialogFilter;
                if (dialog.ShowDialog() != DialogResult.OK) return;
                try
                {
                    byte[] data = FileService.ReadFile(dialog.FileName);   // перевірка типу і розміру
                    Db.Execute(@"INSERT INTO documents (recipient_id, issuance_id, doc_type, file_name, file_data, user_id)
                                 VALUES (@recipient, @issuance, @type, @name, @data, @user)",
                        Db.P("@recipient", recipientId > 0 ? (object)recipientId : null),
                        Db.P("@issuance", issuanceId > 0 ? (object)issuanceId : null),
                        Db.P("@type", cmbDocType.Text), Db.P("@name", Path.GetFileName(dialog.FileName)),
                        Db.P("@data", data), Db.P("@user", AuthService.CurrentUser.Id));
                    LoadDocuments();
                }
                catch (Exception ex)
                {
                    Ui.ShowError(ex);
                }
            }
        }

        /// <summary>Відкриває файл (наприклад, PDF) стандартною програмою Windows через тимчасову копію.</summary>
        private void btnOpen_Click(object sender, EventArgs e)
        {
            DataRow row = GetSelectedFile();
            if (row == null) { Ui.Warning("Виберіть файл. Скан-копії документів може відкривати лише адміністратор."); return; }

            string path = Path.Combine(Path.GetTempPath(), row["file_name"].ToString());
            File.WriteAllBytes(path, (byte[])row["file_data"]);
            Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            int id = Ui.SelectedId(dgvDocuments);
            if (id == 0 || !Ui.Confirm("Видалити вибраний файл?")) return;
            Db.Execute("DELETE FROM documents WHERE id = @id", Db.P("@id", id));
            LoadDocuments();
        }
    }
}
