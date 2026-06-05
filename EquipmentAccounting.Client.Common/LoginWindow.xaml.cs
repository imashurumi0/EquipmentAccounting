using EquipmentAccounting.Data;
using EquipmentAccounting.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace EquipmentAccounting.Client.Common
{
    /// <summary>
    /// Единое окно авторизации для всех пользователей
    /// </summary>
    public partial class LoginWindow : Window
    {
        private readonly string _connectionString;
        private readonly Action<AuthResult>? _onAuthSuccess;  // callback вместо события

        // Конструктор без callback (для совместимости)
        //public LoginWindow()
        //{
        //    InitializeComponent();
        //    _connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=EquipmentAccountingDB;Trusted_Connection=True;MultipleActiveResultSets=true";
        //}

        // Конструктор с callback
        public LoginWindow(string connectionString, Action<AuthResult> onAuthSuccess)
        {
            InitializeComponent();
            _connectionString = connectionString;
            _onAuthSuccess = onAuthSuccess;
        }

        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowError("Введите логин и пароль");
                return;
            }

            await AuthenticateAndLogin(login, password);
        }

        private async Task AuthenticateAndLogin(string login, string password)
        {
            LoginButton.IsEnabled = false;
            LoginProgress.Visibility = Visibility.Visible;
            ErrorMessage.Visibility = Visibility.Collapsed;

            try
            {
                var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();
                optionsBuilder.UseSqlServer(_connectionString);

                using var context = new AppDbContext(optionsBuilder.Options);

                var user = await context.Users
                    .FirstOrDefaultAsync(u => u.Login == login && u.IsActive);

                if (user == null)
                {
                    ShowError("Пользователь не найден");
                    return;
                }

                if (user.PasswordHash != password)
                {
                    ShowError("Неверный пароль");
                    return;
                }

                // Создаём результат
                var result = new AuthResult
                {
                    Success = true,
                    UserId = user.Id,
                    FullName = user.FullName,
                    Role = user.Role.ToString(),
                    ConnectionString = _connectionString
                };

                MessageBox.Show($"Вызов callback для роли: {result.Role}", "Отладка"); 

                _onAuthSuccess?.Invoke(result);
                this.Close();

                // Вызываем callback, если он есть
                if (_onAuthSuccess != null)
                {
                    _onAuthSuccess(result);
                }
                else
                {
                    MessageBox.Show("Ошибка: callback не передан в LoginWindow", "Ошибка",
                        MessageBoxButton.OK, MessageBoxImage.Error);
                }

                // Закрываем окно входа
                this.Close();
            }
            catch (Exception ex)
            {
                ShowError($"Ошибка подключения к базе данных: {ex.Message}");
            }
            finally
            {
                LoginButton.IsEnabled = true;
                LoginProgress.Visibility = Visibility.Collapsed;
            }
        }

        private void ShowError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }
    }

    public class AuthResult
    {
        public bool Success { get; set; }
        public int UserId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public string ConnectionString { get; set; } = string.Empty;
    }
}