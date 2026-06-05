using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Shared.Dto
{
    /// <summary>
    /// Результат выполнения операции
    /// </summary>
    public class OperationResultDto
    {
        public bool IsSuccess { get; set; }
        public string? Message { get; set; }
        public int? DocumentId { get; set; }
        public string? DocumentNumber { get; set; }
    }
}
