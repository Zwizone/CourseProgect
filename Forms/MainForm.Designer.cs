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
        DataGridViewCellStyle dataGridViewCellStyle38 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle39 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle40 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle41 = new DataGridViewCellStyle();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend7 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
        LiveChartsCore.Drawing.Padding padding13 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip7 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding14 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend skDefaultLegend8 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultLegend();
        LiveChartsCore.Drawing.Padding padding15 = new LiveChartsCore.Drawing.Padding();
        LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip skDefaultTooltip8 = new LiveChartsCore.SkiaSharpView.SKCharts.SKDefaultTooltip();
        LiveChartsCore.Drawing.Padding padding16 = new LiveChartsCore.Drawing.Padding();
        DataGridViewCellStyle dataGridViewCellStyle42 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle43 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle44 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle34 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle35 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle36 = new DataGridViewCellStyle();
        DataGridViewCellStyle dataGridViewCellStyle37 = new DataGridViewCellStyle();
        AdminFilterPanel = new Panel();
        FilterUserRoleComboBox = new ComboBox();
        FilterUserRoleLabel = new Label();
        SearchUserTextBox = new TextBox();
        SearchUserLabel = new Label();
        HabitFilterPanel = new Panel();
        SortHabitsComboBox = new ComboBox();
        SortHabitsLabel = new Label();
        SearchHabitTextBox = new TextBox();
        SearchHabitLabel = new Label();
        TopPanel = new Panel();
        UserInfoLabel = new Label();
        LogoutButton = new Button();
        SaveToDbButton = new Button();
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
        ExportReportButton = new Button();
        AdminFilterPanel.SuspendLayout();
        HabitFilterPanel.SuspendLayout();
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
        // AdminFilterPanel
        // 
        AdminFilterPanel.Controls.Add(ExportReportButton);
        AdminFilterPanel.Controls.Add(FilterUserRoleComboBox);
        AdminFilterPanel.Controls.Add(FilterUserRoleLabel);
        AdminFilterPanel.Controls.Add(SearchUserTextBox);
        AdminFilterPanel.Controls.Add(SearchUserLabel);
        AdminFilterPanel.Dock = DockStyle.Top;
        AdminFilterPanel.Location = new Point(10, 60);
        AdminFilterPanel.Name = "AdminFilterPanel";
        AdminFilterPanel.Size = new Size(972, 42);
        AdminFilterPanel.TabIndex = 2;
        // 
        // FilterUserRoleComboBox
        // 
        FilterUserRoleComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        FilterUserRoleComboBox.FormattingEnabled = true;
        FilterUserRoleComboBox.Items.AddRange(new object[] { "Все пользователи", "Только User", "Только Admin", "Заблокированные" });
        FilterUserRoleComboBox.Location = new Point(435, 8);
        FilterUserRoleComboBox.Name = "FilterUserRoleComboBox";
        FilterUserRoleComboBox.Size = new Size(190, 25);
        FilterUserRoleComboBox.TabIndex = 1;
        // 
        // FilterUserRoleLabel
        // 
        FilterUserRoleLabel.AutoSize = true;
        FilterUserRoleLabel.Location = new Point(340, 11);
        FilterUserRoleLabel.Name = "FilterUserRoleLabel";
        FilterUserRoleLabel.Size = new Size(93, 19);
        FilterUserRoleLabel.TabIndex = 2;
        FilterUserRoleLabel.Text = "Фильтр роли:";
        // 
        // SearchUserTextBox
        // 
        SearchUserTextBox.Location = new Point(100, 8);
        SearchUserTextBox.Name = "SearchUserTextBox";
        SearchUserTextBox.PlaceholderText = "Введите логин...";
        SearchUserTextBox.Size = new Size(220, 25);
        SearchUserTextBox.TabIndex = 0;
        // 
        // SearchUserLabel
        // 
        SearchUserLabel.AutoSize = true;
        SearchUserLabel.Location = new Point(0, 11);
        SearchUserLabel.Name = "SearchUserLabel";
        SearchUserLabel.Size = new Size(98, 19);
        SearchUserLabel.TabIndex = 3;
        SearchUserLabel.Text = "Поиск логина:";
        // 
        // HabitFilterPanel
        // 
        HabitFilterPanel.Controls.Add(SortHabitsComboBox);
        HabitFilterPanel.Controls.Add(SortHabitsLabel);
        HabitFilterPanel.Controls.Add(SearchHabitTextBox);
        HabitFilterPanel.Controls.Add(SearchHabitLabel);
        HabitFilterPanel.Dock = DockStyle.Top;
        HabitFilterPanel.Location = new Point(10, 60);
        HabitFilterPanel.Name = "HabitFilterPanel";
        HabitFilterPanel.Size = new Size(972, 42);
        HabitFilterPanel.TabIndex = 2;
        // 
        // SortHabitsComboBox
        // 
        SortHabitsComboBox.DropDownStyle = ComboBoxStyle.DropDownList;
        SortHabitsComboBox.FormattingEnabled = true;
        SortHabitsComboBox.Items.AddRange(new object[] { "По дате (сначала новые)", "По дате (сначала старые)", "По дням (убывание)", "По сэкономленным деньгам (убывание)", "По названию (А — Я)" });
        SortHabitsComboBox.Location = new Point(395, 8);
        SortHabitsComboBox.Name = "SortHabitsComboBox";
        SortHabitsComboBox.Size = new Size(250, 25);
        SortHabitsComboBox.TabIndex = 1;
        // 
        // SortHabitsLabel
        // 
        SortHabitsLabel.AutoSize = true;
        SortHabitsLabel.Location = new Point(305, 11);
        SortHabitsLabel.Name = "SortHabitsLabel";
        SortHabitsLabel.Size = new Size(88, 19);
        SortHabitsLabel.TabIndex = 2;
        SortHabitsLabel.Text = "Сортировка:";
        // 
        // SearchHabitTextBox
        // 
        SearchHabitTextBox.Location = new Point(55, 8);
        SearchHabitTextBox.Name = "SearchHabitTextBox";
        SearchHabitTextBox.PlaceholderText = "Название привычки...";
        SearchHabitTextBox.Size = new Size(230, 25);
        SearchHabitTextBox.TabIndex = 0;
        // 
        // SearchHabitLabel
        // 
        SearchHabitLabel.AutoSize = true;
        SearchHabitLabel.Location = new Point(0, 11);
        SearchHabitLabel.Name = "SearchHabitLabel";
        SearchHabitLabel.Size = new Size(51, 19);
        SearchHabitLabel.TabIndex = 3;
        SearchHabitLabel.Text = "Поиск:";
        // 
        // TopPanel
        // 
        TopPanel.BackColor = Color.FromArgb(0, 160, 138);
        TopPanel.Controls.Add(UserInfoLabel);
        TopPanel.Controls.Add(LogoutButton);
        TopPanel.Controls.Add(SaveToDbButton);
        TopPanel.Dock = DockStyle.Top;
        TopPanel.Location = new Point(0, 0);
        TopPanel.Name = "TopPanel";
        TopPanel.Size = new Size(1000, 55);
        TopPanel.TabIndex = 0;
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
        // LogoutButton
        // 
        LogoutButton.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        LogoutButton.BackColor = Color.FromArgb(220, 53, 69);
        LogoutButton.FlatAppearance.BorderSize = 0;
        LogoutButton.FlatStyle = FlatStyle.Flat;
        LogoutButton.Font = new Font("Segoe UI", 9.5F);
        LogoutButton.ForeColor = Color.Black;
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
        SaveToDbButton.BackColor = Color.FromArgb(255, 164, 0);
        SaveToDbButton.FlatAppearance.BorderSize = 0;
        SaveToDbButton.FlatStyle = FlatStyle.Flat;
        SaveToDbButton.Font = new Font("Segoe UI", 9.5F);
        SaveToDbButton.ForeColor = Color.Black;
        SaveToDbButton.Location = new Point(730, 11);
        SaveToDbButton.Name = "SaveToDbButton";
        SaveToDbButton.Size = new Size(140, 32);
        SaveToDbButton.TabIndex = 2;
        SaveToDbButton.Text = "Синхронизация БД";
        SaveToDbButton.UseVisualStyleBackColor = false;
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
        HabitsTabPage.BackColor = Color.FromArgb(0, 160, 138);
        HabitsTabPage.Controls.Add(HabitsDataGridView);
        HabitsTabPage.Controls.Add(HabitFilterPanel);
        HabitsTabPage.Controls.Add(HabitActionsPanel);
        HabitsTabPage.Location = new Point(4, 26);
        HabitsTabPage.Name = "HabitsTabPage";
        HabitsTabPage.Padding = new Padding(10);
        HabitsTabPage.Size = new Size(992, 535);
        HabitsTabPage.TabIndex = 0;
        HabitsTabPage.Text = "Мои привычки";
        // 
        // HabitsDataGridView
        // 
        HabitsDataGridView.AllowUserToAddRows = false;
        dataGridViewCellStyle38.BackColor = Color.PaleTurquoise;
        dataGridViewCellStyle38.ForeColor = Color.Black;
        dataGridViewCellStyle38.SelectionBackColor = Color.PaleTurquoise;
        dataGridViewCellStyle38.SelectionForeColor = Color.Black;
        HabitsDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle38;
        HabitsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        HabitsDataGridView.BackgroundColor = Color.DarkSlateGray;
        dataGridViewCellStyle39.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle39.BackColor = Color.FromArgb(255, 164, 0);
        dataGridViewCellStyle39.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle39.ForeColor = Color.Black;
        dataGridViewCellStyle39.SelectionBackColor = Color.FromArgb(255, 164, 0);
        dataGridViewCellStyle39.SelectionForeColor = Color.Black;
        dataGridViewCellStyle39.WrapMode = DataGridViewTriState.True;
        HabitsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle39;
        HabitsDataGridView.Dock = DockStyle.Fill;
        HabitsDataGridView.EnableHeadersVisualStyles = false;
        HabitsDataGridView.Location = new Point(10, 102);
        HabitsDataGridView.MultiSelect = false;
        HabitsDataGridView.Name = "HabitsDataGridView";
        HabitsDataGridView.ReadOnly = true;
        dataGridViewCellStyle40.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle40.BackColor = Color.FromArgb(0, 160, 138);
        dataGridViewCellStyle40.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle40.ForeColor = Color.Black;
        dataGridViewCellStyle40.SelectionBackColor = Color.FromArgb(0, 160, 138);
        dataGridViewCellStyle40.SelectionForeColor = Color.Black;
        dataGridViewCellStyle40.WrapMode = DataGridViewTriState.True;
        HabitsDataGridView.RowHeadersDefaultCellStyle = dataGridViewCellStyle40;
        HabitsDataGridView.RowHeadersVisible = false;
        dataGridViewCellStyle41.BackColor = Color.FromArgb(0, 160, 138);
        dataGridViewCellStyle41.ForeColor = Color.Black;
        dataGridViewCellStyle41.SelectionBackColor = Color.FromArgb(0, 160, 138);
        dataGridViewCellStyle41.SelectionForeColor = Color.Black;
        HabitsDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle41;
        HabitsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        HabitsDataGridView.Size = new Size(972, 423);
        HabitsDataGridView.TabIndex = 1;
        // 
        // HabitActionsPanel
        // 
        HabitActionsPanel.BackColor = Color.FromArgb(0, 160, 138);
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
        DeleteHabitButton.BackColor = Color.FromArgb(220, 53, 69);
        DeleteHabitButton.FlatAppearance.BorderSize = 0;
        DeleteHabitButton.FlatStyle = FlatStyle.Flat;
        DeleteHabitButton.ForeColor = Color.Black;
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
        SummaryStatsLabel.ForeColor = Color.Black;
        SummaryStatsLabel.Location = new Point(520, 14);
        SummaryStatsLabel.Name = "SummaryStatsLabel";
        SummaryStatsLabel.Size = new Size(445, 22);
        SummaryStatsLabel.TabIndex = 3;
        SummaryStatsLabel.Text = "Сэкономлено: 0 руб. | 0 ч. 0 мин.";
        SummaryStatsLabel.TextAlign = ContentAlignment.MiddleRight;
        // 
        // RelapseButton
        // 
        RelapseButton.BackColor = Color.FromArgb(255, 164, 0);
        RelapseButton.FlatAppearance.BorderSize = 0;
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
        AddHabitButton.BackColor = Color.FromArgb(255, 164, 0);
        AddHabitButton.FlatAppearance.BorderSize = 0;
        AddHabitButton.FlatStyle = FlatStyle.Flat;
        AddHabitButton.ForeColor = Color.Black;
        AddHabitButton.Location = new Point(0, 6);
        AddHabitButton.Name = "AddHabitButton";
        AddHabitButton.Size = new Size(165, 36);
        AddHabitButton.TabIndex = 0;
        AddHabitButton.Text = "+ Добавить привычку";
        AddHabitButton.UseVisualStyleBackColor = false;
        // 
        // StatsTabPage
        // 
        StatsTabPage.BackColor = Color.FromArgb(0, 160, 138);
        StatsTabPage.Controls.Add(HabitsPieChart);
        StatsTabPage.Controls.Add(MoneyCartesianChart);
        StatsTabPage.Location = new Point(4, 26);
        StatsTabPage.Name = "StatsTabPage";
        StatsTabPage.Padding = new Padding(10);
        StatsTabPage.Size = new Size(992, 535);
        StatsTabPage.TabIndex = 1;
        StatsTabPage.Text = "Статистика и графики";
        // 
        // HabitsPieChart
        // 
        HabitsPieChart.AutoUpdateEnabled = true;
        HabitsPieChart.ChartTheme = null;
        skDefaultLegend7.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend7.Content = null;
        skDefaultLegend7.IsValid = false;
        skDefaultLegend7.Opacity = 1F;
        padding13.Bottom = 0F;
        padding13.Left = 0F;
        padding13.Right = 0F;
        padding13.Top = 0F;
        skDefaultLegend7.Padding = padding13;
        skDefaultLegend7.RemoveOnCompleted = false;
        skDefaultLegend7.RotateTransform = 0F;
        skDefaultLegend7.X = 0F;
        skDefaultLegend7.Y = 0F;
        HabitsPieChart.Legend = skDefaultLegend7;
        HabitsPieChart.Location = new Point(570, 15);
        HabitsPieChart.Name = "HabitsPieChart";
        HabitsPieChart.Size = new Size(405, 495);
        HabitsPieChart.TabIndex = 1;
        skDefaultTooltip7.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip7.Content = null;
        skDefaultTooltip7.IsValid = false;
        skDefaultTooltip7.Opacity = 1F;
        padding14.Bottom = 0F;
        padding14.Left = 0F;
        padding14.Right = 0F;
        padding14.Top = 0F;
        skDefaultTooltip7.Padding = padding14;
        skDefaultTooltip7.RemoveOnCompleted = false;
        skDefaultTooltip7.RotateTransform = 0F;
        skDefaultTooltip7.Wedge = 10;
        skDefaultTooltip7.X = 0F;
        skDefaultTooltip7.Y = 0F;
        HabitsPieChart.Tooltip = skDefaultTooltip7;
        HabitsPieChart.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
        // 
        // MoneyCartesianChart
        // 
        MoneyCartesianChart.AutoUpdateEnabled = true;
        MoneyCartesianChart.ChartTheme = null;
        skDefaultLegend8.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultLegend8.Content = null;
        skDefaultLegend8.IsValid = false;
        skDefaultLegend8.Opacity = 1F;
        padding15.Bottom = 0F;
        padding15.Left = 0F;
        padding15.Right = 0F;
        padding15.Top = 0F;
        skDefaultLegend8.Padding = padding15;
        skDefaultLegend8.RemoveOnCompleted = false;
        skDefaultLegend8.RotateTransform = 0F;
        skDefaultLegend8.X = 0F;
        skDefaultLegend8.Y = 0F;
        MoneyCartesianChart.Legend = skDefaultLegend8;
        MoneyCartesianChart.Location = new Point(15, 15);
        MoneyCartesianChart.MatchAxesScreenDataRatio = false;
        MoneyCartesianChart.Name = "MoneyCartesianChart";
        MoneyCartesianChart.Size = new Size(540, 495);
        MoneyCartesianChart.TabIndex = 0;
        skDefaultTooltip8.AnimationsSpeed = TimeSpan.Parse("00:00:00.1500000");
        skDefaultTooltip8.Content = null;
        skDefaultTooltip8.IsValid = false;
        skDefaultTooltip8.Opacity = 1F;
        padding16.Bottom = 0F;
        padding16.Left = 0F;
        padding16.Right = 0F;
        padding16.Top = 0F;
        skDefaultTooltip8.Padding = padding16;
        skDefaultTooltip8.RemoveOnCompleted = false;
        skDefaultTooltip8.RotateTransform = 0F;
        skDefaultTooltip8.Wedge = 10;
        skDefaultTooltip8.X = 0F;
        skDefaultTooltip8.Y = 0F;
        MoneyCartesianChart.Tooltip = skDefaultTooltip8;
        MoneyCartesianChart.TooltipFindingStrategy = LiveChartsCore.Measure.TooltipFindingStrategy.Automatic;
        MoneyCartesianChart.UpdaterThrottler = TimeSpan.Parse("00:00:00.0500000");
        // 
        // AchievementsTabPage
        // 
        AchievementsTabPage.BackColor = Color.FromArgb(0, 160, 138);
        AchievementsTabPage.Controls.Add(AchievementsDataGridView);
        AchievementsTabPage.Location = new Point(4, 26);
        AchievementsTabPage.Name = "AchievementsTabPage";
        AchievementsTabPage.Padding = new Padding(10);
        AchievementsTabPage.Size = new Size(992, 535);
        AchievementsTabPage.TabIndex = 2;
        AchievementsTabPage.Text = "Достижения";
        // 
        // AchievementsDataGridView
        // 
        AchievementsDataGridView.AllowUserToAddRows = false;
        dataGridViewCellStyle42.BackColor = Color.PaleTurquoise;
        dataGridViewCellStyle42.ForeColor = Color.Black;
        dataGridViewCellStyle42.SelectionBackColor = Color.PaleTurquoise;
        dataGridViewCellStyle42.SelectionForeColor = Color.Black;
        AchievementsDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle42;
        AchievementsDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        AchievementsDataGridView.BackgroundColor = Color.DarkSlateGray;
        dataGridViewCellStyle43.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle43.BackColor = Color.FromArgb(255, 164, 0);
        dataGridViewCellStyle43.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle43.ForeColor = Color.Black;
        dataGridViewCellStyle43.SelectionBackColor = Color.FromArgb(255, 164, 0);
        dataGridViewCellStyle43.SelectionForeColor = Color.Black;
        dataGridViewCellStyle43.WrapMode = DataGridViewTriState.True;
        AchievementsDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle43;
        AchievementsDataGridView.Dock = DockStyle.Fill;
        AchievementsDataGridView.EnableHeadersVisualStyles = false;
        AchievementsDataGridView.Location = new Point(10, 10);
        AchievementsDataGridView.Name = "AchievementsDataGridView";
        AchievementsDataGridView.ReadOnly = true;
        AchievementsDataGridView.RowHeadersVisible = false;
        dataGridViewCellStyle44.BackColor = Color.FromArgb(0, 160, 138);
        dataGridViewCellStyle44.ForeColor = Color.Black;
        dataGridViewCellStyle44.SelectionBackColor = Color.FromArgb(0, 160, 138);
        dataGridViewCellStyle44.SelectionForeColor = Color.Black;
        AchievementsDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle44;
        AchievementsDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AchievementsDataGridView.Size = new Size(972, 515);
        AchievementsDataGridView.TabIndex = 0;
        // 
        // AdminTabPage
        // 
        AdminTabPage.BackColor = Color.FromArgb(0, 160, 138);
        AdminTabPage.Controls.Add(UsersDataGridView);
        AdminTabPage.Controls.Add(AdminFilterPanel);
        AdminTabPage.Controls.Add(AdminActionsPanel);
        AdminTabPage.Location = new Point(4, 26);
        AdminTabPage.Name = "AdminTabPage";
        AdminTabPage.Padding = new Padding(10);
        AdminTabPage.Size = new Size(992, 535);
        AdminTabPage.TabIndex = 3;
        AdminTabPage.Text = "Администрирование";
        // 
        // UsersDataGridView
        // 
        UsersDataGridView.AllowUserToAddRows = false;
        dataGridViewCellStyle34.BackColor = Color.PaleTurquoise;
        dataGridViewCellStyle34.ForeColor = Color.Black;
        dataGridViewCellStyle34.SelectionBackColor = Color.PaleTurquoise;
        dataGridViewCellStyle34.SelectionForeColor = Color.Black;
        UsersDataGridView.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle34;
        UsersDataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        UsersDataGridView.BackgroundColor = Color.DarkSlateGray;
        dataGridViewCellStyle35.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle35.BackColor = Color.FromArgb(255, 164, 0);
        dataGridViewCellStyle35.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle35.ForeColor = Color.Black;
        dataGridViewCellStyle35.SelectionBackColor = Color.FromArgb(255, 164, 0);
        dataGridViewCellStyle35.SelectionForeColor = Color.Black;
        dataGridViewCellStyle35.WrapMode = DataGridViewTriState.True;
        UsersDataGridView.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle35;
        UsersDataGridView.Dock = DockStyle.Fill;
        UsersDataGridView.EnableHeadersVisualStyles = false;
        UsersDataGridView.Location = new Point(10, 102);
        UsersDataGridView.MultiSelect = false;
        UsersDataGridView.Name = "UsersDataGridView";
        UsersDataGridView.ReadOnly = true;
        dataGridViewCellStyle36.Alignment = DataGridViewContentAlignment.MiddleLeft;
        dataGridViewCellStyle36.BackColor = Color.FromArgb(255, 164, 0);
        dataGridViewCellStyle36.Font = new Font("Segoe UI", 10F);
        dataGridViewCellStyle36.ForeColor = Color.Black;
        dataGridViewCellStyle36.SelectionBackColor = Color.FromArgb(255, 164, 0);
        dataGridViewCellStyle36.SelectionForeColor = Color.Black;
        dataGridViewCellStyle36.WrapMode = DataGridViewTriState.True;
        UsersDataGridView.RowHeadersDefaultCellStyle = dataGridViewCellStyle36;
        UsersDataGridView.RowHeadersVisible = false;
        dataGridViewCellStyle37.BackColor = Color.FromArgb(0, 160, 138);
        dataGridViewCellStyle37.ForeColor = Color.Black;
        dataGridViewCellStyle37.SelectionBackColor = Color.FromArgb(0, 160, 138);
        dataGridViewCellStyle37.SelectionForeColor = Color.Black;
        UsersDataGridView.RowsDefaultCellStyle = dataGridViewCellStyle37;
        UsersDataGridView.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        UsersDataGridView.Size = new Size(972, 423);
        UsersDataGridView.TabIndex = 1;
        // 
        // AdminActionsPanel
        // 
        AdminActionsPanel.BackColor = Color.FromArgb(0, 160, 138);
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
        PromoteAdminButton.BackColor = Color.FromArgb(255, 164, 0);
        PromoteAdminButton.FlatAppearance.BorderSize = 0;
        PromoteAdminButton.FlatStyle = FlatStyle.Flat;
        PromoteAdminButton.ForeColor = Color.Black;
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
        ToggleBlockUserButton.FlatAppearance.BorderSize = 0;
        ToggleBlockUserButton.FlatStyle = FlatStyle.Flat;
        ToggleBlockUserButton.ForeColor = Color.Black;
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
        // ExportReportButton
        // 
        ExportReportButton.BackColor = Color.FromArgb(255, 164, 0);
        ExportReportButton.FlatAppearance.BorderSize = 0;
        ExportReportButton.FlatStyle = FlatStyle.Flat;
        ExportReportButton.ForeColor = Color.Black;
        ExportReportButton.Location = new Point(739, 3);
        ExportReportButton.Name = "ExportReportButton";
        ExportReportButton.Size = new Size(230, 36);
        ExportReportButton.TabIndex = 4;
        ExportReportButton.Text = "Экспорт отчета (PDF)";
        ExportReportButton.UseVisualStyleBackColor = false;
        ExportReportButton.Click += ExportReportButton_Click;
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
        AdminFilterPanel.ResumeLayout(false);
        AdminFilterPanel.PerformLayout();
        HabitFilterPanel.ResumeLayout(false);
        HabitFilterPanel.PerformLayout();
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
    private Panel HabitFilterPanel;
    private Label SearchHabitLabel;
    private TextBox SearchHabitTextBox;
    private Label SortHabitsLabel;
    private ComboBox SortHabitsComboBox;
    private Panel AdminFilterPanel;
    private Label SearchUserLabel;
    private TextBox SearchUserTextBox;
    private Label FilterUserRoleLabel;
    private ComboBox FilterUserRoleComboBox;
    private Button ExportReportButton;
}