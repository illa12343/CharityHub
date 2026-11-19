using System.Data;
using CharityHub.Data;

namespace CharityHub.Forms
{
    /// <summary>Головна панель: основні показники фонду, останні видачі і товари з низьким залишком.</summary>
    public partial class DashboardForm : Form
    {
        public DashboardForm()
        {
            InitializeComponent();
            Ui.SetupGrid(dgvRecent);
            Ui.SetupGrid(dgvLowStock);
        }

        private void DashboardForm_Load(object sender, EventArgs e)
        {
            try
            {
                // Кожен показник — простий запит COUNT або SUM
                lblRecipients.Text = "Отримувачі\n" + Db.GetValue("SELECT COUNT(*) FROM recipients");
                lblVolunteers.Text = "Волонтери\n" + Db.GetValue("SELECT COUNT(*) FROM volunteers WHERE status = 'Активний'");
                lblDonors.Text = "Донори\n" + Db.GetValue("SELECT COUNT(*) FROM donors");
                lblProducts.Text = "Товари на складі\n" + Db.GetValue("SELECT COUNT(*) FROM products WHERE quantity > 0");
                lblIssued.Text = "Видано за місяць\n" + Db.GetValue(
                    @"SELECT IFNULL(SUM(quantity), 0) FROM issuances
                      WHERE YEAR(issue_date) = YEAR(CURDATE()) AND MONTH(issue_date) = MONTH(CURDATE())");
                lblProjects.Text = "Активні проєкти\n" + Db.GetValue("SELECT COUNT(*) FROM projects WHERE status = 'Активний'");

                dgvRecent.DataSource = Db.GetTable(
                    @"SELECT i.issue_date AS `Дата`, CONCAT(r.last_name, ' ', r.first_name) AS `Отримувач`,
                             k.name AS `Набір`, i.quantity AS `К-сть`
                      FROM issuances i
                      JOIN recipients r ON r.id = i.recipient_id
                      JOIN kits k ON k.id = i.kit_id
                      ORDER BY i.issue_date DESC, i.id DESC LIMIT 10");

                dgvLowStock.DataSource = Db.GetTable(
                    @"SELECT name AS `Товар`, quantity AS `Залишок`, min_quantity AS `Мінімум`, unit AS `Од.`
                      FROM products WHERE quantity <= min_quantity ORDER BY name");
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }
    }
}
