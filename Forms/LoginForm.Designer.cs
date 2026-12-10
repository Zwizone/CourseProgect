namespace HabitTracker.Forms;

partial class LoginForm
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
        TitleLabel = new Label();
        LoginLabel = new Label();
        LoginTextBox = new TextBox();
        PasswordLabel = new Label();
        PasswordTextBox = new TextBox();
        LoginButton = new Button();
        RegisterButton = new Button();
        GuestButton = new Button();
        SuspendLayout();
        // 
        // TitleLabel
        // 
        TitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        TitleLabel.ForeColor = Color.FromArgb(33, 37, 41);
        TitleLabel.Location = new Point(30, 25);
        TitleLabel.Name = "TitleLabel";
        TitleLabel.Size = new Size(340, 35);
        TitleLabel.TabIndex = 0;
        TitleLabel.Text = "Трекер вредных привычек";
        TitleLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // LoginLabel
        // 
        LoginLabel.AutoSize = true;
        LoginLabel.Font = new Font("Segoe UI", 10F);
        LoginLabel.Location = new Point(40, 80);
        LoginLabel.Name = "LoginLabel";
        LoginLabel.Size = new Size(50, 19);
        LoginLabel.TabIndex = 1;
        LoginLabel.Text = "Логин:";
        // 
        // LoginTextBox
        // 
        LoginTextBox.Font = new Font("Segoe UI", 11F);
        LoginTextBox.Location = new Point(40, 103);
        LoginTextBox.Name = "LoginTextBox";
        LoginTextBox.Size = new Size(320, 27);
        LoginTextBox.TabIndex = 2;
        // 
        // PasswordLabel
        // 
        PasswordLabel.AutoSize = true;
        PasswordLabel.Font = new Font("Segoe UI", 10F);
        PasswordLabel.Location = new Point(40, 145);
        PasswordLabel.Name = "PasswordLabel";
        PasswordLabel.Size = new Size(59, 19);
        PasswordLabel.TabIndex = 3;
        PasswordLabel.Text = "Пароль:";
        // 
        // PasswordTextBox
        // 
        PasswordTextBox.Font = new Font("Segoe UI", 11F);
        PasswordTextBox.Location = new Point(40, 168);
        PasswordTextBox.Name = "PasswordTextBox";
        PasswordTextBox.Size = new Size(320, 27);
        PasswordTextBox.TabIndex = 4;
        PasswordTextBox.UseSystemPasswordChar = true;
        // 
        // LoginButton
        // 
        LoginButton.BackColor = Color.FromArgb(220, 53, 69);
        LoginButton.FlatAppearance.BorderColor = Color.FromArgb(246, 0, 24);
        LoginButton.FlatAppearance.BorderSize = 0;
        LoginButton.FlatStyle = FlatStyle.Flat;
        LoginButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        LoginButton.ForeColor = Color.Black;
        LoginButton.Location = new Point(40, 218);
        LoginButton.Name = "LoginButton";
        LoginButton.Size = new Size(155, 38);
        LoginButton.TabIndex = 5;
        LoginButton.Text = "Войти";
        LoginButton.UseVisualStyleBackColor = false;
        LoginButton.Click += LoginButton_Click;
        // 
        // RegisterButton
        // 
        RegisterButton.BackColor = Color.FromArgb(255, 164, 0);
        RegisterButton.FlatAppearance.BorderColor = Color.FromArgb(255, 164, 0);
        RegisterButton.FlatAppearance.BorderSize = 0;
        RegisterButton.FlatStyle = FlatStyle.Flat;
        RegisterButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        RegisterButton.ForeColor = Color.Black;
        RegisterButton.Location = new Point(205, 218);
        RegisterButton.Name = "RegisterButton";
        RegisterButton.Size = new Size(155, 38);
        RegisterButton.TabIndex = 6;
        RegisterButton.Text = "Регистрация";
        RegisterButton.UseVisualStyleBackColor = false;
        RegisterButton.Click += RegisterButton_Click;
        // 
        // GuestButton
        // 
        GuestButton.BackColor = Color.FromArgb(108, 117, 125);
        GuestButton.FlatAppearance.BorderColor = Color.FromArgb(108, 117, 125);
        GuestButton.FlatAppearance.BorderSize = 0;
        GuestButton.FlatStyle = FlatStyle.Flat;
        GuestButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        GuestButton.ForeColor = Color.Black;
        GuestButton.Location = new Point(40, 270);
        GuestButton.Name = "GuestButton";
        GuestButton.Size = new Size(320, 35);
        GuestButton.TabIndex = 7;
        GuestButton.Text = "Войти как гость (Демо-режим)";
        GuestButton.UseVisualStyleBackColor = false;
        GuestButton.Click += GuestButton_Click;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.FromArgb(0, 160, 138);
        ClientSize = new Size(400, 335);
        Controls.Add(GuestButton);
        Controls.Add(RegisterButton);
        Controls.Add(LoginButton);
        Controls.Add(PasswordTextBox);
        Controls.Add(PasswordLabel);
        Controls.Add(LoginTextBox);
        Controls.Add(LoginLabel);
        Controls.Add(TitleLabel);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Авторизация — Habit Tracker";
        ResumeLayout(false);
        PerformLayout();
    }

    private Label TitleLabel;
    private Label LoginLabel;
    private TextBox LoginTextBox;
    private Label PasswordLabel;
    private TextBox PasswordTextBox;
    private Button LoginButton;
    private Button RegisterButton;
    private Button GuestButton;
}
