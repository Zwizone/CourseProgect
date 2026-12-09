using HabitTracker.Models;
using HabitTracker.Services;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView.VisualElements;
using SkiaSharp;


namespace HabitTracker.Forms;

/// <summary>
/// Главная форма приложения с трекером привычек, аналитикой, достижениями и админ-панелью.
/// </summary>
public partial class MainForm : Form
{
    private List<Habit> _cachedHabits = [];
    private readonly System.Windows.Forms.Timer _liveCounterTimer = new() { Interval = 1000 }; // 1 секунда
    private readonly HabitService _habitService = new();
    private readonly AchievementService _achievementService = new();
    private readonly AdminService _adminService = new();

    // Таймер для ежечасных мотивационных уведомлений и фоновой проверки достижений
    private readonly System.Windows.Forms.Timer _motivationTimer = new();

    // Флаг для отличия сворачивания в трей от реального закрытия формы (например, при выходе из аккаунта)
    private bool _isExplicitExit = false;

    public MainForm()
    {
        InitializeComponent();
        _liveCounterTimer.Tick += (_, _) => UpdateHabitsGridAndStats();
        _liveCounterTimer.Start();
        MainTabControl.SelectedIndexChanged += (_, _) =>
        {
            if (MainTabControl.SelectedTab == StatsTabPage)
            {
                UpdateCharts(_cachedHabits);
                MoneyCartesianChart.Invalidate();
                HabitsPieChart.Invalidate();
            }
        };
        SetupTrayAndTimer();
        BindButtonEvents();
    }

    /// <summary>
    /// Привязывает обработчики нажатий к кнопкам интерфейса.
    /// </summary>
    private void BindButtonEvents()
    {
        AddHabitButton.Click += AddHabitButton_Click;
        RelapseButton.Click += RelapseButton_Click;
        DeleteHabitButton.Click += DeleteHabitButton_Click;
        ToggleBlockUserButton.Click += ToggleBlockUserButton_Click;
        PromoteAdminButton.Click += PromoteAdminButton_Click;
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

    private void UpdateHabitsGridAndStats()
    {
        if (_cachedHabits.Count == 0)
        {
            HabitsDataGridView.DataSource = null;
            SummaryStatsLabel.Text = "Сэкономлено всего: 0,00 руб. | 0,0 ч.";
            return;
        }

        // Запоминаем выделенную строку, чтобы курсор не прыгал каждую секунду
        int selectedRowIndex = HabitsDataGridView.CurrentRow?.Index ?? -1;

        HabitsDataGridView.DataSource = _cachedHabits.Select(h => new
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

        if (selectedRowIndex >= 0 && selectedRowIndex < HabitsDataGridView.Rows.Count)
            HabitsDataGridView.Rows[selectedRowIndex].Selected = true;

        decimal totalMoney = _cachedHabits.Sum(h => h.MoneySaved);
        double totalHours = Math.Round(_cachedHabits.Sum(h => h.MinutesSaved) / 60.0, 1);
        SummaryStatsLabel.Text = $"Сэкономлено всего: {totalMoney:N2} руб. | {totalHours:N1} ч.";

        foreach (DataGridViewColumn column in HabitsDataGridView.Columns)
        {
            column.HeaderText = column.HeaderText.Replace("_", " ");
        }
    }

    private void UpdateCharts(List<Habit> habits)
    {
        var russianFont = SKTypeface.FromFamilyName("Segoe UI");

        MoneyCartesianChart.Title = new LabelVisual
        {
            Text = "Сэкономленные средства по привычкам (руб.)",
            TextSize = 15,
            Padding = new LiveChartsCore.Drawing.Padding(10),
            Paint = new SolidColorPaint(SKColors.DarkSlateGray) { SKTypeface = russianFont }
        };

        if (habits.Count == 0)
        {
            MoneyCartesianChart.Series = [];
            MoneyCartesianChart.XAxes = [];
            MoneyCartesianChart.YAxes = [];
        }
        else
        {
            var habitNames = habits.Select(h => h.Name).ToArray();
            var savedAmounts = habits.Select(h => (double)h.MoneySaved).ToArray();

            MoneyCartesianChart.Series =
            [
                new ColumnSeries<double>
            {
                Name = "Сэкономлено (₽)",
                Values = savedAmounts,
                Fill = new SolidColorPaint(SKColor.Parse("#198754")), // Зеленый цвет успеха
                MaxBarWidth = 55,
                DataLabelsPaint = new SolidColorPaint(SKColors.Black) { SKTypeface = russianFont },
                DataLabelsSize = 12,
                DataLabelsPosition = LiveChartsCore.Measure.DataLabelsPosition.Top,
                DataLabelsFormatter = point => $"{point.Coordinate.PrimaryValue:N2} ₽"
            }
            ];

            MoneyCartesianChart.XAxes =
            [
                new Axis
            {
                Labels = habitNames,
                LabelsPaint = new SolidColorPaint(SKColors.Black) { SKTypeface = russianFont },
                TextSize = 12
            }
            ];

            MoneyCartesianChart.YAxes =
            [
                new Axis
            {
                Name = "Рубли (₽)",
                NamePaint = new SolidColorPaint(SKColors.Gray) { SKTypeface = russianFont },
                LabelsPaint = new SolidColorPaint(SKColors.Black) { SKTypeface = russianFont },
                MinLimit = 0,
                Labeler = value => $"{value:N0} ₽"
            }
            ];
        }

        HabitsPieChart.Title = new LabelVisual
        {
            Text = "Статистика причин срывов (%)",
            TextSize = 15,
            Padding = new LiveChartsCore.Drawing.Padding(10),
            Paint = new SolidColorPaint(SKColors.DarkSlateGray) { SKTypeface = russianFont }
        };

        HabitsPieChart.LegendPosition = LiveChartsCore.Measure.LegendPosition.Bottom;
        HabitsPieChart.LegendTextPaint = new SolidColorPaint(SKColors.Black) { SKTypeface = russianFont };
        HabitsPieChart.LegendTextSize = 12;

        var allRelapses = habits.SelectMany(h => h.Relapses).ToList();

        if (allRelapses.Count == 0)
        {
            HabitsPieChart.Series =
            [
                new PieSeries<double>
            {
                Name = "Срывов пока нет (100%)",
                Values =[1],
                Fill = new SolidColorPaint(SKColor.Parse("#E9ECEF")),
                DataLabelsPaint = new SolidColorPaint(SKColors.Gray) { SKTypeface = russianFont },
                DataLabelsSize = 12,
                DataLabelsFormatter = _ => "Нет данных"
            }
            ];
        }
        else
        {
            int totalRelapses = allRelapses.Count;

            // Группируем срывы по полю Reason и считаем процент от общего количества
            var groupedReasons = allRelapses
                .GroupBy(r => string.IsNullOrWhiteSpace(r.Reason) ? "Причина не указана" : r.Reason.Trim())
                .Select(g => new
                {
                    Reason = g.Key,
                    Count = g.Count(),
                    Percentage = Math.Round((double)g.Count() / totalRelapses * 100.0, 1)
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            HabitsPieChart.Series = groupedReasons.Select(item => (ISeries)new PieSeries<double>
            {
                Name = $"{item.Reason} ({item.Percentage:N1}%)",
                Values = [item.Percentage],
                DataLabelsPaint = new SolidColorPaint(SKColors.White) { SKTypeface = russianFont },
                DataLabelsSize = 12,
                DataLabelsPosition = LiveChartsCore.Measure.PolarLabelsPosition.Middle,
                DataLabelsFormatter = _ => $"{item.Percentage:N1}%",
                ToolTipLabelFormatter = _ => $"{item.Reason}: {item.Count} шт. ({item.Percentage:N1}%)"
            }).ToArray();
        }
    }
    /// Загружает список пользователей и общую статистику по системе для администратора.
    private async Task RefreshAdminDataAsync()
    {
        if (!SessionManager.IsAdmin)
            return;

        // 1. Заполняем таблицу пользователей
        var users = await _adminService.GetAllUsersAsync();
        UsersDataGridView.DataSource = users.Select(u => new
        {
            u.Id,
            Логин = u.Login,
            Роль = u.RoleName,
            Статус = u.IsBlocked ? "Заблокирован" : "Активен",
            Дата_регистрации = u.CreatedAt.ToString("dd.MM.yyyy HH:mm"),
            Привычек = u.HabitsCount
        }).ToList();

        if (UsersDataGridView.Columns["Id"] is not null)
            UsersDataGridView.Columns["Id"]!.Visible = false;

        // 2. Выводим общую сводку по базе данных
        var (totalUsers, totalHabits, mostCommonHabit) = await _adminService.GetGlobalStatisticsAsync();
        AdminGlobalStatsLabel.Text = $"Пользователей: {totalUsers} | Привычек: {totalHabits} | Топ-привычка: {mostCommonHabit}";
    }
    /// Обработчик кнопки "Заблокировать / Разблокировать пользователя".
    private async void ToggleBlockUserButton_Click(object? sender, EventArgs e)
    {
        if (UsersDataGridView.CurrentRow?.Cells["Id"].Value is not int selectedUserId)
        {
            MessageBox.Show("Выберите пользователя в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        var (success, message) = await _adminService.ToggleUserBlockAsync(selectedUserId);
        MessageBox.Show(message, success ? "Успех" : "Ошибка", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (success)
            await RefreshAdminDataAsync();
    }
    /// Обработчик кнопки "Назначить администратором".
    private async void PromoteAdminButton_Click(object? sender, EventArgs e)
    {
        if (UsersDataGridView.CurrentRow?.Cells["Id"].Value is not int selectedUserId)
        {
            MessageBox.Show("Выберите пользователя в таблице.", "Внимание", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        string login = UsersDataGridView.CurrentRow.Cells["Логин"].Value?.ToString() ?? "пользователю";
        var confirm = MessageBox.Show(
            $"Вы действительно хотите выдать права администратора пользователю '{login}'?",
            "Подтверждение прав",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Question);

        if (confirm != DialogResult.Yes)
            return;

        var (success, message) = await _adminService.PromoteToAdminAsync(selectedUserId);
        MessageBox.Show(message, success ? "Роль обновлена" : "Ошибка", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

        if (success)
            await RefreshAdminDataAsync();
    }
    /// Настраивает видимость и доступность вкладок и кнопок в зависимости от роли пользователя.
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
            GuestWarningLabel.Text = "Демо-режим: данные не сохраняются в БД.";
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
        // 1. Один раз загружаем привычки в кэш (для БД или для Guest)
        _cachedHabits = await _habitService.GetUserHabitsAsync();

        // 2. Обновляем таблицу привычек и суммарные счетчики (метод сам заполнит HabitsDataGridView)
        UpdateHabitsGridAndStats();

        // 3. Строим графики по загруженным данным
        UpdateCharts(_cachedHabits);

        // 4. Проверяем новые достижения и показываем уведомление в трее
        var newAchievements = await _achievementService.CheckAndUnlockAchievementsAsync(_cachedHabits);
        if (newAchievements.Count > 0)
        {
            var latest = newAchievements.First();
            MainNotifyIcon.ShowBalloonTip(
                5000,
                $"🏆 Новое достижение: {latest.Title}",
                latest.Description,
                ToolTipIcon.Info);
        }

        // 5. Обновляем таблицу полученных достижений
        var allAchievements = await _achievementService.GetUserAchievementsAsync();
        AchievementsDataGridView.DataSource = allAchievements.Select(a => new
        {
            Награда = a.Title,
            Описание = a.Description,
            Дата_получения = a.UnlockedAt.ToString("dd.MM.yyyy HH:mm")
        }).ToList();

        // 6. Сообщение при ручной синхронизации
        if (showSyncNotification)
        {
            MessageBox.Show("Данные успешно синхронизированы с базой данных!", "Синхронизация", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        if (SessionManager.IsAdmin)
        {
            await RefreshAdminDataAsync();
        }

    }



    /// <summary>
    /// Добавление новой привычки через диалоговое окно.
    /// </summary>
    private async void AddHabitButton_Click(object? sender, EventArgs e)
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
    private async void RelapseButton_Click(object? sender, EventArgs e)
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
    private async void DeleteHabitButton_Click(object? sender, EventArgs e)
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
        _liveCounterTimer.Stop();
        _liveCounterTimer.Dispose();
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
    private void LogoutButton_Click(object sender, EventArgs e)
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
        var NameLabel = new Label { Text = "Название привычки:", Left = 20, Top = 15, AutoSize = true };
        var NameTextBox = new TextBox { Left = 20, Top = 38, Width = 300 };
        var CostLabel = new Label { Text = "Затраты денег в день (руб.):", Left = 20, Top = 72, AutoSize = true };
        var CostNumericUpDown = new NumericUpDown { Left = 20, Top = 95, Width = 140, Maximum = 100000, DecimalPlaces = 2 };
        var MinLabel = new Label { Text = "Минут в день:", Left = 180, Top = 72, AutoSize = true };
        var MinNumericUpDown = new NumericUpDown { Left = 180, Top = 95, Width = 140, Maximum = 1440 };
        var OkButton = new Button { Text = "Добавить", DialogResult = DialogResult.OK, Left = 155, Top = 155, Width = 80, Height = 32 };
        var CancelButton = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Left = 240, Top = 155, Width = 80, Height = 32 };
        form.Controls.AddRange([NameLabel, NameTextBox, CostLabel, CostNumericUpDown, MinLabel, MinNumericUpDown, OkButton, CancelButton]);
        form.AcceptButton = OkButton;
        form.CancelButton = CancelButton;
        return form.ShowDialog() == DialogResult.OK
        ? (true, NameTextBox.Text, CostNumericUpDown.Value, (int)MinNumericUpDown.Value)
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
        var InfoLabel = new Label { Text = "Укажите причину срыва (счетчик дней обнулится):", Left = 20, Top = 15, AutoSize = true };
        var ReasonTextBox = new TextBox { Left = 20, Top = 42, Width = 320, Height = 60, Multiline = true };
        var OkButton = new Button { Text = "Сбросить счетчик", DialogResult = DialogResult.OK, Left = 135, Top = 125, Width = 120, Height = 32 };
        var CancelButton = new Button { Text = "Отмена", DialogResult = DialogResult.Cancel, Left = 260, Top = 125, Width = 80, Height = 32 };
        form.Controls.AddRange([InfoLabel, ReasonTextBox, OkButton, CancelButton]);
        form.AcceptButton = OkButton;
        form.CancelButton = CancelButton;
        return form.ShowDialog() == DialogResult.OK
        ? (true, ReasonTextBox.Text)
        : (false, string.Empty);
    }
}