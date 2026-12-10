using HabitTracker.Services;
using System.Runtime.InteropServices;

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

    private async void LoginButton_Click(object sender, EventArgs e)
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

    private async void RegisterButton_Click(object sender, EventArgs e)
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

    private void GuestButton_Click(object sender, EventArgs e)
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
    private const int WM_NCCALCSIZE = 0x0083;

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left, Top, Right, Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NCCALCSIZE_PARAMS
    {
        public RECT rgrc0, rgrc1, rgrc2;
        public IntPtr lppos;
    }

    protected override void WndProc(ref Message m)
    {
        if (m.Msg == WM_NCCALCSIZE && m.WParam != IntPtr.Zero)
        {
            var nccsp = (NCCALCSIZE_PARAMS)Marshal.PtrToStructure(m.LParam, typeof(NCCALCSIZE_PARAMS));

            // Оставляем только верхний отступ (заголовок окна),
            // а левую, правую и нижнюю границы не сдвигаем
            nccsp.rgrc0.Top += SystemInformation.CaptionHeight + SystemInformation.FrameBorderSize.Height;

            Marshal.StructureToPtr(nccsp, m.LParam, false);
            m.Result = IntPtr.Zero;
            return;
        }

        base.WndProc(ref m);
    }
}
