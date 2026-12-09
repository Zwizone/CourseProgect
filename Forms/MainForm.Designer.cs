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
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        LiveChartsCore.Drawing.Padding padding1 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip1 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding2 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend2 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        LiveChartsCore.Drawing.Padding padding3 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip2 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding4 = new LiveChartsCore.Drawing.Padding();
        TopPanel = new Panel();
        LogoutButton = new Button();
        SaveToDbButton = new Button();
        GuestWarningLabel = new Label();
        UserInfoLabel = new Label();
        MainTabControl = new TabControl();
        HabitsTabPage = new TabPage();
        HabitsDataGridView = new DataGridView();
        HabitActionsPanel = new Panel();
        SummaryStatsLabel = new Label();
        DeleteHabitButton = new Button();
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
        TopPanel.Controls.Add(LogoutButton);
        TopPanel.Controls.Add(SaveToDbButton);
        TopPanel.Controls.Add(GuestWarningLabel);
        TopPanel.Controls.Add(UserInfoLabel);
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
        HabitActionsPanel.Controls.Add(SummaryStatsLabel);
        HabitActionsPanel.Controls.Add(DeleteHabitButton);
        HabitActionsPanel.Controls.Add(RelapseButton);
        HabitActionsPanel.Controls.Add(AddHabitButton);
        HabitActionsPanel.Dock = DockStyle.Top;
        HabitActionsPanel.Location = new Point(10, 10);
        HabitActionsPanel.Name = "HabitActionsPanel";
        HabitActionsPanel.Size = new Size(972, 50);
        HabitActionsPanel.TabIndex = 0;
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
        skDefaultLegend1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend1.Content = null;
        skDefaultLegend1.IsValid = true;
        skDefaultLegend1.Opacity = 1F;
        padding1.Bottom = 0F;
        padding1.Left = 0F;
        padding1.Right = 0F;
        padding1.Top = 0F;
        skDefaultLegend1.Padding = padding1;
        skDefaultLegend1.RemoveOnCompleted = false;
        skDefaultLegend1.RotateTransform = 0F;
        skDefaultLegend1.X = 0F;
        skDefaultLegend1.Y = 0F;
        HabitsPieChart.Legend = skDefaultLegend1;
        HabitsPieChart.Location = new Point(570, 15);
        HabitsPieChart.Name = "HabitsPieChart";
        HabitsPieChart.Size = new Size(405, 495);
        HabitsPieChart.TabIndex = 1;
        skDefaultTooltip1.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip1.Content = null;
        skDefaultTooltip1.IsValid = true;
        skDefaultTooltip1.Opacity = 1F;
        padding2.Bottom = 0F;
        padding2.Left = 0F;
        padding2.Right = 0F;
        padding2.Top = 0F;
        skDefaultTooltip1.Padding = padding2;
        skDefaultTooltip1.RemoveOnCompleted = false;
        skDefaultTooltip1.RotateTransform = 0F;
        skDefaultTooltip1.Wedge = 10;
        skDefaultTooltip1.X = 0F;
        skDefaultTooltip1.Y = 0F;
        HabitsPieChart.Tooltip = skDefaultTooltip1;
        HabitsPieChart.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
        // 
        // MoneyCartesianChart
        // 
        MoneyCartesianChart.AutoUpdateEnabled = true;
        MoneyCartesianChart.ChartTheme = null;
        skDefaultLegend2.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend2.Content = null;
        skDefaultLegend2.IsValid = true;
        skDefaultLegend2.Opacity = 1F;
        padding3.Bottom = 0F;
        padding3.Left = 0F;
        padding3.Right = 0F;
        padding3.Top = 0F;
        skDefaultLegend2.Padding = padding3;
        skDefaultLegend2.RemoveOnCompleted = false;
        skDefaultLegend2.RotateTransform = 0F;
        skDefaultLegend2.X = 0F;
        skDefaultLegend2.Y = 0F;
        MoneyCartesianChart.Legend = skDefaultLegend2;
        MoneyCartesianChart.Location = new Point(15, 15);
        MoneyCartesianChart.MatchAxesScreenDataRatio = false;
        MoneyCartesianChart.Name = "MoneyCartesianChart";
        MoneyCartesianChart.Size = new Size(540, 495);
        MoneyCartesianChart.TabIndex = 0;
        skDefaultTooltip2.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip2.Content = null;
        skDefaultTooltip2.IsValid = true;
        skDefaultTooltip2.Opacity = 1F;
        padding4.Bottom = 0F;
        padding4.Left = 0F;
        padding4.Right = 0F;
        padding4.Top = 0F;
        skDefaultTooltip2.Padding = padding4;
        skDefaultTooltip2.RemoveOnCompleted = false;
        skDefaultTooltip2.RotateTransform = 0F;
        skDefaultTooltip2.Wedge = 10;
        skDefaultTooltip2.X = 0F;
        skDefaultTooltip2.Y = 0F;
        MoneyCartesianChart.Tooltip = skDefaultTooltip2;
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
        AdminActionsPanel.Controls.Add(AdminGlobalStatsLabel);
        AdminActionsPanel.Controls.Add(ToggleBlockUserButton);
        AdminActionsPanel.Dock = DockStyle.Top;
        AdminActionsPanel.Location = new Point(10, 10);
        AdminActionsPanel.Name = "AdminActionsPanel";
        AdminActionsPanel.Size = new Size(972, 50);
        AdminActionsPanel.TabIndex = 0;
        // 
        // AdminGlobalStatsLabel
        // 
        AdminGlobalStatsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        AdminGlobalStatsLabel.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        AdminGlobalStatsLabel.Location = new Point(350, 14);
        AdminGlobalStatsLabel.Name = "AdminGlobalStatsLabel";
        AdminGlobalStatsLabel.Size = new Size(615, 22);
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