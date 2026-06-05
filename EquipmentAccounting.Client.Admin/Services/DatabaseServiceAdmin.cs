using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using EquipmentAccounting.Data;
using EquipmentAccounting.Data.Entities;

namespace EquipmentAccounting.Client.Admin.Services
{
    /// <summary>
    /// Сервис для прямого доступа к базе данных (админская версия)
    /// </summary>
    public class DatabaseServiceAdmin
    {
        private string _connectionString;

        // Конструктор без параметров (по умолчанию)
        public DatabaseServiceAdmin()
        {
            _connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=EquipmentAccountingDB;Trusted_Connection=True;MultipleActiveResultSets=true";
        }

        // Конструктор с параметром (для строки подключения)
        public DatabaseServiceAdmin(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task<bool> UpdateUser(User user)
        {
            using var context = CreateContext();
            var existing = await context.Users.FindAsync(user.Id);
            if (existing == null) return false;

            existing.Login = user.Login;
            if (!string.IsNullOrEmpty(user.PasswordHash))
            {
                existing.PasswordHash = user.PasswordHash;
            }
            existing.FullName = user.FullName;
            existing.Role = user.Role;
            existing.IsActive = user.IsActive;

            await context.SaveChangesAsync();
            return true;
        }
        private AppDbContext CreateContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
            optionsBuilder.UseSqlServer(_connectionString);
            return new AppDbContext(optionsBuilder.Options);
        }

        public async Task<(bool success, int userId, string fullName, string role)> Login(string login, string password)
        {
            using var context = new AppDbContext();
            var user = await context.Users
                .FirstOrDefaultAsync(u => u.Login == login && u.IsActive);

            if (user == null || user.PasswordHash != password)
            {
                return (false, 0, string.Empty, string.Empty);
            }

            return (true, user.Id, user.FullName, user.Role.ToString());
        }

        public async Task<List<User>> GetUsers()
        {
            using var context = new AppDbContext();
            return await context.Users.ToListAsync();
        }

        public async Task<bool> CreateUser(string login, string password, string fullName, string role)
        {
            using var context = new AppDbContext();
            var existing = await context.Users.FirstOrDefaultAsync(u => u.Login == login);
            if (existing != null) return false;

            var userRole = Enum.Parse<UserRole>(role);
            var user = new User
            {
                Login = login,
                PasswordHash = password,
                FullName = fullName,
                Role = userRole,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            context.Users.Add(user);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteUser(int userId)
        {
            using var context = new AppDbContext();
            var user = await context.Users.FindAsync(userId);
            if (user == null) return false;

            context.Users.Remove(user);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Equipment>> GetEquipment()
        {
            using var context = new AppDbContext();
            return await context.Equipment.ToListAsync();
        }

        public async Task<bool> CreateEquipment(Equipment equipment)
        {
            using var context = new AppDbContext();
            var existing = await context.Equipment
                .FirstOrDefaultAsync(e => e.InventoryNumber == equipment.InventoryNumber);
            if (existing != null) return false;

            context.Equipment.Add(equipment);
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdateEquipment(Equipment equipment)
        {
            using var context = new AppDbContext();
            var existing = await context.Equipment.FindAsync(equipment.Id);
            if (existing == null) return false;

            existing.Name = equipment.Name;
            existing.InventoryNumber = equipment.InventoryNumber;
            existing.Category = equipment.Category;
            existing.Unit = equipment.Unit;
            existing.Price = equipment.Price;
            existing.Note = equipment.Note;

            await context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteEquipment(int equipmentId)
        {
            using var context = new AppDbContext();
            var equipment = await context.Equipment.FindAsync(equipmentId);
            if (equipment == null || equipment.Quantity != 0) return false;

            context.Equipment.Remove(equipment);
            await context.SaveChangesAsync();
            return true;
        }

        /// <summary>
        /// Получить строку подключения
        /// </summary>
        public string GetConnectionString()
        {
            return _connectionString;
        }

        /// <summary>
        /// Обновить строку подключения
        /// </summary>
        public void UpdateConnectionString(string connectionString)
        {
            _connectionString = connectionString;
        }
    }
}
