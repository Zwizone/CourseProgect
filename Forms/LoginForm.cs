using HabitTracker.Services;

namespace HabitTracker.Forms;

public partial class LoginForm : Form
{
    private readonly AuthService _authService = new();

    public LoginForm()
    {
        InitializeComponent();

        PasswordTextBox.UseSystemPasswordChar = true;
        this.AcceptButton = LoginButton;
    }

    private async void btnLogin_Click(object sender, EventArgs e)
    {
        SetControlsEnabled(false);

        try
        {
            var (success, message) = await _authService.LoginAsync(LoginTextBox.Text, PasswordTextBox.Text);

            if (!success)
            {
                MessageBox.Show(message, "Ошибка входа", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            OpenMainForm();
        }
        finally
        {
            SetControlsEnabled(true);
        }
    }

    private async void btnRegister_Click(object sender, EventArgs e)
    {
        SetControlsEnabled(false);

        try
        {
            var (success, message) = await _authService.RegisterAsync(LoginTextBox.Text, PasswordTextBox.Text);

            if (!success)
            {
                MessageBox.Show(message, "Ошибка регистрации", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show(message, "Успех", MessageBoxButtons.OK, MessageBoxIcon.Information);
            PasswordTextBox.Clear();
            PasswordTextBox.Focus();
        }
        finally
        {
            SetControlsEnabled(true);
        }
    }

    private void btnGuest_Click(object sender, EventArgs e)
    {
        _authService.LoginAsGuest();
        OpenMainForm();
    }

    private void OpenMainForm()
    {
        var mainForm = new MainForm();
        mainForm.FormClosed += (_, _) =>
        {
            if (SessionManager.CurrentUser is null)
            {
                PasswordTextBox.Clear();
                this.Show();
            }
            else
            {
                Application.Exit();
            }
        };

        this.Hide();
        mainForm.Show();
    }

    private void SetControlsEnabled(bool isEnabled)
    {
        LoginTextBox.Enabled = isEnabled;
        PasswordTextBox.Enabled = isEnabled;
        LoginButton.Enabled = isEnabled;
        RegisterButton.Enabled = isEnabled;
        GuestButton.Enabled = isEnabled;
        Cursor = isEnabled ? Cursors.Default : Cursors.WaitCursor;
    }
}
