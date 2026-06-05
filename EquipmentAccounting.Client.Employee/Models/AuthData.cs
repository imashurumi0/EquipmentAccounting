using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Client.Employee.Models
{
    /// <summary>
    /// Данные аутентификации текущего пользователя
    /// </summary>
    public static class AuthData
    {
        public static int UserId { get; set; }
        public static string FullName { get; set; } = string.Empty;
        public static string Role { get; set; } = string.Empty;
        public static bool IsAuthenticated { get; set; }

        public static void Clear()
        {
            UserId = 0;
            FullName = string.Empty;
            Role = string.Empty;
            IsAuthenticated = false;
        }
    }
}
