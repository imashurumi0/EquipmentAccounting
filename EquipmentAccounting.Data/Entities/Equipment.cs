using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EquipmentAccounting.Data.Entities
/// <summary>
/// Сущность "Оборудование"
/// </summary>
{
    public class Equipment : BaseEntity
    {
        /// <summary>
        /// Наименование оборудования
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Инвентарный номер
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string InventoryNumber { get; set; } = string.Empty;

        /// <summary>
        /// Категория оборудования (электро, инвентарь, расход)
        /// </summary>
        [MaxLength(100)]
        public string Category { get; set; } = string.Empty;

        /// <summary>
        /// Единица измерения
        /// </summary>
        [MaxLength(20)]
        public string Unit { get; set; } = "шт";

        /// <summary>
        /// Текущее количество на складе
        /// </summary>
        public int Quantity { get; set; }

        /// <summary>
        /// Стоимость за единицу
        /// </summary>
        public decimal Price { get; set; }

        /// <summary>
        /// Примечание
        /// </summary>
        [MaxLength(500)]
        public string? Note { get; set; }

        /// <summary>
        /// Навигационное свойство для операций с этим оборудованием
        /// </summary>
        public virtual ICollection<WarehouseOperation> Operations { get; set; } = new List<WarehouseOperation>();
    }
}
