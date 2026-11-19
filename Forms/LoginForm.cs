using CharityHub.Services;

namespace CharityHub.Forms
{
    /// <summary>Вікно входу. Логін і пароль перевіряє AuthService.</summary>
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            // Логотип лежить у папці Resources поруч із програмою
            string logo = Path.Combine(AppContext.BaseDirectory, "Resources", "logo.png");
            if (File.Exists(logo)) picLogo.Image = Image.FromFile(logo);
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                AuthService.Login(txtLogin.Text, txtPassword.Text);
                DialogResult = DialogResult.OK;   // Program.cs відкриє головне вікно
            }
            catch (Exception ex)
            {
                Ui.ShowError(ex);
                txtPassword.Clear();
                txtPassword.Focus();
            }
        }
    }
}
