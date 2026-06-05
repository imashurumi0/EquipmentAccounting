using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Shared.Dto
{
    /// <summary>
    /// Запрос на формирование отчёта
    /// </summary>
    public class ReportRequestDto
    {
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public string? OperationType { get; set; }
        public int? EquipmentId { get; set; }
    }
}
