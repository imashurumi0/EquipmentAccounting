using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Data.Entities
{
    /// <summary>
    /// Тип складской операции
    /// </summary>
    public enum OperationType
    {
        Receipt,    // Приёмка
        Issue,      // Выдача
        WriteOff    // Списание
    }

    /// <summary>
    /// Сущность "Складская операция"
    /// </summary>
    public class WarehouseOperation : BaseEntity
    {
        /// <summary>
        /// Тип операции
        /// </summary>
        public OperationType Type { get; set; }

        /// <summary>
        /// Идентификатор оборудования
        /// </summary>
        public int EquipmentId { get; set; }

        /// <summary>
        /// Количество единиц
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Идентификатор документа-основания
        /// </summary>
        public int DocumentId { get; set; }

        /// <summary>
        /// Дата операции
        /// </summary>
        public DateTime OperationDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Идентификатор пользователя, выполнившего операцию
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// Количество до изменения
        /// </summary>
        public int QuantityBefore { get; set; }

        /// <summary>
        /// Количество после изменения
        /// </summary>
        public int QuantityAfter { get; set; }

        /// <summary>
        /// Навигационное свойство к оборудованию
        /// </summary>
        public virtual Equipment? Equipment { get; set; }

        /// <summary>
        /// Навигационное свойство к документу
        /// </summary>
        public virtual ElectronicDocument? Document { get; set; }

        /// <summary>
        /// Навигационное свойство к пользователю
        /// </summary>
        public virtual User? User { get; set; }
    }
}
