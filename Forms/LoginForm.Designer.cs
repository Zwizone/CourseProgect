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

    #region Windows Form Designer generated code

    private void InitializeComponent()
    {
        TitleLabel = new Label();
        LoginLabel = new Label();
        LoginTextBox = new TextBox();
        PasswordLabel = new Label();
        PasswordTextBox = new TextBox();
        LoginButton = new Button();
        this.RegisterButton = new Button();
        GuestButton = new Button();
        SuspendLayout();
        // 
        // lblTitle
        // 
        TitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        TitleLabel.ForeColor = Color.FromArgb(33, 37, 41);
        TitleLabel.Location = new Point(30, 25);
        TitleLabel.Name = "lblTitle";
        TitleLabel.Size = new Size(340, 35);
        TitleLabel.TabIndex = 0;
        TitleLabel.Text = "Трекер вредных привычек";
        TitleLabel.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblLogin
        // 
        LoginLabel.AutoSize = true;
        LoginLabel.Font = new Font("Segoe UI", 10F);
        LoginLabel.Location = new Point(40, 80);
        LoginLabel.Name = "lblLogin";
        LoginLabel.Size = new Size(50, 19);
        LoginLabel.TabIndex = 1;
        LoginLabel.Text = "Логин:";
        // 
        // txtLogin
        // 
        LoginTextBox.Font = new Font("Segoe UI", 11F);
        LoginTextBox.Location = new Point(40, 103);
        LoginTextBox.Name = "txtLogin";
        LoginTextBox.Size = new Size(320, 27);
        LoginTextBox.TabIndex = 2;
        // 
        // lblPassword
        // 
        PasswordLabel.AutoSize = true;
        PasswordLabel.Font = new Font("Segoe UI", 10F);
        PasswordLabel.Location = new Point(40, 145);
        PasswordLabel.Name = "lblPassword";
        PasswordLabel.Size = new Size(59, 19);
        PasswordLabel.TabIndex = 3;
        PasswordLabel.Text = "Пароль:";
        // 
        // txtPassword
        // 
        PasswordTextBox.Font = new Font("Segoe UI", 11F);
        PasswordTextBox.Location = new Point(40, 168);
        PasswordTextBox.Name = "txtPassword";
        PasswordTextBox.Size = new Size(320, 27);
        PasswordTextBox.TabIndex = 4;
        PasswordTextBox.UseSystemPasswordChar = true;
        // 
        // btnLogin
        // 
        LoginButton.BackColor = Color.FromArgb(25, 135, 84);
        LoginButton.FlatStyle = FlatStyle.Flat;
        LoginButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        LoginButton.ForeColor = Color.White;
        LoginButton.Location = new Point(40, 218);
        LoginButton.Name = "btnLogin";
        LoginButton.Size = new Size(155, 38);
        LoginButton.TabIndex = 5;
        LoginButton.Text = "Войти";
        LoginButton.UseVisualStyleBackColor = false;
        LoginButton.Click += btnLogin_Click;
        // 
        // RegisterButton
        // 
        this.RegisterButton.BackColor = Color.FromArgb(13, 110, 253);
        this.RegisterButton.FlatStyle = FlatStyle.Flat;
        this.RegisterButton.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
        this.RegisterButton.ForeColor = Color.White;
        this.RegisterButton.Location = new Point(205, 218);
        this.RegisterButton.Name = "RegisterButton";
        this.RegisterButton.Size = new Size(155, 38);
        this.RegisterButton.TabIndex = 6;
        this.RegisterButton.Text = "Регистрация";
        this.RegisterButton.UseVisualStyleBackColor = false;
        this.RegisterButton.Click += btnRegister_Click;
        // 
        // GuestButton
        // 
        GuestButton.BackColor = Color.FromArgb(108, 117, 125);
        GuestButton.FlatStyle = FlatStyle.Flat;
        GuestButton.Font = new Font("Segoe UI", 10F);
        GuestButton.ForeColor = Color.White;
        GuestButton.Location = new Point(40, 270);
        GuestButton.Name = "GuestButton";
        GuestButton.Size = new Size(320, 35);
        GuestButton.TabIndex = 7;
        GuestButton.Text = "Войти как гость (Демо-режим)";
        GuestButton.UseVisualStyleBackColor = false;
        GuestButton.Click += btnGuest_Click;
        // 
        // LoginForm
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(400, 335);
        Controls.Add(GuestButton);
        Controls.Add(this.RegisterButton);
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

    #endregion

    private Label TitleLabel;
    private Label LoginLabel;
    private TextBox LoginTextBox;
    private Label PasswordLabel;
    private TextBox PasswordTextBox;
    private Button LoginButton;
    private Button RegisterButton;
    private Button GuestButton;
}
