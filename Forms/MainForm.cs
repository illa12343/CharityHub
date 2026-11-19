using CharityHub.Services;

namespace CharityHub.Forms
{
    /// <summary>
    /// Головне вікно: зліва меню, праворуч робоча область.
    /// Кожен розділ — окрема форма, яка відкривається всередині панелі pnlContent.
    /// </summary>
    public partial class MainForm : Form
    {
        private Form currentForm;   // розділ, відкритий зараз

        /// <summary>true, якщо натиснули «Вийти з облікового запису» (тоді знову з'явиться вікно входу).</summary>
        public bool LogoutPressed { get; private set; }

        public MainForm()
        {
            InitializeComponent();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            lblUser.Text = AuthService.CurrentUser.FullName + "  •  " + AuthService.CurrentUser.RoleName;
            OpenForm(new DashboardForm(), "Головна панель", btnDashboard);
        }

        /// <summary>Відкриває форму розділу в робочій області замість попередньої.</summary>
        private void OpenForm(Form form, string title, Button menuButton)
        {
            if (currentForm != null) currentForm.Close();

            currentForm = form;
            form.TopLevel = false;                        // форма стає частиною панелі
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            pnlContent.Controls.Add(form);
            form.Show();

            lblPageTitle.Text = title;

            // Підсвічуємо вибраний пункт меню
            foreach (Control control in pnlMenu.Controls)
                if (control is Button && control != btnLogout) control.BackColor = Ui.Navy;
            menuButton.BackColor = Ui.Teal;
        }

        private void btnDashboard_Click(object sender, EventArgs e) => OpenForm(new DashboardForm(), "Головна панель", btnDashboard);
        private void btnRecipients_Click(object sender, EventArgs e) => OpenForm(new RecipientsForm(), "Отримувачі допомоги", btnRecipients);
        private void btnDonors_Click(object sender, EventArgs e) => OpenForm(new DonorsForm(), "Донори", btnDonors);
        private void btnVolunteers_Click(object sender, EventArgs e) => OpenForm(new VolunteersForm(), "Волонтери, проєкти та години", btnVolunteers);
        private void btnWarehouse_Click(object sender, EventArgs e) => OpenForm(new WarehouseForm(), "Склад і прийом вантажу", btnWarehouse);
        private void btnKits_Click(object sender, EventArgs e) => OpenForm(new KitsForm(), "Гуманітарні набори", btnKits);
        private void btnIssuance_Click(object sender, EventArgs e) => OpenForm(new IssuanceForm(), "Видача допомоги", btnIssuance);
        private void btnReports_Click(object sender, EventArgs e) => OpenForm(new ReportsForm(), "Звіти Excel", btnReports);

        private void btnLogout_Click(object sender, EventArgs e)
        {
            LogoutPressed = true;
            Close();
        }
    }
}
