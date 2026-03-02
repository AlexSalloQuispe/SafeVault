using Microsoft.EntityFrameworkCore;
using SafeVault.Data;
using SafeVault.Models;
using BCrypt.Net;
using System.Threading.Tasks;

namespace SafeVault.Services
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Registro de nuevo usuario con hash de contraseña
        public async Task<bool> RegisterAsync(RegisterViewModel model)
        {
            // Validar que el usuario no exista (consulta parametrizada mediante EF Core)
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == model.Username);
            if (existingUser != null)
                return false;

            // Crear nuevo usuario con hash de contraseña
            var user = new User
            {
                Username = model.Username,
                Email = model.Email,
                PasswordHash = BCrypt.HashPassword(model.Password), // Hash seguro
                Role = "User" // Por defecto usuario normal
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            return true;
        }

        // Autenticación: verifica credenciales
        public async Task<User> AuthenticateAsync(string username, string password)
        {
            // Consulta parametrizada (EF Core ya lo hace)
            var user = await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
            if (user == null)
                return null;

            // Verificar contraseña con BCrypt
            bool validPassword = BCrypt.Verify(password, user.PasswordHash);
            if (!validPassword)
                return null;

            return user;
        }

        public async Task<User> GetUserByUsernameAsync(string username)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Username == username);
        }
    }
}