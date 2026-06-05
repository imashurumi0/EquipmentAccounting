using EquipmentAccounting.Data;
using EquipmentAccounting.Data.Entities;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace EquipmentAccounting.Client.Employee.Services
{
    /// <summary>
    /// Сервис для прямого доступа к базе данных (без API)
    /// </summary>
    public class DatabaseService
    {
        /// <summary>
        /// Проверка аутентификации пользователя
        /// </summary>
        public async Task<(bool success, int userId, string fullName, string role)> Login(string login, string password)
        {
            using var context = new AppDbContext();
            var user = await context.Users.FirstOrDefaultAsync(u => u.Login == login && u.IsActive);

            if (user == null)
            {
                return (false, 0, string.Empty, string.Empty);
            }

            // Простая проверка пароля (в реальном проекте используйте хеширование)
            if (user.PasswordHash != password)
            {
                return (false, 0, string.Empty, string.Empty);
            }

            return (true, user.Id, user.FullName, user.Role.ToString());
        }

        /// <summary>
        /// Получение списка оборудования
        /// </summary>
        public async Task<List<Equipment>> GetEquipment()
        {
            using var context = new AppDbContext();
            return await context.Equipment.OrderBy(e => e.Name).ToListAsync();
        }

        /// <summary>
        /// Поиск оборудования
        /// </summary>
        public async Task<List<Equipment>> SearchEquipment(string query)
        {
            using var context = new AppDbContext();
            return await context.Equipment.Where(e => e.Name.Contains(query) || e.InventoryNumber.Contains(query)).OrderBy(e => e.Name).ToListAsync();
        }

        /// <summary>
        /// Приёмка оборудования
        /// </summary>
        public async Task<(bool success, string message, string documentNumber)> Receipt(int equipmentId, int quantity, int supplierId, string reason, int userId)
        {
            using var context = new AppDbContext();
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var equipment = await context.Equipment.FindAsync(equipmentId);
                if (equipment == null)
                {
                    return (false, "Оборудование не найдено", string.Empty);
                }

                var supplier = await context.Counterparties.FirstOrDefaultAsync(c => c.Id == supplierId && c.Type == CounterpartyType.Supplier);

                if (supplier == null)
                {
                    return (false, "Поставщик не найден", string.Empty);
                }

                // Создание документа
                var document = new ElectronicDocument
                {
                    Type = DocumentType.Invoice,
                    DocumentNumber = $"INV-{DateTime.Now:yyyyMMddHHmmss}",
                    DocumentDate = DateTime.Now,
                    CounterpartyId = supplier.Id,
                    Status = DocumentStatus.Completed,
                    Reason = reason,
                    CreatedByUserId = userId,
                    CreatedAt = DateTime.Now
                };

                context.ElectronicDocuments.Add(document);
                await context.SaveChangesAsync();

                int quantityBefore = equipment.Quantity;
                equipment.Quantity += quantity;

                var operation = new WarehouseOperation
                {
                    Type = OperationType.Receipt,
                    EquipmentId = equipment.Id,
                    Quantity = quantity,
                    DocumentId = document.Id,
                    OperationDate = DateTime.Now,
                    UserId = userId,
                    QuantityBefore = quantityBefore,
                    QuantityAfter = equipment.Quantity
                };

                context.WarehouseOperations.Add(operation);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (true, "Приёмка выполнена успешно", document.DocumentNumber);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Ошибка: {ex.Message}", string.Empty);
            }
        }

        /// <summary>
        /// Выдача оборудования
        /// </summary>
        public async Task<(bool success, string message, string documentNumber)> Issue(int equipmentId, int quantity, int departmentId, string reason, int userId)
        {
            using var context = new AppDbContext();
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var equipment = await context.Equipment.FindAsync(equipmentId);
                if (equipment == null)
                {
                    return (false, "Оборудование не найдено", string.Empty);
                }

                if (equipment.Quantity < quantity)
                {
                    return (false, $"Недостаточно оборудования. Доступно: {equipment.Quantity}", string.Empty);
                }

                var department = await context.Counterparties.FirstOrDefaultAsync(c => c.Id == departmentId && c.Type == CounterpartyType.Department);

                if (department == null)
                {
                    return (false, "Подразделение-получатель не найдено", string.Empty);
                }

                var document = new ElectronicDocument
                {
                    Type = DocumentType.Request,
                    DocumentNumber = $"REQ-{DateTime.Now:yyyyMMddHHmmss}",
                    DocumentDate = DateTime.Now,
                    CounterpartyId = department.Id,
                    Status = DocumentStatus.Completed,
                    Reason = reason,
                    CreatedByUserId = userId,
                    CreatedAt = DateTime.Now
                };

                context.ElectronicDocuments.Add(document);
                await context.SaveChangesAsync();

                int quantityBefore = equipment.Quantity;
                equipment.Quantity -= quantity;

                var operation = new WarehouseOperation
                {
                    Type = OperationType.Issue,
                    EquipmentId = equipment.Id,
                    Quantity = quantity,
                    DocumentId = document.Id,
                    OperationDate = DateTime.Now,
                    UserId = userId,
                    QuantityBefore = quantityBefore,
                    QuantityAfter = equipment.Quantity
                };

                context.WarehouseOperations.Add(operation);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (true, "Выдача выполнена успешно", document.DocumentNumber);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Ошибка: {ex.Message}", string.Empty);
            }
        }

        /// <summary>
        /// Списание оборудования
        /// </summary>
        public async Task<(bool success, string message, string documentNumber)> WriteOff(int equipmentId, int quantity, string reason, int userId)
        {
            using var context = new AppDbContext();
            using var transaction = await context.Database.BeginTransactionAsync();

            try
            {
                var equipment = await context.Equipment.FindAsync(equipmentId);
                if (equipment == null)
                {
                    return (false, "Оборудование не найдено", string.Empty);
                }

                if (equipment.Quantity < quantity)
                {
                    return (false, $"Недостаточно оборудования. Доступно: {equipment.Quantity}", string.Empty);
                }

                var document = new ElectronicDocument
                {
                    Type = DocumentType.WriteOffAct,
                    DocumentNumber = $"WOF-{DateTime.Now:yyyyMMddHHmmss}",
                    DocumentDate = DateTime.Now,
                    Status = DocumentStatus.Completed,
                    Reason = reason,
                    CreatedByUserId = userId,
                    CreatedAt = DateTime.Now
                };

                context.ElectronicDocuments.Add(document);
                await context.SaveChangesAsync();

                int quantityBefore = equipment.Quantity;
                equipment.Quantity -= quantity;

                var operation = new WarehouseOperation
                {
                    Type = OperationType.WriteOff,
                    EquipmentId = equipment.Id,
                    Quantity = quantity,
                    DocumentId = document.Id,
                    OperationDate = DateTime.Now,
                    UserId = userId,
                    QuantityBefore = quantityBefore,
                    QuantityAfter = equipment.Quantity
                };

                context.WarehouseOperations.Add(operation);
                await context.SaveChangesAsync();

                await transaction.CommitAsync();

                return (true, "Списание выполнено успешно", document.DocumentNumber);
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                return (false, $"Ошибка: {ex.Message}", string.Empty);
            }
        }

        /// <summary>
        /// Получение истории операций
        /// </summary>
        public async Task<List<object>> GetOperations(int? equipmentId = null)
        {
            using var context = new AppDbContext();
            var query = context.WarehouseOperations
                .Include(o => o.Equipment)
                .Include(o => o.Document)
                .ThenInclude(d => d!.Counterparty)
                .OrderByDescending(o => o.OperationDate)
                .AsQueryable();

            if (equipmentId.HasValue)
            {
                query = query.Where(o => o.EquipmentId == equipmentId.Value);
            }

            return await query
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
                .ToListAsync<object>();
        }

        /// <summary>
        /// Получение списка поставщиков
        /// </summary>
        public async Task<List<Counterparty>> GetSuppliers()
        {
            using var context = new AppDbContext();
            return await context.Counterparties
                .Where(c => c.Type == CounterpartyType.Supplier)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Получение списка подразделений-получателей
        /// </summary>
        public async Task<List<Counterparty>> GetDepartments()
        {
            using var context = new AppDbContext();
            return await context.Counterparties
                .Where(c => c.Type == CounterpartyType.Department)
                .OrderBy(c => c.Name)
                .ToListAsync();
        }

        /// <summary>
        /// Получение сводки по складу
        /// </summary>
        public async Task<(int totalQuantity, decimal totalValue, int todayOpsCount, int todayReceipt, int todayIssue)> GetSummary()
        {
            using var context = new AppDbContext();
            var totalQuantity = await context.Equipment.SumAsync(e => e.Quantity);
            var totalValue = await context.Equipment.SumAsync(e => e.Quantity * e.Price);

            var today = DateTime.Today;
            var todayOpsCount = await context.WarehouseOperations
                .Where(o => o.OperationDate >= today)
                .CountAsync();

            var todayReceipt = await context.WarehouseOperations
                .Where(o => o.OperationDate >= today && o.Type == OperationType.Receipt)
                .SumAsync(o => o.Quantity);

            var todayIssue = await context.WarehouseOperations
                .Where(o => o.OperationDate >= today && o.Type == OperationType.Issue)
                .SumAsync(o => o.Quantity);

            return (totalQuantity, totalValue, todayOpsCount, todayReceipt, todayIssue);
        }
    }
}
