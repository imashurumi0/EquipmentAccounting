using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Shared.Dto
{
    /// <summary>
    /// DTO для создания нового оборудования
    /// </summary>
    public class CreateEquipmentDto
    {
        public string Name { get; set; } = string.Empty;
        public string InventoryNumber { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string Unit { get; set; } = "шт";
        public int Quantity { get; set; }
        public decimal Price { get; set; }
    }
}
