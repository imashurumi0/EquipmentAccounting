using EquipmentAccounting.Data;
using EquipmentAccounting.Data.Entities;
using EquipmentAccounting.Shared.Dto;
using EquipmentAccounting.Shared.Export;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentAccounting.Api.Controllers
{
    /// <summary>
    /// Контроллер для формирования отчётов
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ReportController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Формирование отчёта по операциям за период
        /// </summary>
        [HttpPost("operations")]
        public async Task<ActionResult<byte[]>> GetOperationsReport([FromBody] ReportRequestDto request)
        {
            var query = _context.WarehouseOperations.Include(o => o.Equipment).Include(o => o.Document).ThenInclude(d => d!.Counterparty).Where(o => o.OperationDate >= request.StartDate && o.OperationDate <= request.EndDate).AsQueryable();

            if (!string.IsNullOrEmpty(request.OperationType))
            {
                var type = Enum.Parse<OperationType>(request.OperationType);
                query = query.Where(o => o.Type == type);
            }

            if (request.EquipmentId.HasValue)
            {
                query = query.Where(o => o.EquipmentId == request.EquipmentId.Value);
            }

            var operations = await query.OrderBy(o => o.OperationDate).Select(o => new OperationReportItemDto
                {
                    OperationDate = o.OperationDate,
                    OperationType = o.Type.ToString(),
                    EquipmentName = o.Equipment != null ? o.Equipment.Name : string.Empty,
                    Quantity = o.Quantity,
                    DocumentNumber = o.Document != null ? o.Document.DocumentNumber : string.Empty,
                    CounterpartyName = o.Document != null && o.Document.Counterparty != null ? o.Document.Counterparty.Name : string.Empty
                })
                .ToListAsync();

            var excelData = ExcelExportService.ExportOperationsToExcel(operations, request.StartDate, request.EndDate);

            return File(excelData, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"Report_Operations_{request.StartDate:yyyyMMdd}_{request.EndDate:yyyyMMdd}.xlsx");
        }

        /// <summary>
        /// Получение сводки по складу
        /// </summary>
        [HttpGet("summary")]
        public async Task<ActionResult<object>> GetSummary()
        {
            var totalEquipment = await _context.Equipment.SumAsync(e => e.Quantity);
            var totalValue = await _context.Equipment.SumAsync(e => e.Quantity * e.Price);

            var today = DateTime.Today;
            var todayOperations = await _context.WarehouseOperations.Where(o => o.OperationDate >= today).CountAsync();

            var receiptToday = await _context.WarehouseOperations.Where(o => o.OperationDate >= today && o.Type == OperationType.Receipt).SumAsync(o => o.Quantity);

            var issueToday = await _context.WarehouseOperations.Where(o => o.OperationDate >= today && o.Type == OperationType.Issue).SumAsync(o => o.Quantity);

            return Ok(new
            {
                TotalEquipmentQuantity = totalEquipment,
                TotalEquipmentValue = totalValue,
                TodayOperationsCount = todayOperations,
                TodayReceiptQuantity = receiptToday,
                TodayIssueQuantity = issueToday
            });
        }
    }
}
