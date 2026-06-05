using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Shared.Export
{
    /// <summary>
    /// Элемент отчёта по операциям
    /// </summary>
    public class OperationReportItemDto
    {
        public DateTime OperationDate { get; set; }
        public string OperationType { get; set; } = string.Empty;
        public string EquipmentName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public string DocumentNumber { get; set; } = string.Empty;
        public string CounterpartyName { get; set; } = string.Empty;
    }
}
