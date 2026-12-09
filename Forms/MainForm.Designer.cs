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

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend3 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        LiveChartsCore.Drawing.Padding padding5 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip3 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding6 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend4 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        LiveChartsCore.Drawing.Padding padding7 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip4 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding8 = new LiveChartsCore.Drawing.Padding();
        TopPanel = new Panel();
        LogoutButton = new Button();
        SaveToDbButton = new Button();
        GuestWarningLabel = new Label();
        UserInfoLabel = new Label();
        MainTabControl = new TabControl();
        HabitsTabPage = new TabPage();
        HabitsDataGridView = new DataGridView();
        HabitActionsPanel = new Panel();
        DeleteHabitButton = new Button();
        SummaryStatsLabel = new Label();
        RelapseButton = new Button();
        AddHabitButton = new Button();
        StatsTabPage = new TabPage();
        HabitsPieChart = new PieChart();
        MoneyCartesianChart = new CartesianChart();
        AchievementsTabPage = new TabPage();
        AchievementsDataGridView = new DataGridView();
        AdminTabPage = new TabPage();
        UsersDataGridView = new DataGridView();
        AdminActionsPanel = new Panel();
        PromoteAdminButton = new Button();
        AdminGlobalStatsLabel = new Label();
        ToggleBlockUserButton = new Button();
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
        // 
        // TopPanel
        // 
        TopPanel.BackColor = Color.FromArgb(248, 249, 250);
        TopPanel.Controls.Add(UserInfoLabel);
        TopPanel.Controls.Add(LogoutButton);
        TopPanel.Controls.Add(SaveToDbButton);
        TopPanel.Controls.Add(GuestWarningLabel);
        TopPanel.Dock = DockStyle.Top;
        TopPanel.Location = new Point(0, 0);
        TopPanel.Name = "TopPanel";
        TopPanel.Size = new Size(1000, 55);
        TopPanel.TabIndex = 0;
        // 
        // LogoutButton
        // 
        LogoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        LogoutButton.BackColor = Color.FromArgb(220, 53, 69);
        LogoutButton.FlatStyle = FlatStyle.Flat;
        LogoutButton.Font = new Font("Segoe UI", 9.5F);
        LogoutButton.ForeColor = Color.White;
        LogoutButton.Location = new Point(880, 11);
        LogoutButton.Name = "LogoutButton";
        LogoutButton.Size = new Size(105, 32);
        LogoutButton.TabIndex = 3;
        LogoutButton.Text = "Выйти";
        LogoutButton.UseVisualStyleBackColor = false;
        LogoutButton.Click += LogoutButton_Click;
        // 
        // SaveToDbButton
        // 
        SaveToDbButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        SaveToDbButton.BackColor = Color.FromArgb(25, 135, 84);
        SaveToDbButton.FlatStyle = FlatStyle.Flat;
        SaveToDbButton.Font = new Font("Segoe UI", 9.5F);
        SaveToDbButton.ForeColor = Color.White;
        SaveToDbButton.Location = new Point(730, 11);
        SaveToDbButton.Name = "SaveToDbButton";
        SaveToDbButton.Size = new Size(140, 32);
        SaveToDbButton.TabIndex = 2;
        SaveToDbButton.Text = "Синхронизация БД";
        SaveToDbButton.UseVisualStyleBackColor = false;
        // 
        // GuestWarningLabel
        // 
        GuestWarningLabel.AutoSize = true;
        GuestWarningLabel.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
        GuestWarningLabel.ForeColor = Color.Crimson;
        GuestWarningLabel.Location = new Point(310, 19);
        GuestWarningLabel.Name = "GuestWarningLabel";
        GuestWarningLabel.Size = new Size(247, 15);
        GuestWarningLabel.TabIndex = 1;
        GuestWarningLabel.Text = "Демо-режим: данные не сохраняются в БД.";
        GuestWarningLabel.Visible = false;
        // 
        // UserInfoLabel
        // 
        UserInfoLabel.AutoSize = true;
        UserInfoLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        UserInfoLabel.Location = new Point(15, 18);
        UserInfoLabel.Name = "UserInfoLabel";
        UserInfoLabel.Size = new Size(198, 19);
        UserInfoLabel.TabIndex = 0;
        UserInfoLabel.Text = "Пользователь: — | Роль: —";
        // 
        // MainTabControl
        // 
        MainTabControl.Controls.Add(HabitsTabPage);
        MainTabControl.Controls.Add(StatsTabPage);
        MainTabControl.Controls.Add(AchievementsTabPage);
        MainTabControl.Controls.Add(AdminTabPage);
        MainTabControl.Dock = DockStyle.Fill;
        MainTabControl.Font = new Font("Segoe UI", 10F);
        MainTabControl.Location = new Point(0, 55);
        MainTabControl.Name = "MainTabControl";
        MainTabControl.SelectedIndex = 0;
        MainTabControl.Size = new Size(1000, 565);
        MainTabControl.TabIndex = 1;
        // 
        // HabitsTabPage
        // 
        HabitsTabPage.Controls.Add(HabitsDataGridView);
        HabitsTabPage.Controls.Add(HabitActionsPanel);
        HabitsTabPage.Location = new Point(4, 26);
        HabitsTabPage.Name = "HabitsTabPage";
        HabitsTabPage.Padding = new Padding(10);
        HabitsTabPage.Size = new Size(992, 535);
        HabitsTabPage.TabIndex = 0;
        HabitsTabPage.Text = "Мои привычки";
        HabitsTabPage.UseVisualStyleBackColor = true;
        // 
        // HabitsDataGridView
        // 
        HabitsDataGridView.AllowUserToAddRows = false;
        HabitsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        HabitsDataGridView.BackgroundColor = Color.White;
        HabitsDataGridView.Dock = DockStyle.Fill;
        HabitsDataGridView.Location = new Point(10, 60);
        HabitsDataGridView.MultiSelect = false;
        HabitsDataGridView.Name = "HabitsDataGridView";
        HabitsDataGridView.ReadOnly = true;
        HabitsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        HabitsDataGridView.Size = new Size(972, 465);
        HabitsDataGridView.TabIndex = 1;
        // 
        // HabitActionsPanel
        // 
        HabitActionsPanel.Controls.Add(DeleteHabitButton);
        HabitActionsPanel.Controls.Add(SummaryStatsLabel);
        HabitActionsPanel.Controls.Add(RelapseButton);
        HabitActionsPanel.Controls.Add(AddHabitButton);
        HabitActionsPanel.Dock = DockStyle.Top;
        HabitActionsPanel.Location = new Point(10, 10);
        HabitActionsPanel.Name = "HabitActionsPanel";
        HabitActionsPanel.Size = new Size(972, 50);
        HabitActionsPanel.TabIndex = 0;
        // 
        // DeleteHabitButton
        // 
        DeleteHabitButton.BackColor = Color.FromArgb(108, 117, 125);
        DeleteHabitButton.FlatStyle = FlatStyle.Flat;
        DeleteHabitButton.ForeColor = Color.White;
        DeleteHabitButton.Location = new Point(360, 6);
        DeleteHabitButton.Name = "DeleteHabitButton";
        DeleteHabitButton.Size = new Size(140, 36);
        DeleteHabitButton.TabIndex = 2;
        DeleteHabitButton.Text = "Удалить";
        DeleteHabitButton.UseVisualStyleBackColor = false;
        // 
        // SummaryStatsLabel
        // 
        SummaryStatsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        SummaryStatsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        SummaryStatsLabel.ForeColor = Color.FromArgb(25, 135, 84);
        SummaryStatsLabel.Location = new Point(520, 14);
        SummaryStatsLabel.Name = "SummaryStatsLabel";
        SummaryStatsLabel.Size = new Size(445, 22);
        SummaryStatsLabel.TabIndex = 3;
        SummaryStatsLabel.Text = "Сэкономлено: 0 руб. | 0 ч. 0 мин.";
        SummaryStatsLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // RelapseButton
        // 
        RelapseButton.BackColor = Color.FromArgb(255, 193, 7);
        RelapseButton.FlatStyle = FlatStyle.Flat;
        RelapseButton.ForeColor = Color.Black;
        RelapseButton.Location = new Point(175, 6);
        RelapseButton.Name = "RelapseButton";
        RelapseButton.Size = new Size(175, 36);
        RelapseButton.TabIndex = 1;
        RelapseButton.Text = "Зафиксировать срыв";
        RelapseButton.UseVisualStyleBackColor = false;
        // 
        // AddHabitButton
        // 
        AddHabitButton.BackColor = Color.FromArgb(13, 110, 253);
        AddHabitButton.FlatStyle = FlatStyle.Flat;
        AddHabitButton.ForeColor = Color.White;
        AddHabitButton.Location = new Point(0, 6);
        AddHabitButton.Name = "AddHabitButton";
        AddHabitButton.Size = new Size(165, 36);
        AddHabitButton.TabIndex = 0;
        AddHabitButton.Text = "+ Добавить привычку";
        AddHabitButton.UseVisualStyleBackColor = false;
        // 
        // StatsTabPage
        // 
        StatsTabPage.Controls.Add(HabitsPieChart);
        StatsTabPage.Controls.Add(MoneyCartesianChart);
        StatsTabPage.Location = new Point(4, 26);
        StatsTabPage.Name = "StatsTabPage";
        StatsTabPage.Padding = new Padding(10);
        StatsTabPage.Size = new Size(992, 535);
        StatsTabPage.TabIndex = 1;
        StatsTabPage.Text = "Статистика и графики";
        StatsTabPage.UseVisualStyleBackColor = true;
        // 
        // HabitsPieChart
        // 
        HabitsPieChart.AutoUpdateEnabled = true;
        HabitsPieChart.ChartTheme = null;
        skDefaultLegend3.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend3.Content = null;
        skDefaultLegend3.IsValid = false;
        skDefaultLegend3.Opacity = 1F;
        padding5.Bottom = 0F;
        padding5.Left = 0F;
        padding5.Right = 0F;
        padding5.Top = 0F;
        skDefaultLegend3.Padding = padding5;
        skDefaultLegend3.RemoveOnCompleted = false;
        skDefaultLegend3.RotateTransform = 0F;
        skDefaultLegend3.X = 0F;
        skDefaultLegend3.Y = 0F;
        HabitsPieChart.Legend = skDefaultLegend3;
        HabitsPieChart.Location = new Point(570, 15);
        HabitsPieChart.Name = "HabitsPieChart";
        HabitsPieChart.Size = new Size(405, 495);
        HabitsPieChart.TabIndex = 1;
        skDefaultTooltip3.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip3.Content = null;
        skDefaultTooltip3.IsValid = false;
        skDefaultTooltip3.Opacity = 1F;
        padding6.Bottom = 0F;
        padding6.Left = 0F;
        padding6.Right = 0F;
        padding6.Top = 0F;
        skDefaultTooltip3.Padding = padding6;
        skDefaultTooltip3.RemoveOnCompleted = false;
        skDefaultTooltip3.RotateTransform = 0F;
        skDefaultTooltip3.Wedge = 10;
        skDefaultTooltip3.X = 0F;
        skDefaultTooltip3.Y = 0F;
        HabitsPieChart.Tooltip = skDefaultTooltip3;
        HabitsPieChart.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
        // 
        // MoneyCartesianChart
        // 
        MoneyCartesianChart.AutoUpdateEnabled = true;
        MoneyCartesianChart.ChartTheme = null;
        skDefaultLegend4.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend4.Content = null;
        skDefaultLegend4.IsValid = false;
        skDefaultLegend4.Opacity = 1F;
        padding7.Bottom = 0F;
        padding7.Left = 0F;
        padding7.Right = 0F;
        padding7.Top = 0F;
        skDefaultLegend4.Padding = padding7;
        skDefaultLegend4.RemoveOnCompleted = false;
        skDefaultLegend4.RotateTransform = 0F;
        skDefaultLegend4.X = 0F;
        skDefaultLegend4.Y = 0F;
        MoneyCartesianChart.Legend = skDefaultLegend4;
        MoneyCartesianChart.Location = new Point(15, 15);
        MoneyCartesianChart.MatchAxesScreenDataRatio = false;
        MoneyCartesianChart.Name = "MoneyCartesianChart";
        MoneyCartesianChart.Size = new Size(540, 495);
        MoneyCartesianChart.TabIndex = 0;
        skDefaultTooltip4.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip4.Content = null;
        skDefaultTooltip4.IsValid = false;
        skDefaultTooltip4.Opacity = 1F;
        padding8.Bottom = 0F;
        padding8.Left = 0F;
        padding8.Right = 0F;
        padding8.Top = 0F;
        skDefaultTooltip4.Padding = padding8;
        skDefaultTooltip4.RemoveOnCompleted = false;
        skDefaultTooltip4.RotateTransform = 0F;
        skDefaultTooltip4.Wedge = 10;
        skDefaultTooltip4.X = 0F;
        skDefaultTooltip4.Y = 0F;
        MoneyCartesianChart.Tooltip = skDefaultTooltip4;
        MoneyCartesianChart.TooltipFindingStrategy = LiveChartsCore.Measure.TooltipFindingStrategy.Automatic;
        MoneyCartesianChart.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
        // 
        // AchievementsTabPage
        // 
        AchievementsTabPage.Controls.Add(AchievementsDataGridView);
        AchievementsTabPage.Location = new Point(4, 26);
        AchievementsTabPage.Name = "AchievementsTabPage";
        AchievementsTabPage.Padding = new Padding(10);
        AchievementsTabPage.Size = new Size(992, 535);
        AchievementsTabPage.TabIndex = 2;
        AchievementsTabPage.Text = "Достижения";
        AchievementsTabPage.UseVisualStyleBackColor = true;
        // 
        // AchievementsDataGridView
        // 
        AchievementsDataGridView.AllowUserToAddRows = false;
        AchievementsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        AchievementsDataGridView.BackgroundColor = Color.White;
        AchievementsDataGridView.Dock = DockStyle.Fill;
        AchievementsDataGridView.Location = new Point(10, 10);
        AchievementsDataGridView.Name = "AchievementsDataGridView";
        AchievementsDataGridView.ReadOnly = true;
        AchievementsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AchievementsDataGridView.Size = new Size(972, 515);
        AchievementsDataGridView.TabIndex = 0;
        // 
        // AdminTabPage
        // 
        AdminTabPage.Controls.Add(UsersDataGridView);
        AdminTabPage.Controls.Add(AdminActionsPanel);
        AdminTabPage.Location = new Point(4, 26);
        AdminTabPage.Name = "AdminTabPage";
        AdminTabPage.Padding = new Padding(10);
        AdminTabPage.Size = new Size(992, 535);
        AdminTabPage.TabIndex = 3;
        AdminTabPage.Text = "Администрирование";
        AdminTabPage.UseVisualStyleBackColor = true;
        // 
        // UsersDataGridView
        // 
        UsersDataGridView.AllowUserToAddRows = false;
        UsersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        UsersDataGridView.BackgroundColor = Color.White;
        UsersDataGridView.Dock = DockStyle.Fill;
        UsersDataGridView.Location = new Point(10, 60);
        UsersDataGridView.MultiSelect = false;
        UsersDataGridView.Name = "UsersDataGridView";
        UsersDataGridView.ReadOnly = true;
        UsersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        UsersDataGridView.Size = new Size(972, 465);
        UsersDataGridView.TabIndex = 1;
        // 
        // AdminActionsPanel
        // 
        AdminActionsPanel.Controls.Add(PromoteAdminButton);
        AdminActionsPanel.Controls.Add(AdminGlobalStatsLabel);
        AdminActionsPanel.Controls.Add(ToggleBlockUserButton);
        AdminActionsPanel.Dock = DockStyle.Top;
        AdminActionsPanel.Location = new Point(10, 10);
        AdminActionsPanel.Name = "AdminActionsPanel";
        AdminActionsPanel.Size = new Size(972, 50);
        AdminActionsPanel.TabIndex = 0;
        // 
        // PromoteAdminButton
        // 
        PromoteAdminButton.BackColor = Color.FromArgb(13, 110, 253);
        PromoteAdminButton.FlatStyle = FlatStyle.Flat;
        PromoteAdminButton.ForeColor = Color.White;
        PromoteAdminButton.Location = new Point(240, 6);
        PromoteAdminButton.Name = "PromoteAdminButton";
        PromoteAdminButton.Size = new Size(215, 36);
        PromoteAdminButton.TabIndex = 2;
        PromoteAdminButton.Text = "Назначить администратором";
        PromoteAdminButton.UseVisualStyleBackColor = false;
        // 
        // AdminGlobalStatsLabel
        // 
        AdminGlobalStatsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        AdminGlobalStatsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        AdminGlobalStatsLabel.Location = new Point(461, 15);
        AdminGlobalStatsLabel.Name = "AdminGlobalStatsLabel";
        AdminGlobalStatsLabel.Size = new Size(508, 19);
        AdminGlobalStatsLabel.TabIndex = 1;
        AdminGlobalStatsLabel.Text = "Всего пользователей: 0 | Активных привычек: 0";
        AdminGlobalStatsLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // ToggleBlockUserButton
        // 
        ToggleBlockUserButton.BackColor = Color.FromArgb(220, 53, 69);
        ToggleBlockUserButton.FlatStyle = FlatStyle.Flat;
        ToggleBlockUserButton.ForeColor = Color.White;
        ToggleBlockUserButton.Location = new Point(0, 6);
        ToggleBlockUserButton.Name = "ToggleBlockUserButton";
        ToggleBlockUserButton.Size = new Size(230, 36);
        ToggleBlockUserButton.TabIndex = 0;
        ToggleBlockUserButton.Text = "Блокировать / Разблокировать";
        ToggleBlockUserButton.UseVisualStyleBackColor = false;
        // 
        // MainNotifyIcon
        // 
        MainNotifyIcon.BalloonTipTitle = "Трекер привычек";
        MainNotifyIcon.Icon = (Icon)resources.GetObject("MainNotifyIcon.Icon");
        MainNotifyIcon.Text = "Трекер вредных привычек";
        MainNotifyIcon.Visible = true;
        // 
        // MainForm
        // 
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
    private Button PromoteAdminButton;

}