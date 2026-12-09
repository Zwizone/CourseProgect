using HabitTracker.Models;

namespace HabitTracker.Services;

/// <summary>
/// Статический класс для хранения данных текущей сессии пользователя в памяти приложения.
/// </summary>
public static class SessionManager
{
    /// <summary>
    /// Текущий авторизованный пользователь (null, если вход еще не выполнен).
    /// </summary>
    public static User? CurrentUser { get; private set; }

    /// <summary>
    /// Признак того, что приложение запущено в гостевом демо-режиме (без сохранения в БД).
    /// </summary>
    public static bool IsGuest => CurrentUser?.Role?.Name == "Guest";

    /// <summary>
    /// Признак того, что текущий пользователь имеет права администратора.
    /// </summary>
    public static bool IsAdmin => CurrentUser?.Role?.Name == "Admin";

    /// <summary>
    /// Устанавливает текущего пользователя при успешном входе.
    /// </summary>
    public static void Login(User user)
    {
        ArgumentNullException.ThrowIfNull(user);
        CurrentUser = user;
    }

    /// <summary>
    /// Очищает данные текущей сессии при выходе из аккаунта.
    /// </summary>
    public static void Logout()
    {
        CurrentUser = null;
    }
}
