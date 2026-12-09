using LiveChartsCore.SkiaSharpView.WinForms;

namespace HabitTracker.Forms;

partial class MainForm
{
    private System.ComponentModel.IContainer? components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        TopPanel = new Panel();
        UserInfoLabel = new Label();
        GuestWarningLabel = new Label();
        SaveToDbButton = new Button();
        LogoutButton = new Button();
        MainTabControl = new TabControl();
        HabitsTabPage = new TabPage();
        HabitsDataGridView = new DataGridView();
        HabitActionsPanel = new Panel();
        AddHabitButton = new Button();
        RelapseButton = new Button();
        DeleteHabitButton = new Button();
        SummaryStatsLabel = new Label();
        StatsTabPage = new TabPage();
        MoneyCartesianChart = new CartesianChart();
        HabitsPieChart = new PieChart();
        AchievementsTabPage = new TabPage();
        AchievementsDataGridView = new DataGridView();
        AdminTabPage = new TabPage();
        UsersDataGridView = new DataGridView();
        AdminActionsPanel = new Panel();
        ToggleBlockUserButton = new Button();
        AdminGlobalStatsLabel = new Label();
        MainNotifyIcon = new NotifyIcon(components);
        TopPanel.SuspendLayout();
        MainTabControl.SuspendLayout();
        HabitsTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)HabitsDataGridView).BeginInit();
        HabitActionsPanel.SuspendLayout();
        StatsTabPage.SuspendLayout();
        AchievementsTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)AchievementsDataGridView).BeginInit();
        AdminTabPage.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)UsersDataGridView).BeginInit();
        AdminActionsPanel.SuspendLayout();
        SuspendLayout();
        // panelTop
        TopPanel.BackColor = Color.FromArgb(248, 249, 250);
        TopPanel.Controls.Add(LogoutButton);
        TopPanel.Controls.Add(SaveToDbButton);
        TopPanel.Controls.Add(GuestWarningLabel);
        TopPanel.Controls.Add(UserInfoLabel);
        TopPanel.Dock = DockStyle.Top;
        TopPanel.Location = new Point(0, 0);
        TopPanel.Name = "panelTop";
        TopPanel.Size = new Size(1000, 55);
        TopPanel.TabIndex = 0;
        // lblUserInfo
        UserInfoLabel.AutoSize = true;
        UserInfoLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        UserInfoLabel.Location = new Point(15, 18);
        UserInfoLabel.Name = "lblUserInfo";
        UserInfoLabel.Size = new Size(210, 19);
        UserInfoLabel.TabIndex = 0;
        UserInfoLabel.Text = "Пользователь: — | Роль: —";
        // lblGuestWarning
        GuestWarningLabel.AutoSize = true;
        GuestWarningLabel.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        GuestWarningLabel.ForeColor = Color.Crimson;
        GuestWarningLabel.Location = new Point(310, 19);
        GuestWarningLabel.Name = "lblGuestWarning";
        GuestWarningLabel.Size = new Size(340, 15);
        GuestWarningLabel.TabIndex = 1;
        GuestWarningLabel.Text = "Демо-режим: данные не сохраняются в БД.";
        GuestWarningLabel.Visible = false;
        // btnSaveToDb
        SaveToDbButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        SaveToDbButton.BackColor = Color.FromArgb(25, 135, 84);
        SaveToDbButton.FlatStyle = FlatStyle.Flat;
        SaveToDbButton.Font = new Font("Segoe UI", 9.5F);
        SaveToDbButton.ForeColor = Color.White;
        SaveToDbButton.Location = new Point(730, 11);
        SaveToDbButton.Name = "btnSaveToDb";
        SaveToDbButton.Size = new Size(140, 32);
        SaveToDbButton.TabIndex = 2;
        SaveToDbButton.Text = "Синхронизация БД";
        SaveToDbButton.UseVisualStyleBackColor = false;
        // btnLogout
        LogoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        LogoutButton.BackColor = Color.FromArgb(220, 53, 69);
        LogoutButton.FlatStyle = FlatStyle.Flat;
        LogoutButton.Font = new Font("Segoe UI", 9.5F);
        LogoutButton.ForeColor = Color.White;
        LogoutButton.Location = new Point(880, 11);
        LogoutButton.Name = "btnLogout";
        LogoutButton.Size = new Size(105, 32);
        LogoutButton.TabIndex = 3;
        LogoutButton.Text = "Выйти";
        LogoutButton.UseVisualStyleBackColor = false;
        // tabControlMain
        MainTabControl.Controls.Add(HabitsTabPage);
        MainTabControl.Controls.Add(StatsTabPage);
        MainTabControl.Controls.Add(AchievementsTabPage);
        MainTabControl.Controls.Add(AdminTabPage);
        MainTabControl.Dock = DockStyle.Fill;
        MainTabControl.Font = new Font("Segoe UI", 10F);
        MainTabControl.Location = new Point(0, 55);
        MainTabControl.Name = "tabControlMain";
        MainTabControl.SelectedIndex = 0;
        MainTabControl.Size = new Size(1000, 565);
        MainTabControl.TabIndex = 1;
        // === ВКЛАДКА 1: Мои привычки ===
        HabitsTabPage.Controls.Add(HabitsDataGridView);
        HabitsTabPage.Controls.Add(HabitActionsPanel);
        HabitsTabPage.Location = new Point(4, 28);
        HabitsTabPage.Name = "tabPageHabits";
        HabitsTabPage.Padding = new Padding(10);
        HabitsTabPage.Size = new Size(992, 533);
        HabitsTabPage.TabIndex = 0;
        HabitsTabPage.Text = "Мои привычки";
        HabitsTabPage.UseVisualStyleBackColor = true;

        HabitActionsPanel.Controls.Add(SummaryStatsLabel);
        HabitActionsPanel.Controls.Add(DeleteHabitButton);
        HabitActionsPanel.Controls.Add(RelapseButton);
        HabitActionsPanel.Controls.Add(AddHabitButton);
        HabitActionsPanel.Dock = DockStyle.Top;
        HabitActionsPanel.Location = new Point(10, 10);
        HabitActionsPanel.Name = "panelHabitActions";
        HabitActionsPanel.Size = new Size(972, 50);
        HabitActionsPanel.TabIndex = 0;

        AddHabitButton.BackColor = Color.FromArgb(13, 110, 253);
        AddHabitButton.FlatStyle = FlatStyle.Flat;
        AddHabitButton.ForeColor = Color.White;
        AddHabitButton.Location = new Point(0, 6);
        AddHabitButton.Name = "btnAddHabit";
        AddHabitButton.Size = new Size(165, 36);
        AddHabitButton.TabIndex = 0;
        AddHabitButton.Text = "+ Добавить привычку";
        AddHabitButton.UseVisualStyleBackColor = false;

        RelapseButton.BackColor = Color.FromArgb(255, 193, 7);
        RelapseButton.FlatStyle = FlatStyle.Flat;
        RelapseButton.ForeColor = Color.Black;
        RelapseButton.Location = new Point(175, 6);
        RelapseButton.Name = "btnRelapse";
        RelapseButton.Size = new Size(175, 36);
        RelapseButton.TabIndex = 1;
        RelapseButton.Text = "Зафиксировать срыв";
        RelapseButton.UseVisualStyleBackColor = false;

        DeleteHabitButton.BackColor = Color.FromArgb(108, 117, 125);
        DeleteHabitButton.FlatStyle = FlatStyle.Flat;
        DeleteHabitButton.ForeColor = Color.White;
        DeleteHabitButton.Location = new Point(360, 6);
        DeleteHabitButton.Name = "btnDeleteHabit";
        DeleteHabitButton.Size = new Size(140, 36);
        DeleteHabitButton.TabIndex = 2;
        DeleteHabitButton.Text = "Удалить";
        DeleteHabitButton.UseVisualStyleBackColor = false;

        SummaryStatsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        SummaryStatsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        SummaryStatsLabel.ForeColor = Color.FromArgb(25, 135, 84);
        SummaryStatsLabel.Location = new Point(520, 14);
        SummaryStatsLabel.Name = "lblSummaryStats";
        SummaryStatsLabel.Size = new Size(445, 22);
        SummaryStatsLabel.TabIndex = 3;
        SummaryStatsLabel.Text = "Сэкономлено: 0 руб. | 0 ч. 0 мин.";
        SummaryStatsLabel.TextAlign = ContentAlignment.MiddleRight;

        HabitsDataGridView.AllowUserToAddRows = false;
        HabitsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        HabitsDataGridView.BackgroundColor = Color.White;
        HabitsDataGridView.Dock = DockStyle.Fill;
        HabitsDataGridView.Location = new Point(10, 60);
        HabitsDataGridView.MultiSelect = false;
        HabitsDataGridView.Name = "dgvHabits";
        HabitsDataGridView.ReadOnly = true;
        HabitsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        HabitsDataGridView.Size = new Size(972, 463);
        HabitsDataGridView.TabIndex = 1;
        // === ВКЛАДКА 2: Статистика и графики ===
        StatsTabPage.Controls.Add(HabitsPieChart);
        StatsTabPage.Controls.Add(MoneyCartesianChart);
        StatsTabPage.Location = new Point(4, 28);
        StatsTabPage.Name = "tabPageStats";
        StatsTabPage.Padding = new Padding(10);
        StatsTabPage.Size = new Size(992, 533);
        StatsTabPage.TabIndex = 1;
        StatsTabPage.Text = "Статистика и графики";
        StatsTabPage.UseVisualStyleBackColor = true;

        MoneyCartesianChart.Location = new Point(15, 15);
        MoneyCartesianChart.Name = "cartesianChartMoney";
        MoneyCartesianChart.Size = new Size(540, 495);
        MoneyCartesianChart.TabIndex = 0;
        HabitsPieChart.Location = new Point(570, 15);
        HabitsPieChart.Name = "pieChartHabits";
        HabitsPieChart.Size = new Size(405, 495);
        HabitsPieChart.TabIndex = 1;
        // === ВКЛАДКА 3: Достижения ===
        AchievementsTabPage.Controls.Add(AchievementsDataGridView);
        AchievementsTabPage.Location = new Point(4, 28);
        AchievementsTabPage.Name = "tabPageAchievements";
        AchievementsTabPage.Padding = new Padding(10);
        AchievementsTabPage.Size = new Size(992, 533);
        AchievementsTabPage.TabIndex = 2;
        AchievementsTabPage.Text = "Достижения";
        AchievementsTabPage.UseVisualStyleBackColor = true;
        AchievementsDataGridView.AllowUserToAddRows = false;
        AchievementsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        AchievementsDataGridView.BackgroundColor = Color.White;
        AchievementsDataGridView.Dock = DockStyle.Fill;
        AchievementsDataGridView.Location = new Point(10, 10);
        AchievementsDataGridView.Name = "dgvAchievements";
        AchievementsDataGridView.ReadOnly = true;
        AchievementsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AchievementsDataGridView.Size = new Size(972, 513);
        AchievementsDataGridView.TabIndex = 0;
        // === ВКЛАДКА 4: Администрирование ===
        AdminTabPage.Controls.Add(UsersDataGridView);
        AdminTabPage.Controls.Add(AdminActionsPanel);
        AdminTabPage.Location = new Point(4, 28);
        AdminTabPage.Name = "tabPageAdmin";
        AdminTabPage.Padding = new Padding(10);
        AdminTabPage.Size = new Size(992, 533);
        AdminTabPage.TabIndex = 3;
        AdminTabPage.Text = "Администрирование";
        AdminTabPage.UseVisualStyleBackColor = true;

        AdminActionsPanel.Controls.Add(AdminGlobalStatsLabel);
        AdminActionsPanel.Controls.Add(ToggleBlockUserButton);
        AdminActionsPanel.Dock = DockStyle.Top;
        AdminActionsPanel.Location = new Point(10, 10);
        AdminActionsPanel.Name = "panelAdminActions";
        AdminActionsPanel.Size = new Size(972, 50);
        AdminActionsPanel.TabIndex = 0;

        ToggleBlockUserButton.BackColor = Color.FromArgb(220, 53, 69);
        ToggleBlockUserButton.FlatStyle = FlatStyle.Flat;
        ToggleBlockUserButton.ForeColor = Color.White;
        ToggleBlockUserButton.Location = new Point(0, 6);
        ToggleBlockUserButton.Name = "btnToggleBlockUser";
        ToggleBlockUserButton.Size = new Size(230, 36);
        ToggleBlockUserButton.TabIndex = 0;
        ToggleBlockUserButton.Text = "Блокировать / Разблокировать";
        ToggleBlockUserButton.UseVisualStyleBackColor = false;

        AdminGlobalStatsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        AdminGlobalStatsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        AdminGlobalStatsLabel.Location = new Point(350, 14);
        AdminGlobalStatsLabel.Name = "lblAdminGlobalStats";
        AdminGlobalStatsLabel.Size = new Size(615, 22);
        AdminGlobalStatsLabel.TabIndex = 1;
        AdminGlobalStatsLabel.Text = "Всего пользователей: 0 | Активных привычек: 0";
        AdminGlobalStatsLabel.TextAlign = ContentAlignment.MiddleRight;

        UsersDataGridView.AllowUserToAddRows = false;
        UsersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        UsersDataGridView.BackgroundColor = Color.White;
        UsersDataGridView.Dock = DockStyle.Fill;
        UsersDataGridView.Location = new Point(10, 60);
        UsersDataGridView.MultiSelect = false;
        UsersDataGridView.Name = "dgvUsers";
        UsersDataGridView.ReadOnly = true;
        UsersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        UsersDataGridView.Size = new Size(972, 463);
        UsersDataGridView.TabIndex = 1;
        // notifyIconMain (системный трей)
        MainNotifyIcon.BalloonTipTitle = "Трекер привычек";
        MainNotifyIcon.Icon = SystemIcons.Information;
        MainNotifyIcon.Text = "Трекер вредных привычек";
        MainNotifyIcon.Visible = true;
        // MainForm
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        ClientSize = new Size(1000, 620);
        Controls.Add(MainTabControl);
        Controls.Add(TopPanel);
        MinimumSize = new Size(900, 550);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Трекер вредных привычек — Личный кабинет";
        Load += MainForm_Load;
        TopPanel.ResumeLayout(false);
        TopPanel.PerformLayout();
        MainTabControl.ResumeLayout(false);
        HabitsTabPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)HabitsDataGridView).EndInit();
        HabitActionsPanel.ResumeLayout(false);
        StatsTabPage.ResumeLayout(false);
        AchievementsTabPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)AchievementsDataGridView).EndInit();
        AdminTabPage.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)UsersDataGridView).EndInit();
        AdminActionsPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
    #endregion
    private Panel TopPanel;
    private Label UserInfoLabel;
    private Label GuestWarningLabel;
    private Button SaveToDbButton;
    private Button LogoutButton;
    private TabControl MainTabControl;
    private TabPage HabitsTabPage;
    private DataGridView HabitsDataGridView;
    private Panel HabitActionsPanel;
    private Button AddHabitButton;
    private Button RelapseButton;
    private Button DeleteHabitButton;
    private Label SummaryStatsLabel;
    private TabPage StatsTabPage;
    private CartesianChart MoneyCartesianChart;
    private PieChart HabitsPieChart;
    private TabPage AchievementsTabPage;
    private DataGridView AchievementsDataGridView;
    private TabPage AdminTabPage;
    private DataGridView UsersDataGridView;
    private Panel AdminActionsPanel;
    private Button ToggleBlockUserButton;
    private Label AdminGlobalStatsLabel;
    private NotifyIcon MainNotifyIcon;
}