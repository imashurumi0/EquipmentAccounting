using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Data.Entities
/// <summary>
/// Базовый класс для всех сущностей
/// </summary>
{
    public abstract class BaseEntity
    {
        /// <summary>
        /// Уникальный идентификатор
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Дата создания записи
        /// </summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}
