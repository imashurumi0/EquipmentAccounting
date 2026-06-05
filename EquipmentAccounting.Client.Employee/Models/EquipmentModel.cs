using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Client.Employee.Models
{
    /// <summary>
    /// Модель оборудования для отображения в клиенте
    /// </summary>
    public class EquipmentModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string InventoryNumber { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Note { get; set; }

        /// <summary>
        /// Общая стоимость
        /// </summary>
        public decimal TotalValue => Quantity * Price;

        /// <summary>
        /// Цвет строки в зависимости от остатка
        /// </summary>
        public string QuantityColor
        {
            get
            {
                if (Quantity == 0) return "#E74C3C";
                if (Quantity < 5) return "#F39C12";
                return "#2C3E50";
            }
        }
    }
}
