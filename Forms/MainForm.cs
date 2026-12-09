using HabitTracker.Services;

namespace HabitTracker.Forms;

/// <summary>
/// Главная форма приложения с трекером привычек, аналитикой, достижениями и админ-панелью.
/// </summary>
public partial class MainForm : Form
{
    private readonly HabitService _habitService = new();
    private readonly AchievementService _achievementService = new();

    // Таймер для ежечасных мотивационных уведомлений и фоновой проверки достижений
    private readonly System.Windows.Forms.Timer _motivationTimer = new();

    // Флаг для отличия сворачивания в трей от реального закрытия формы (например, при выходе из аккаунта)
    private bool _isExplicitExit = false;

    public MainForm()
    {
        InitializeComponent();
        SetupTrayAndTimer();
        BindButtonEvents();
    }

    /// <summary>
    /// Привязывает обработчики нажатий к кнопкам интерфейса.
    /// </summary>
    private void BindButtonEvents()
    {
        AddHabitButton.Click += btnAddHabit_Click;
        RelapseButton.Click += btnRelapse_Click;
        DeleteHabitButton.Click += btnDeleteHabit_Click;
        SaveToDbButton.Click += async (_, _) => await RefreshAllDataAsync(showSyncNotification: true);
    }

    /// <summary>
    /// Событие загрузки главной формы: применяем ролевую модель и загружаем данные.
    /// </summary>
    private async void MainForm_Load(object sender, EventArgs e)
    {
        if (SessionManager.CurrentUser is null)
        {
            MessageBox.Show("Сессия не найдена. Выполните вход.", "Ошибка доступа", MessageBoxButtons.OK, MessageBoxIcon.Error);
            _isExplicitExit = true;
            Close();
            return;
        }

        ApplyRolePermissions();
        await RefreshAllDataAsync();
    }

    /// <summary>
    /// Настраивает видимость и доступность вкладок и кнопок в зависимости от роли пользователя.
    /// </summary>
    private void ApplyRolePermissions()
    {
        var user = SessionManager.CurrentUser!;
        string roleName = user.Role?.Name ?? "Guest";

        UserInfoLabel.Text = $"Пользователь: {user.Login} | Роль: {roleName}";

        // 1. Вкладка "Администрирование" видна ТОЛЬКО для Admin
        if (SessionManager.IsAdmin)
        {
            if (!MainTabControl.TabPages.Contains(AdminTabPage))
                MainTabControl.TabPages.Add(AdminTabPage);
        }
        else
        {
            if (MainTabControl.TabPages.Contains(AdminTabPage))
                MainTabControl.TabPages.Remove(AdminTabPage);
        }

        // 2. Ограничения для гостевого режима (Guest)
        if (SessionManager.IsGuest)
        {
            GuestWarningLabel.Visible = true;
            GuestWarningLabel.Text = "Демо-режим: данные хранятся только в памяти и не сохраняются в БД.";
            SaveToDbButton.Enabled = false;
        }
        else
        {
            GuestWarningLabel.Visible = false;
            SaveToDbButton.Enabled = true;
        }
    }

    /// <summary>
    /// Загружает привычки, проверяет достижения и обновляет таблицы и счетчики на форме.
    /// </summary>
    private async Task RefreshAllDataAsync(bool showSyncNotification = false)
    {
        var habits = await _habitService.GetUserHabitsAsync();

        // Отображаем привычки в таблице DataGridView
        HabitsDataGridView.DataSource = habits.Select(h => new
        {
            h.Id,
            Привычка = h.Name,
            Дата_начала = h.StartDate.ToString("dd.MM.yyyy HH:mm"),
            Дней_без_привычки = h.DaysClean,
            Сэкономлено_руб = $"{h.MoneySaved:N2} ₽",
            Сэкономлено_мин = $"{h.MinutesSaved} мин.",
            Всего_срывов = h.Relapses.Count
        }).ToList();

        if (HabitsDataGridView.Columns["Id"] is not null)
            HabitsDataGridView.Columns["Id"]!.Visible = false;

        // Обновляем суммарную статистику в шапке вкладки
        var (totalMoney, totalHours) = await _habitService.CalculateTotalSavingsAsync();
        SummaryStatsLabel.Text = $"Сэкономлено всего: {totalMoney:N2} руб. | {totalHours:N1} ч.";

        // Проверяем новые достижения и обновляем таблицу наград
        var newAchievements = await _achievementService.CheckAndUnlockAchievementsAsync(habits);
        if (newAchievements.Count > 0)
        {
            var latest = newAchievements.First();
            MainNotifyIcon.ShowBalloonTip(
                5000,
                $"🏆 Новое достижение: {latest.Title}",
                latest.Description,
                ToolTipIcon.Info);
        }

        var allAchievements = await _achievementService.GetUserAchievementsAsync();
        AchievementsDataGridView.DataSource = allAchievements.Select(a => new
        {
            Награда = a.Title,
            Описание = a.Description,
            Дата_получения = a.UnlockedAt.ToString("dd.MM.yyyy HH:mm")
        }).ToList();

        if (showSyncNotification)
        {
            MessageBox.Show("Данные успешно синхронизированы с базой данных!", "Синхронизация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    #region Обработчики кнопок управления привычками

    /// <summary>
    /// Добавление новой привычки через диалоговое окно.
    /// </summary>
    private async void btnAddHabit_Click(object? sender, EventArgs e)
    {
        var (confirmed, name, cost, minutes) = ShowAddHabitDialog();
        if (!confirmed)
            return;

        var (success, message) = await _habitService.AddHabitAsync(name, cost, minutes);
        if (!success)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        await RefreshAllDataAsync();
    }

    /// <summary>
    /// Фиксация срыва по выбранной привычке с вводом причины.
    /// </summary>
    private async void btnRelapse_Click(object? sender, EventArgs e)
    {
        if (HabitsDataGridView.CurrentRow?.Cells["Id"].Value is not int habitId)
        {
            MessageBox.Show("Выберите привычку в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string habitName = HabitsDataGridView.CurrentRow.Cells["Привычка"].Value?.ToString() ?? "привычке";
        var (confirmed, reason) = ShowRelapseDialog(habitName);
        if (!confirmed)
            return;

        var (success, message) = await _habitService.RecordRelapseAsync(habitId, reason);
        MessageBox.Show(message, success ? "Срыв зафиксирован" : "Ошибка", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (success)
            await RefreshAllDataAsync();
    }

    /// <summary>
    /// Удаление выбранной привычки.
    /// </summary>
    private async void btnDeleteHabit_Click(object? sender, EventArgs e)
    {
        if (HabitsDataGridView.CurrentRow?.Cells["Id"].Value is not int habitId)
        {
            MessageBox.Show("Выберите привычку для удаления.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var confirm = MessageBox.Show("Удалить выбранную привычку и всю историю её срывов?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes)
            return;

        var (success, message) = await _habitService.DeleteHabitAsync(habitId);
        if (success)
            await RefreshAllDataAsync();
        else
            MessageBox.Show(message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    #endregion

    #region Системный трей (NotifyIcon) и ежечасный таймер

    private void SetupTrayAndTimer()
    {
        var trayMenu = new ContextMenuStrip();
        trayMenu.Items.Add("Развернуть окно", null, (_, _) => RestoreFromTray());
        trayMenu.Items.Add("Показать мотивацию сейчас", null, async (_, _) => await CheckAchievementsOrMotivateAsync());
        trayMenu.Items.Add(new ToolStripSeparator());
        trayMenu.Items.Add("Закрыть программу", null, (_, _) =>
        {
            _isExplicitExit = true;
            MainNotifyIcon.Visible = false;
            Application.Exit();
        });

        MainNotifyIcon.ContextMenuStrip = trayMenu;
        MainNotifyIcon.DoubleClick += (_, _) => RestoreFromTray();

        // Таймер срабатывает 1 раз в час (3 600 000 мс)
        _motivationTimer.Interval = 3_600_000;
        _motivationTimer.Tick += async (_, _) => await CheckAchievementsOrMotivateAsync();
        _motivationTimer.Start();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (!_isExplicitExit && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            HideToTray();
            return;
        }

        _motivationTimer.Stop();
        _motivationTimer.Dispose();
        MainNotifyIcon.Visible = false;
        base.OnFormClosing(e);
    }

    private void HideToTray()
    {
        this.Hide();
        MainNotifyIcon.ShowBalloonTip(
            3000,
            "Трекер привычек работает в фоне",
            "Приложение свернуто в трей. Нажмите дважды по иконке, чтобы открыть.",
            ToolTipIcon.Info);
    }

    private void RestoreFromTray()
    {
        this.Show();
        this.WindowState = FormWindowState.Normal;
        this.Activate();
    }

    private async Task CheckAchievementsOrMotivateAsync()
    {
        if (SessionManager.CurrentUser is null)
            return;

        var habits = await _habitService.GetUserHabitsAsync();
        var newAchievements = await _achievementService.CheckAndUnlockAchievementsAsync(habits);

        if (newAchievements.Count > 0)
        {
            var latest = newAchievements.First();
            MainNotifyIcon.ShowBalloonTip(5000, $"🏆 Новое достижение: {latest.Title}", latest.Description, ToolTipIcon.Info);
        }
        else
        {
            string quote = _achievementService.GetRandomQuote();
            MainNotifyIcon.ShowBalloonTip(5000, "💪 Минутка мотивации", quote, ToolTipIcon.None);
        }
    }
    /// 
    /// Кнопка выхода из аккаунта (возврат на LoginForm).
    /// 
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
            _isExplicitExit = true;
            SessionManager.Logout();
            this.Close();
        }
    }
    #endregion
    #region Вспомогательные диалоговые окна
    private static (bool Confirmed, string Name, decimal Cost, int Minutes) ShowAddHabitDialog()
    {
        using var form = new Form
        {
            Text = "Новая привычка",
            ClientSize = new Size(340, 225),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false
        };
        var lblName = new Label { Text = "Название привычки:", Left = 20, Top = 15, AutoSize = true };
        var txtName = new TextBox { Left = 20, Top = 38, Width = 300 };
        var lblCost = new Label { Text = "Затраты денег в день (руб.):", Left = 20, Top = 72, AutoSize = true };
        var numCost = new NumericUpDown { Left = 20, Top = 95, Width = 140, Maximum = 100000, DecimalPlaces = 2 };
        var lblMin = new Label { Text = "Минут в день:", Left = 180, Top = 72, AutoSize = true };
        var numMin = new NumericUpDown { Left = 180, Top = 95, Width = 140, Maximum = 1440 };
        var btnOk = new Button { Text = "Добавить", DialogResult = DialogResult.OK, Left = 155, Top = 155, Width = 80, Height = 32 };
        var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Left = 240, Top = 155, Width = 80, Height = 32 };
        form.Controls.AddRange([lblName, txtName, lblCost, numCost, lblMin, numMin, btnOk, btnCancel]);
        form.AcceptButton = btnOk;
        form.CancelButton = btnCancel;
        return form.ShowDialog() == DialogResult.OK
        ? (true, txtName.Text, numCost.Value, (int)numMin.Value)
        : (false, string.Empty, 0, 0);
    }
    private static (bool Confirmed, string Reason) ShowRelapseDialog(string habitName)
    {
        using var form = new Form
        {
            Text = $"Срыв: {habitName}",
            ClientSize = new Size(360, 185),
            FormBorderStyle = FormBorderStyle.FixedDialog,
            StartPosition = FormStartPosition.CenterParent,
            MaximizeBox = false,
            MinimizeBox = false
        };
        var lblInfo = new Label { Text = "Укажите причину срыва (счетчик дней обнулится):", Left = 20, Top = 15, AutoSize = true };
        var txtReason = new TextBox { Left = 20, Top = 42, Width = 320, Height = 60, Multiline = true };
        var btnOk = new Button { Text = "Сбросить счетчик", DialogResult = DialogResult.OK, Left = 135, Top = 125, Width = 120, Height = 32 };
        var btnCancel = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Left = 260, Top = 125, Width = 80, Height = 32 };
        form.Controls.AddRange([lblInfo, txtReason, btnOk, btnCancel]);
        form.AcceptButton = btnOk;
        form.CancelButton = btnCancel;
        return form.ShowDialog() == DialogResult.OK
        ? (true, txtReason.Text)
        : (false, string.Empty);
    }
    #endregion
}