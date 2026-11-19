using System.Diagnostics;
using CharityHub.Services;

namespace CharityHub.Forms
{
    /// <summary>
    /// Звіти: вибір періоду, перегляд підсумкових показників і експорт у Excel.
    /// Сам файл створює ReportService (бібліотека ClosedXML).
    /// </summary>
    public partial class ReportsForm : Form
    {
        public ReportsForm()
        {
            InitializeComponent();
            Ui.SetupGrid(dgvSummary);
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            dtpFrom.Value = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);   // початок місяця
            dtpTo.Value = DateTime.Today;
            btnShow_Click(sender, e);
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            try
            {
                dgvSummary.DataSource = ReportService.GetSummary(dtpFrom.Value, dtpTo.Value);
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
            }
        }

        /// <summary>Користувач вибирає папку → створюється файл .xlsx → він одразу відкривається.</summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            using (FolderBrowserDialog dialog = new FolderBrowserDialog())
            {
                dialog.Description = "Виберіть папку для збереження звіту";
                if (dialog.ShowDialog() != DialogResult.OK) return;
                try
                {
                    string path = ReportService.CreateReport(dtpFrom.Value, dtpTo.Value, dialog.SelectedPath);
                    Process.Start(new ProcessStartInfo(path) { UseShellExecute = true });
                }
                catch (Exception ex)
                {
                    Ui.ShowError(ex);
                }
            }
        }
    }
}
