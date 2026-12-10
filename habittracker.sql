CREATE DATABASE IF NOT EXISTS HabitTrackerCoursework
CHARACTER SET utf8mb4
COLLATE utf8mb4_unicode_ci;

USE HabitTrackerCoursework;

CREATE TABLE Roles (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Name VARCHAR(50) NOT NULL UNIQUE
) ENGINE=InnoDB;

INSERT INTO Roles (Name) VALUES 
    ('Guest'), 
    ('User'), 
    ('Admin');

CREATE TABLE Users (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    Login VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    RoleId INT NOT NULL,
    IsBlocked BOOLEAN NOT NULL DEFAULT FALSE,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    
    CONSTRAINT FK_Users_Roles 
        FOREIGN KEY (RoleId) REFERENCES Roles(Id)
        ON DELETE RESTRICT -- Запрещаем удаление роли, если к ней привязаны пользователи
) ENGINE=InnoDB;

-- (логин: admin, пароль: admin123)
INSERT INTO Users (Login, PasswordHash, RoleId, IsBlocked, CreatedAt)
SELECT 
    'admin', 
    '$2a$11$rB4K7L1qY.O2sX8Z9wN5MeW1tG6vJ3hP0cR8xL2mN9qW4eT7yU1iO', -- BCrypt-хеш для 'admin123'
    Id, 
    FALSE, 
    NOW()
FROM Roles 
WHERE Name = 'Admin';

CREATE TABLE Habits (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    Name VARCHAR(100) NOT NULL,
    StartDate DATETIME NOT NULL,
    CostPerDay DECIMAL(10, 2) NOT NULL DEFAULT 0.00,
    MinutesPerDay INT NOT NULL DEFAULT 0,
    
    CONSTRAINT FK_Habits_Users 
        FOREIGN KEY (UserId) REFERENCES Users(Id)
        ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE Relapses (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    HabitId INT NOT NULL,
    RelapseDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Reason VARCHAR(500) NULL,
    DaysLasted INT NOT NULL DEFAULT 0,
    
    CONSTRAINT FK_Relapses_Habits 
        FOREIGN KEY (HabitId) REFERENCES Habits(Id)
        ON DELETE CASCADE
) ENGINE=InnoDB;

CREATE TABLE UserAchievements (
    Id INT AUTO_INCREMENT PRIMARY KEY,
    UserId INT NOT NULL,
    AchievementCode VARCHAR(50) NOT NULL,
    Title VARCHAR(100) NOT NULL,
    Description VARCHAR(255) NOT NULL,
    UnlockedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,

    CONSTRAINT UQ_User_Achievement UNIQUE (UserId, AchievementCode),
    
    CONSTRAINT FK_UserAchievements_Users 
        FOREIGN KEY (UserId) REFERENCES Users(Id)
        ON DELETE CASCADE
) ENGINE=InnoDB;
