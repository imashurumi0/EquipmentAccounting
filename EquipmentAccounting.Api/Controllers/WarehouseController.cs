using EquipmentAccounting.Data;
using EquipmentAccounting.Data.Entities;
using EquipmentAccounting.Shared.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentAccounting.Api.Controllers
{
    /// <summary>
    /// Контроллер складских операций (приёмка, выдача, списание)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class WarehouseController : ControllerBase
    {
        private readonly AppDbContext _context;

        public WarehouseController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Приёмка оборудования на склад
        /// </summary>
        [HttpPost("receipt")]
        public async Task<ActionResult<OperationResultDto>> Receipt([FromBody] WarehouseOperationDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Поиск оборудования
                var equipment = await _context.Equipment.FindAsync(dto.EquipmentId);
                if (equipment == null)
                {
                    return BadRequest(new OperationResultDto
                    {
                        IsSuccess = false,
                        Message = "Оборудование не найдено"
                    });
                }

                // Поиск контрагента-поставщика
                var counterparty = await _context.Counterparties.FirstOrDefaultAsync(c => c.Id == dto.CounterpartyId && c.Type == CounterpartyType.Supplier);

                if (counterparty == null)
                {
                    return BadRequest(new OperationResultDto
                    {
                        IsSuccess = false,
                        Message = "Поставщик не найден"
                    });
                }

                // Создание документа - приходной накладной
                var document = new ElectronicDocument
                {
                    Type = DocumentType.Invoice,
                    DocumentNumber = $"INV-{DateTime.Now:yyyyMMddHHmmss}",
                    DocumentDate = DateTime.Now,
                    CounterpartyId = counterparty.Id,
                    Status = DocumentStatus.Completed,
                    Reason = dto.Reason,
                    CreatedByUserId = 1, // В реальном проекте брать из контекста
                    CreatedAt = DateTime.Now
                };

                _context.ElectronicDocuments.Add(document);
                await _context.SaveChangesAsync();

                // Сохраняем количество до изменения
                int quantityBefore = equipment.Quantity;

                // Обновляем остаток
                equipment.Quantity += dto.Quantity;

                // Создаём запись операции
                var operation = new WarehouseOperation
                {
                    Type = OperationType.Receipt,
                    EquipmentId = equipment.Id,
                    Quantity = dto.Quantity,
                    DocumentId = document.Id,
                    OperationDate = DateTime.Now,
                    UserId = 1,
                    QuantityBefore = quantityBefore,
                    QuantityAfter = equipment.Quantity
                };

                _context.WarehouseOperations.Add(operation);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new OperationResultDto
                {
                    IsSuccess = true,
                    Message = "Приёмка выполнена успешно",
                    DocumentId = document.Id,
                    DocumentNumber = document.DocumentNumber
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new OperationResultDto
                {
                    IsSuccess = false,
                    Message = $"Ошибка: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Выдача оборудования со склада
        /// </summary>
        [HttpPost("issue")]
        public async Task<ActionResult<OperationResultDto>> Issue([FromBody] WarehouseOperationDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Поиск оборудования
                var equipment = await _context.Equipment.FindAsync(dto.EquipmentId);
                if (equipment == null)
                {
                    return BadRequest(new OperationResultDto
                    {
                        IsSuccess = false,
                        Message = "Оборудование не найдено"
                    });
                }

                // Проверка достаточности остатка
                if (equipment.Quantity < dto.Quantity)
                {
                    return BadRequest(new OperationResultDto
                    {
                        IsSuccess = false,
                        Message = $"Недостаточно оборудования на складе. Доступно: {equipment.Quantity}"
                    });
                }

                // Поиск контрагента-получателя
                var counterparty = await _context.Counterparties.FirstOrDefaultAsync(c => c.Id == dto.CounterpartyId && c.Type == CounterpartyType.Department);

                if (counterparty == null)
                {
                    return BadRequest(new OperationResultDto
                    {
                        IsSuccess = false,
                        Message = "Подразделение-получатель не найдено"
                    });
                }

                // Создание документа - требования-накладной
                var document = new ElectronicDocument
                {
                    Type = DocumentType.Request,
                    DocumentNumber = $"REQ-{DateTime.Now:yyyyMMddHHmmss}",
                    DocumentDate = DateTime.Now,
                    CounterpartyId = counterparty.Id,
                    Status = DocumentStatus.Completed,
                    Reason = dto.Reason,
                    CreatedByUserId = 1,
                    CreatedAt = DateTime.Now
                };

                _context.ElectronicDocuments.Add(document);
                await _context.SaveChangesAsync();

                // Сохраняем количество до изменения
                int quantityBefore = equipment.Quantity;

                // Обновляем остаток
                equipment.Quantity -= dto.Quantity;

                // Создаём запись операции
                var operation = new WarehouseOperation
                {
                    Type = OperationType.Issue,
                    EquipmentId = equipment.Id,
                    Quantity = dto.Quantity,
                    DocumentId = document.Id,
                    OperationDate = DateTime.Now,
                    UserId = 1,
                    QuantityBefore = quantityBefore,
                    QuantityAfter = equipment.Quantity
                };

                _context.WarehouseOperations.Add(operation);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new OperationResultDto
                {
                    IsSuccess = true,
                    Message = "Выдача выполнена успешно",
                    DocumentId = document.Id,
                    DocumentNumber = document.DocumentNumber
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new OperationResultDto
                {
                    IsSuccess = false,
                    Message = $"Ошибка: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Списание оборудования
        /// </summary>
        [HttpPost("writeoff")]
        public async Task<ActionResult<OperationResultDto>> WriteOff([FromBody] WarehouseOperationDto dto)
        {
            using var transaction = await _context.Database.BeginTransactionAsync();

            try
            {
                // Поиск оборудования
                var equipment = await _context.Equipment.FindAsync(dto.EquipmentId);
                if (equipment == null)
                {
                    return BadRequest(new OperationResultDto
                    {
                        IsSuccess = false,
                        Message = "Оборудование не найдено"
                    });
                }

                // Проверка достаточности остатка
                if (equipment.Quantity < dto.Quantity)
                {
                    return BadRequest(new OperationResultDto
                    {
                        IsSuccess = false,
                        Message = $"Недостаточно оборудования на складе для списания. Доступно: {equipment.Quantity}"
                    });
                }

                // Создание документа - акта списания
                var document = new ElectronicDocument
                {
                    Type = DocumentType.WriteOffAct,
                    DocumentNumber = $"WOF-{DateTime.Now:yyyyMMddHHmmss}",
                    DocumentDate = DateTime.Now,
                    CounterpartyId = null,
                    Status = DocumentStatus.Completed,
                    Reason = dto.Reason,
                    CreatedByUserId = 1,
                    CreatedAt = DateTime.Now
                };

                _context.ElectronicDocuments.Add(document);
                await _context.SaveChangesAsync();

                // Сохраняем количество до изменения
                int quantityBefore = equipment.Quantity;

                // Обновляем остаток
                equipment.Quantity -= dto.Quantity;

                // Создаём запись операции
                var operation = new WarehouseOperation
                {
                    Type = OperationType.WriteOff,
                    EquipmentId = equipment.Id,
                    Quantity = dto.Quantity,
                    DocumentId = document.Id,
                    OperationDate = DateTime.Now,
                    UserId = 1,
                    QuantityBefore = quantityBefore,
                    QuantityAfter = equipment.Quantity
                };

                _context.WarehouseOperations.Add(operation);
                await _context.SaveChangesAsync();

                await transaction.CommitAsync();

                return Ok(new OperationResultDto
                {
                    IsSuccess = true,
                    Message = "Списание выполнено успешно",
                    DocumentId = document.Id,
                    DocumentNumber = document.DocumentNumber
                });
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return StatusCode(500, new OperationResultDto
                {
                    IsSuccess = false,
                    Message = $"Ошибка: {ex.Message}"
                });
            }
        }

        /// <summary>
        /// Получение истории операций
        /// </summary>
        [HttpGet("operations")]
        public async Task<ActionResult<List<object>>> GetOperations([FromQuery] int? equipmentId = null)
        {
            var query = _context.WarehouseOperations
                .Include(o => o.Equipment)
                .Include(o => o.Document)
                .ThenInclude(d => d!.Counterparty)
                .OrderByDescending(o => o.OperationDate)
                .AsQueryable();

            if (equipmentId.HasValue)
            {
                query = query.Where(o => o.EquipmentId == equipmentId.Value);
            }

            var operations = await query
                .Select(o => new
                {
                    o.Id,
                    o.OperationDate,
                    Type = o.Type.ToString(),
                    EquipmentName = o.Equipment != null ? o.Equipment.Name : string.Empty,
                    o.Quantity,
                    DocumentNumber = o.Document != null ? o.Document.DocumentNumber : string.Empty,
                    CounterpartyName = o.Document != null && o.Document.Counterparty != null ? o.Document.Counterparty.Name : string.Empty,
                    o.QuantityBefore,
                    o.QuantityAfter
                })
                .ToListAsync();

            return Ok(operations);
        }

        /// <summary>
        /// Получение остатков оборудования
        /// </summary>
        [HttpGet("stock")]
        public async Task<ActionResult<List<object>>> GetStock()
        {
            var stock = await _context.Equipment
                .Where(e => e.Quantity > 0)
                .Select(e => new
                {
                    e.Id,
                    e.Name,
                    e.InventoryNumber,
                    e.Category,
                    e.Quantity,
                    e.Unit,
                    TotalValue = e.Quantity * e.Price
                })
                .OrderBy(e => e.Name)
                .ToListAsync();

            return Ok(stock);
        }
    }
}
