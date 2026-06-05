using EquipmentAccounting.Data;
using EquipmentAccounting.Data.Entities;
using EquipmentAccounting.Shared.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentAccounting.Api.Controllers
{
    /// <summary>
    /// Контроллер управления пользователями (только для администратора)
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly AppDbContext _context;

        public UserController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Получение списка всех пользователей
        /// </summary>
        [HttpGet]
        public async Task<ActionResult<List<UserDto>>> GetAll()
        {
            var users = await _context.Users
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    Login = u.Login,
                    FullName = u.FullName,
                    Role = u.Role.ToString(),
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();

            return Ok(users);
        }

        /// <summary>
        /// Создание нового пользователя
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateUserDto dto)
        {
            var existing = await _context.Users.FirstOrDefaultAsync(u => u.Login == dto.Login);
            if (existing != null)
            {
                return BadRequest("Пользователь с таким логином уже существует");
            }

            var role = Enum.Parse<UserRole>(dto.Role);

            var user = new User
            {
                Login = dto.Login,
                PasswordHash = dto.Password, // В реальном проекте хешировать через BCrypt
                FullName = dto.FullName,
                Role = role,
                IsActive = true,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return Ok();
        }

        /// <summary>
        /// Удаление пользователя
        /// </summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();

            return Ok();
        }
    }
}
