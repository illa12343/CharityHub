using System.Data;
using MySqlConnector;

namespace CharityHub.Forms
{
    /// <summary>
    /// Невеликі спільні методи для всіх форм: оформлення таблиць, повідомлення,
    /// обробка помилок і заповнення ComboBox. Щоб не повторювати той самий код у кожній формі.
    /// </summary>
    public static class Ui
    {
        public static readonly Color Navy = Color.FromArgb(30, 42, 58);
        public static readonly Color Teal = Color.FromArgb(22, 160, 133);
        public static readonly Color Red = Color.FromArgb(192, 57, 43);

        /// <summary>Однаковий вигляд усіх таблиць DataGridView. Стовпець id приховується.</summary>
        public static void SetupGrid(DataGridView grid)
        {
            grid.ReadOnly = true;
            grid.AllowUserToAddRows = false;
            grid.RowHeadersVisible = false;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.BackgroundColor = Color.White;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersDefaultCellStyle.BackColor = Navy;
            grid.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            grid.DefaultCellStyle.SelectionBackColor = Teal;
            grid.DataBindingComplete += (sender, e) =>
            {
                if (grid.Columns.Contains("id")) grid.Columns["id"].Visible = false;
            };
        }

        /// <summary>id виділеного рядка таблиці або 0, якщо нічого не вибрано.</summary>
        public static int SelectedId(DataGridView grid)
        {
            if (grid.CurrentRow == null) return 0;
            return Convert.ToInt32(grid.CurrentRow.Cells["id"].Value);
        }

        /// <summary>Заповнює ComboBox даними з таблиці, у якій є стовпці id і name.</summary>
        public static void FillCombo(ComboBox combo, DataTable table)
        {
            combo.DisplayMember = "name";   // що бачить користувач
            combo.ValueMember = "id";       // що отримує програма
            combo.DataSource = table;
        }

        /// <summary>Вибраний id у ComboBox або 0.</summary>
        public static int ComboId(ComboBox combo)
        {
            return combo.SelectedValue == null ? 0 : Convert.ToInt32(combo.SelectedValue);
        }

        public static void Info(string text)
        {
            MessageBox.Show(text, "Charity Hub", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        public static void Warning(string text)
        {
            MessageBox.Show(text, "Charity Hub", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        public static bool Confirm(string text)
        {
            return MessageBox.Show(text, "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        /// <summary>
        /// Показує помилку зрозумілою мовою.
        /// Помилки бази даних розпізнаються за кодом MySQL, інші — показуються текстом винятку
        /// (так виводяться порушення правил: нестача товару, блокування 30 днів тощо).
        /// </summary>
        public static void ShowError(Exception ex)
        {
            if (ex is MySqlException db)
            {
                if (db.Number == 1451)
                    Warning("Запис неможливо видалити: він використовується в інших даних (історія видач, складу або годин).");
                else if (db.Number == 1062)
                    Warning("Такий запис уже існує (повторюється ІПН, номер документа або назва).");
                else if (db.Number == 1153)
                    Warning("Файл завеликий для сервера MySQL. Збільште max_allowed_packet у my.ini (див. інструкцію).");
                else
                    MessageBox.Show("Помилка бази даних:\n" + db.Message, "Charity Hub", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            Warning(ex.Message);
        }
    }
}
