using EquipmentAccounting.Data;
using EquipmentAccounting.Shared.Dto;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EquipmentAccounting.Api.Controllers
{
    /// <summary>
    /// Контроллер аутентификации пользователей
    /// </summary>
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly AppDbContext _context;

        public AuthController(AppDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Аутентификация пользователя
        /// </summary>
        /// <param name="loginDto">Данные для входа</param>
        /// <returns>Результат аутентификации</returns>
        [HttpPost("login")]
        public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginDto loginDto)
        {
            // Поиск пользователя по логину
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Login == loginDto.Login && u.IsActive);

            if (user == null)
            {
                return Ok(new AuthResponseDto
                {
                    IsSuccess = false,
                    ErrorMessage = "Пользователь не найден"
                });
            }

            // Проверка пароля (в реальном проекте используйте BCrypt)
            if (loginDto.Password != user.PasswordHash && !CheckPassword(loginDto.Password, user.PasswordHash))
            {
                return Ok(new AuthResponseDto
                {
                    IsSuccess = false,
                    ErrorMessage = "Неверный пароль"
                });
            }

            // Обновление даты последнего входа
            user.LastLoginDate = DateTime.Now;
            await _context.SaveChangesAsync();

            return Ok(new AuthResponseDto
            {
                IsSuccess = true,
                UserId = user.Id,
                FullName = user.FullName,
                Role = user.Role.ToString()
            });
        }

        /// <summary>
        /// Вспомогательный метод для проверки пароля
        /// </summary>
        private bool CheckPassword(string password, string hash)
        {
            // Для тестовых данных - простая проверка
            var testPasswords = new Dictionary<string, string>
        {
            { "admin123", "admin123_hash" },
            { "store123", "store123_hash" },
            { "acc123", "acc123_hash" }
        };

            return testPasswords.ContainsKey(password) && testPasswords[password] == hash;
        }
    }
}
