using HabitTracker.Services;

namespace HabitTracker.Forms;

/// <summary>
/// Главная форма приложения с трекером привычек, аналитикой, достижениями и админ-панелью.
/// </summary>
public partial class MainForm : Form
{
    public MainForm()
    {
        InitializeComponent();
    }

    /// <summary>
    /// Событие загрузки главной формы: применяем ролевую модель и загружаем данные.
    /// </summary>
    private void MainForm_Load(object sender, EventArgs e)
    {
        // Защита от запуска формы без активной сессии
        if (SessionManager.CurrentUser is null)
        {
            MessageBox.Show("Сессия не найдена. Выполните вход.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            Close();
            return;
        }

        ApplyRolePermissions();
    }

    /// <summary>
    /// Настраивает видимость и доступность вкладок, кнопок и индикаторов в зависимости от роли пользователя.
    /// </summary>
    private void ApplyRolePermissions()
    {
        var user = SessionManager.CurrentUser!;
        string roleName = user.Role?.Name ?? "Guest";

        // Отображаем информацию о текущем пользователе в шапке или статус-баре
        UserInfoLabel.Text = $"Пользователь: {user.Login} | Роль: {roleName}";

        // 1. Настройка вкладки "Администрирование" (доступна ТОЛЬКО для Admin)
        if (SessionManager.IsAdmin)
        {
            if (!MainTabControl.TabPages.Contains(AdminTabPage))
            {
                MainTabControl.TabPages.Add(AdminTabPage);
            }
        }
        else
        {
            // В WinForms вкладку нужно именно удалять из коллекции TabPages, чтобы скрыть её
            if (MainTabControl.TabPages.Contains(AdminTabPage))
            {
                MainTabControl.TabPages.Remove(AdminTabPage);
            }
        }

        // 2. Ограничения для гостевого режима (Guest)
        if (SessionManager.IsGuest)
        {
            GuestWarningLabel.Visible = true;
            GuestWarningLabel.Text = "Демо-режим: данные хранятся только в памяти и не сохраняются в БД.";

            // Блокируем кнопки, требующие записи или синхронизации с MySQL
            SaveToDbButton.Enabled = false;

            // Внутри гостевой сессии пользователь может добавлять привычки и тестировать срывы в памяти,
            // но при попытке сохранить изменения в БД или открыть облачный профиль кнопки заблокированы.
        }
        else
        {
            GuestWarningLabel.Visible = false;
            SaveToDbButton.Enabled = true;
        }
    }

    /// <summary>
    /// Обработчик кнопки/пункта меню "Выйти из аккаунта".
    /// </summary>
    private void btnLogout_Click(object sender, EventArgs e)
    {
        var result = MessageBox.Show(
            SessionManager.IsGuest
                ? "Выйти из демо-режима? Все несохраненные данные будут очищены."
                : "Вы действительно хотите выйти из учетной записи?",
            "Подтверждение выхода",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (result == DialogResult.Yes)
        {
            SessionManager.Logout();
            this.Close(); // Сработает событие FormClosed в LoginForm и вернет окно входа
        }
    }
}
