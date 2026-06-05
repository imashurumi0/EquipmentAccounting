using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EquipmentAccounting.Data.Entities
{
    /// <summary>
    /// Роль пользователя
    /// </summary>
    public enum UserRole
    {
        Administrator,  // Администратор
        Storekeeper,    // Кладовщик
        Accountant      // Бухгалтер
    }

    /// <summary>
    /// Сущность "Пользователь системы"
    /// </summary>
    public class User : BaseEntity
    {
        /// <summary>
        /// Логин
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string Login { get; set; } = string.Empty;

        /// <summary>
        /// Хеш пароля
        /// </summary>
        [Required]
        [MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        /// <summary>
        /// ФИО пользователя
        /// </summary>
        [Required]
        [MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Роль пользователя
        /// </summary>
        public UserRole Role { get; set; }

        /// <summary>
        /// Дата последнего входа
        /// </summary>
        public DateTime? LastLoginDate { get; set; }

        /// <summary>
        /// Активен ли пользователь
        /// </summary>
        public bool IsActive { get; set; } = true;

        /// <summary>
        /// Навигационное свойство для созданных документов
        /// </summary>
        public virtual ICollection<ElectronicDocument> CreatedDocuments { get; set; } = new List<ElectronicDocument>();

        /// <summary>
        /// Навигационное свойство для выполненных операций
        /// </summary>
        public virtual ICollection<WarehouseOperation> Operations { get; set; } = new List<WarehouseOperation>();
    }
}
