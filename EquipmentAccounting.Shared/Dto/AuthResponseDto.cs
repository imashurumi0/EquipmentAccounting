using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Shared.Dto
{
    /// <summary>
    /// Ответ после аутентификации
    /// </summary>
    public class AuthResponseDto
    {
        /// <summary>
        /// Успешность аутентификации
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// Сообщение об ошибке (если есть)
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Идентификатор пользователя
        /// </summary>
        public int UserId { get; set; }

        /// <summary>
        /// ФИО пользователя
        /// </summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>
        /// Роль пользователя
        /// </summary>
        public string Role { get; set; } = string.Empty;
    }
}
