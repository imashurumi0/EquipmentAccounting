using EquipmentAccounting.Data;
using EquipmentAccounting.Data.Entities;
using EquipmentAccounting.Shared.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentAccounting.Api.Controllers
{
    /// <summary>
    /// Контроллер для управления оборудованием
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class EquipmentController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EquipmentController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получение списка всего оборудования
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<EquipmentDto>>> GetAll()
        {
            var equipment = await _context.Equipment
                .OrderBy(e => e.Name)
                .Select(e => new EquipmentDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    InventoryNumber = e.InventoryNumber,
                    Category = e.Category,
                    Unit = e.Unit,
                    Quantity = e.Quantity,
                    Price = e.Price
                })
                .ToListAsync();

            return Ok(equipment);
        }

        /// <summary>
        /// Получение оборудования по идентификатору
        /// </summary>
        [HttpGet("{id}")]
        public async Task<ActionResult<EquipmentDto>> GetById(int id)
        {
            var equipment = await _context.Equipment.FindAsync(id);

            if (equipment == null)
            {
                return NotFound($"Оборудование с ID {id} не найдено");
            }

            return Ok(new EquipmentDto
            {
                Id = equipment.Id,
                Name = equipment.Name,
                InventoryNumber = equipment.InventoryNumber,
                Category = equipment.Category,
                Unit = equipment.Unit,
                Quantity = equipment.Quantity,
                Price = equipment.Price
            });
        }

        /// <summary>
        /// Поиск оборудования по инвентарному номеру или наименованию
        /// </summary>
        [HttpGet("search")]
        public async Task<ActionResult<List<EquipmentDto>>> Search([FromQuery] string query)
        {
            if (string.IsNullOrWhiteSpace(query))
            {
                return await GetAll();
            }

            var equipment = await _context.Equipment
                .Where(e => e.Name.Contains(query) || e.InventoryNumber.Contains(query))
                .OrderBy(e => e.Name)
                .Select(e => new EquipmentDto
                {
                    Id = e.Id,
                    Name = e.Name,
                    InventoryNumber = e.InventoryNumber,
                    Category = e.Category,
                    Unit = e.Unit,
                    Quantity = e.Quantity,
                    Price = e.Price
                })
                .ToListAsync();

            return Ok(equipment);
        }

        /// <summary>
        /// Создание нового оборудования
        /// </summary>
        [HttpPost]
        public async Task<ActionResult<EquipmentDto>> Create([FromBody] CreateEquipmentDto dto)
        {
            // Проверка уникальности инвентарного номера
            var existing = await _context.Equipment.FirstOrDefaultAsync(e => e.InventoryNumber == dto.InventoryNumber);

            if (existing != null)
            {
                return BadRequest($"Оборудование с инвентарным номером {dto.InventoryNumber} уже существует");
            }

            var equipment = new Equipment
            {
                Name = dto.Name,
                InventoryNumber = dto.InventoryNumber,
                Category = dto.Category,
                Unit = dto.Unit,
                Quantity = dto.Quantity,
                Price = dto.Price,
                CreatedAt = DateTime.Now
            };

            _context.Equipment.Add(equipment);
            await _context.SaveChangesAsync();

            return Ok(new EquipmentDto
            {
                Id = equipment.Id,
                Name = equipment.Name,
                InventoryNumber = equipment.InventoryNumber,
                Category = equipment.Category,
                Unit = equipment.Unit,
                Quantity = equipment.Quantity,
                Price = equipment.Price,
                
            });
        }

        /// <summary>
        /// Обновление данных оборудования
        /// </summary>
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateEquipmentDto dto)
        {
            var equipment = await _context.Equipment.FindAsync(id);

            if (equipment == null)
            {
                return NotFound($"Оборудование с ID {id} не найдено");
            }

            equipment.Name = dto.Name;
            equipment.InventoryNumber = dto.InventoryNumber;
            equipment.Category = dto.Category;
            equipment.Unit = dto.Unit;
            equipment.Price = dto.Price;
            

            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Удаление оборудования (только если остаток = 0)
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var equipment = await _context.Equipment.FindAsync(id);

            if (equipment == null)
            {
                return NotFound($"Оборудование с ID {id} не найдено");
            }

            if (equipment.Quantity != 0)
            {
                return BadRequest("Невозможно удалить оборудование, имеющее ненулевой остаток на складе");
            }

            _context.Equipment.Remove(equipment);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
