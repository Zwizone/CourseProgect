using HabitTracker.Data;
using HabitTracker.Models;
using Microsoft.EntityFrameworkCore;

namespace HabitTracker.Services;

/// <summary>
/// Сервис для регистрации, аутентификации пользователей и запуска гостевого режима.
/// </summary>
public class AuthService
{
    /// <summary>
    /// Асинхронная регистрация нового пользователя с ролью 'User' по умолчанию.
    /// </summary>
    public async Task<(bool Success, string Message)> RegisterAsync(string login, string password)
    {
        // 1. Базовая валидация входных данных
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

            // 2. Проверяем, не занят ли логин
            bool loginExists = await context.Users
                .AnyAsync(u => u.Login.ToLower() == login.ToLower());

            if (loginExists)
                return (false, "Пользователь с таким логином уже существует.");

            // 3. Получаем роль 'User' из базы данных
            var userRole = await context.Roles
                .FirstOrDefaultAsync(r => r.Name == "User");

            if (userRole is null)
                return (false, "Ошибка конфигурации БД: роль 'User' не найдена.");

            // 4. Хешируем пароль с помощью BCrypt.Net-Next и создаем сущность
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

    /// <summary>
    /// Асинхронная проверка учетных данных, статуса блокировки и запуск сессии.
    /// </summary>
    public async Task<(bool Success, string Message)> LoginAsync(string login, string password)
    {
        login = login?.Trim() ?? string.Empty;

        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            return (false, "Введите логин и пароль.");

        try
        {
            await using var context = new AppDbContext();

            // Загружаем пользователя вместе с его ролью (Eager Loading через Include)
            var user = await context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Login.ToLower() == login.ToLower());

            if (user is null)
                return (false, "Неверный логин или пароль.");

            // Автоматическая страховка для предустановленного администратора из SQL-скрипта:
            // если при ручной вставке в SQL хеш был временным, обновляем его на реальный BCrypt-хеш
            if (user.Login == "admin" && password == "admin123" && !IsValidBcryptHash(user.PasswordHash, password))
            {
                user.PasswordHash = BCrypt.Net.BCrypt.HashPassword("admin123");
                await context.SaveChangesAsync();
            }

            // Проверяем соответствие пароля хешу в БД
            if (!IsValidBcryptHash(user.PasswordHash, password))
                return (false, "Неверный логин или пароль.");

            // Проверяем, не заблокирован ли аккаунт администратором
            if (user.IsBlocked)
                return (false, "Ваш аккаунт заблокирован администратором.");

            // Сохраняем пользователя в текущей сессии
            SessionManager.Login(user);

            return (true, $"Добро пожаловать, {user.Login}!");
        }
        catch (Exception ex)
        {
            return (false, $"Ошибка при попытке входа: {ex.Message}");
        }
    }

    /// <summary>
    /// Вход в гостевой демо-режим: создает виртуального пользователя в оперативной памяти без обращения к БД.
    /// </summary>
    public void LoginAsGuest()
    {
        var guestRole = new Role
        {
            Id = 1,
            Name = "Guest"
        };

        var guestUser = new User
        {
            Id = 0, // Идентификатор 0 сигнализирует о том, что запись виртуальная
            Login = "Гость (Демо-режим)",
            PasswordHash = string.Empty,
            RoleId = guestRole.Id,
            Role = guestRole,
            IsBlocked = false,
            CreatedAt = DateTime.Now,
            // Сразу добавляем пару демо-привычек в память, чтобы графики и счетчики не были пустыми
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

    /// <summary>
    /// Безопасная проверка BCrypt-хеша без выброса исключения при некорректном формате строки.
    /// </summary>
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
