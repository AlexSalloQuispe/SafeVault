-- Esquema de la base de datos (se puede ejecutar en SQL Server o SQLite)
CREATE TABLE Users (
    UserID INTEGER PRIMARY KEY AUTOINCREMENT,
    Username TEXT NOT NULL UNIQUE,
    Email TEXT NOT NULL,
    PasswordHash TEXT NOT NULL,
    Role TEXT NOT NULL DEFAULT 'User'  -- 'Admin' o 'User'
);

-- Insertar un usuario admin de ejemplo (contraseña: Admin123! hasheada con BCrypt)
INSERT INTO Users (Username, Email, PasswordHash, Role) 
VALUES ('admin', 'admin@example.com', '$2a$11$Jg0a7Yq8l9X8pZ1o5f6QeO3hLmNpR7sTvWxYzAbCdEfGhIjKlMnOpQ', 'Admin');