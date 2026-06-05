using EquipmentAccounting.Data;
using EquipmentAccounting.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentAccounting.Api.Controllers
{
    /// <summary>
    /// Контроллер для управления контрагентами
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class CounterpartyController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CounterpartyController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получение всех контрагентов
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<Counterparty>>> GetAll()
        {
            var counterparties = await _context.Counterparties.OrderBy(c => c.Name).ToListAsync();
            return Ok(counterparties);
        }

        /// <summary>
        /// Получение поставщиков
        /// </summary>
        [HttpGet("suppliers")]
        public async Task<ActionResult<List<Counterparty>>> GetSuppliers()
        {
            var suppliers = await _context.Counterparties.Where(c => c.Type == CounterpartyType.Supplier).OrderBy(c => c.Name).ToListAsync();
            return Ok(suppliers);
        }

        /// <summary>
        /// Получение подразделений-получателей
        /// </summary>
        [HttpGet("departments")]
        public async Task<ActionResult<List<Counterparty>>> GetDepartments()
        {
            var departments = await _context.Counterparties.Where(c => c.Type == CounterpartyType.Department).OrderBy(c => c.Name).ToListAsync();
            return Ok(departments);
        }
    }
}
