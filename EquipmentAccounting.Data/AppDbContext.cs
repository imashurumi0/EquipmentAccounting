using EquipmentAccounting.Data.Configurations;
using EquipmentAccounting.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Data
{
    public class AppDbContext : DbContext
    {
        /// <summary>
        /// Конструктор без параметров для использования в WPF
        /// </summary>
        public AppDbContext() : base()
        {
        }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        /// <summary>
        /// Оборудование
        /// </summary>
        public DbSet<Equipment> Equipment { get; set; }

        /// <summary>
        /// Складские операции
        /// </summary>
        public DbSet<WarehouseOperation> WarehouseOperations { get; set; }

        /// <summary>
        /// Электронные документы
        /// </summary>
        public DbSet<ElectronicDocument> ElectronicDocuments { get; set; }

        /// <summary>
        /// Контрагенты
        /// </summary>
        public DbSet<Counterparty> Counterparties { get; set; }

        /// <summary>
        /// Пользователи
        /// </summary>
        public DbSet<User> Users { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=MyDatabase;Trusted_Connection=True;TrustServerCertificate=True;");
        }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.ApplyConfiguration(new EquipmentConfiguration());
            modelBuilder.ApplyConfiguration(new WarehouseOperationConfiguration());
            modelBuilder.ApplyConfiguration(new ElectronicDocumentConfiguration());
            modelBuilder.ApplyConfiguration(new UserConfiguration());

            // Создание тестовых данных
            SeedData(modelBuilder);
        }
        private void SeedData(ModelBuilder modelBuilder)
        {
            // Хеш пароля "admin123"
            var adminPasswordHash = "AQAAAAEAACcQAAAAEJp4qQFvMGj8+...";

            var fixedDate = new DateTime(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Login = "admin",
                    PasswordHash = "admin123",
                    FullName = "Администратор Системы",
                    Role = UserRole.Administrator,
                    IsActive = true,
                    CreatedAt = fixedDate
                },
                new User
                {
                    Id = 2,
                    Login = "storekeeper",
                    PasswordHash = "store123",
                    FullName = "Иванов Иван Иванович",
                    Role = UserRole.Storekeeper,
                    IsActive = true,
                    CreatedAt = fixedDate
                },
                new User
                {
                    Id = 3,
                    Login = "accountant",
                    PasswordHash = "acc123",
                    FullName = "Петрова Анна Сергеевна",
                    Role = UserRole.Accountant,
                    IsActive = true,
                    CreatedAt = fixedDate
                }
            );
        }
    }
}
