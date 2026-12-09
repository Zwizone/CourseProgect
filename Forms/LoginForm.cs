using HabitTracker.Services;

namespace HabitTracker.Forms;

/// <summary>
/// Форма авторизации, регистрации и входа в гостевой режим.
/// </summary>
public partial class LoginForm : Form
{
    private readonly AuthService _authService = new();

    public LoginForm()
    {
        InitializeComponent();

        // Настраиваем поведение полей и кнопок по умолчанию
        PasswordTextBox.UseSystemPasswordChar = true;
        this.AcceptButton = LoginButton; // Вход по нажатию Enter
    }

    /// <summary>
    /// Обработчик кнопки "Войти".
    /// </summary>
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

    /// <summary>
    /// Обработчик кнопки "Регистрация".
    /// </summary>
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

    /// <summary>
    /// Обработчик кнопки "Войти как гость" (демо-режим без записи в БД).
    /// </summary>
    private void btnGuest_Click(object sender, EventArgs e)
    {
        _authService.LoginAsGuest();
        OpenMainForm();
    }

    /// <summary>
    /// Открывает главную форму и скрывает окно авторизации.
    /// При закрытии MainForm (например, по кнопке "Выйти из аккаунта") снова показывает LoginForm.
    /// </summary>
    private void OpenMainForm()
    {
        var mainForm = new MainForm();
        mainForm.FormClosed += (_, _) =>
        {
            // Если пользователь просто вышел из аккаунта — возвращаем форму входа
            if (SessionManager.CurrentUser is null)
            {
                PasswordTextBox.Clear();
                this.Show();
            }
            else
            {
                // Если закрыли само приложение крестиком — завершаем процесс
                Application.Exit();
            }
        };

        this.Hide();
        mainForm.Show();
    }

    /// <summary>
    /// Блокирует или разблокирует элементы формы на время асинхронного запроса к БД.
    /// </summary>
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
