using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Shared.Dto
{
    /// <summary>
    /// DTO для складской операции
    /// </summary>
    public class WarehouseOperationDto
    {
        public int EquipmentId { get; set; }
        public int Quantity { get; set; }
        public int CounterpartyId { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
