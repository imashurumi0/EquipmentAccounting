using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Shared.Dto
{
    /// <summary>
    /// DTO для передачи данных об оборудовании
    /// </summary>
    public class EquipmentDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string InventoryNumber { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Unit { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
