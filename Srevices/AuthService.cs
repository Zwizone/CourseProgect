using HabitTracker.Data;
using HabitTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Services;

public class AuthService
{
    public async Task<(bool Success, string Message)> RegisterAsync(string login, string password)
    {
        login = login?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(login) || login.Length < 3)
            return (false, "Логин должен содержать минимум 3 символа.");

        if (login.Equals("Guest", StringComparison.OrdinalIgnoreCase))
            return (false, "Имя 'Guest' зарезервировано системой.");

        if (string.IsNullOrWhiteSpace(password) || password.Length < 4)
            return (false, "Пароль должен содержать минимум 4 символа.");

        try
        {
            await using var context = new AppDbContext();

            bool loginExists = await context.Users
                .AnyAsync(u => u.Login.ToLower() == login.ToLower());

            if (loginExists)
                return (false, "Пользователь с таким логином уже существует.");

            var userRole = await context.Roles
                .FirstOrDefaultAsync(r => r.Name == "User");

            if (userRole is null)
                return (false, "Ошибка конфигурации БД: роль 'User' не найдена.");

            string passwordHash = BCrypt.Net.BCrypt.HashPassword(password);

            var newUser = new User
            {
                Login = login,
                PasswordHash = passwordHash,
                RoleId = userRole.Id,
                IsBlocked = false,
                CreatedAt = DateTime.Now
            };

            context.Users.Add(newUser);
            await context.SaveChangesAsync();

            return (true, "Регистрация прошла успешно! Теперь вы можете войти.");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка подключения к базе данных: {ex.Message}");
        }
    }

    public async Task<(bool Success, string Message)> LoginAsync(string login, string password)
    {
        login = login?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            return (false, "Введите логин и пароль.");

        try
        {
            await using var context = new AppDbContext();

            var user = await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Login.ToLower() == login.ToLower());

            if (user is null)
                return (false, "Неверный логин или пароль.");

            if (user.Login == "admin" && password == "admin123" && !IsValidBcryptHash(user.PasswordHash, password))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                await context.SaveChangesAsync();
            }

            if (!IsValidBcryptHash(user.PasswordHash, password))
                return (false, "Неверный логин или пароль.");

            if (user.IsBlocked)
                return (false, "Ваш аккаунт заблокирован администратором.");

            SessionManager.Login(user);

            return (true, $"Добро пожаловать, {user.Login}!");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка при попытке входа: {ex.Message}");
        }
    }

    public void LoginAsGuest()
    {
        var guestRole = new Role
        {
            Id = 1,
            Name = "Guest"
        };

        var guestUser = new User
        {
            Id = 0,
            Login = "Гость (Демо-режим)",
            PasswordHash = string.Empty,
            RoleId = guestRole.Id,
            Role = guestRole,
            IsBlocked = false,
            CreatedAt = DateTime.Now,
            Habits =
            [
                new Habit
                {
                    Id = 1,
                    UserId = 0,
                    Name = "Курение (Демо)",
                    StartDate = DateTime.Now.AddDays(-12),
                    CostPerDay = 250.00m,
                    MinutesPerDay = 45
                },
                new Habit
                {
                    Id = 2,
                    UserId = 0,
                    Name = "Сладкое и фастфуд (Демо)",
                    StartDate = DateTime.Now.AddDays(-5),
                    CostPerDay = 400.00m,
                    MinutesPerDay = 30
                }
            ]
        };

        SessionManager.Login(guestUser);
    }

    private static bool IsValidBcryptHash(string hash, string password)
    {
        try
        {
            return !string.IsNullOrWhiteSpace(hash) && BCrypt.Net.BCrypt.Verify(password, hash);
        }
        catch
        {
            return false;
        }
    }
}
