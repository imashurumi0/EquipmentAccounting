using EquipmentAccounting.Client.Admin.Services;
using EquipmentAccounting.Data;
using EquipmentAccounting.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace EquipmentAccounting.Client.Admin
{
    /// <summary>
    /// Логика взаимодействия для MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DatabaseServiceAdmin _dbService;
        private readonly string _connectionString = "Server=(localdb)\\MSSQLLocalDB;Database=EquipmentAccountingDB;Trusted_Connection=True;MultipleActiveResultSets=true";
        private List<Equipment> _equipmentList;
        private List<User> _userList;
        private Equipment? _selectedEquipment;
        private User? _selectedUser;
        private bool _isEditEquipmentMode = false;
        private bool _isEditUserMode = false;

        public MainWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseServiceAdmin();
            _equipmentList = new List<Equipment>();
            _userList = new List<User>();

            Loaded += async (s, e) => await LoadDataAsync();
        }

        public MainWindow(string connectionString, int userId, string fullName) : this()
        {
            _dbService = new DatabaseServiceAdmin(connectionString);

            Models.AuthData.UserId = userId;
            Models.AuthData.FullName = fullName;
            Models.AuthData.Role = "Administrator";
            Models.AuthData.IsAuthenticated = true;

            UserInfoText.Text = $"{fullName} (Администратор)";
        }

        private async Task LoadDataAsync()
        {
            await LoadEquipment();
            await LoadUsers();
        }

        private async Task LoadEquipment()
        {
            _equipmentList = await _dbService.GetEquipment();
            EquipmentGrid.ItemsSource = _equipmentList;
        }

        private async Task LoadUsers()
        {
            _userList = await _dbService.GetUsers();
            UsersGrid.ItemsSource = _userList;
        }

        private void EquipmentGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedEquipment = EquipmentGrid.SelectedItem as Equipment;
        }

        private void UsersGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            _selectedUser = UsersGrid.SelectedItem as User;
        }

        private void AddEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            _isEditEquipmentMode = false;
            DialogTitle.Text = "Добавление оборудования";

            EquipNameBox.Text = string.Empty;
            EquipInvBox.Text = string.Empty;
            EquipCategoryCombo.SelectedIndex = 0;
            EquipUnitCombo.SelectedIndex = 0;
            EquipQuantityBox.Text = "0";
            EquipPriceBox.Text = "0";
            EquipNoteBox.Text = string.Empty;

            EquipmentDialog.Visibility = Visibility.Visible;
        }

        private void EditEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _isEditEquipmentMode = true;
            DialogTitle.Text = "Редактирование оборудования";

            EquipNameBox.Text = _selectedEquipment.Name;
            EquipInvBox.Text = _selectedEquipment.InventoryNumber;

            for (int i = 0; i < EquipCategoryCombo.Items.Count; i++)
            {
                var item = (ComboBoxItem)EquipCategoryCombo.Items[i];
                if (item.Content.ToString() == _selectedEquipment.Category)
                {
                    EquipCategoryCombo.SelectedIndex = i;
                    break;
                }
            }

            for (int i = 0; i < EquipUnitCombo.Items.Count; i++)
            {
                var item = (ComboBoxItem)EquipUnitCombo.Items[i];
                if (item.Content.ToString() == _selectedEquipment.Unit)
                {
                    EquipUnitCombo.SelectedIndex = i;
                    break;
                }
            }

            EquipQuantityBox.Text = _selectedEquipment.Quantity.ToString();
            EquipPriceBox.Text = _selectedEquipment.Price.ToString();
            EquipNoteBox.Text = _selectedEquipment.Note ?? string.Empty;

            EquipmentDialog.Visibility = Visibility.Visible;
        }

        private async void DeleteEquipmentButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedEquipment == null)
            {
                MessageBox.Show("Выберите оборудование", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedEquipment.Quantity != 0)
            {
                MessageBox.Show("Нельзя удалить оборудование с ненулевым остатком", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            var result = MessageBox.Show($"Удалить '{_selectedEquipment.Name}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                bool success = await _dbService.DeleteEquipment(_selectedEquipment.Id);
                if (success)
                {
                    await LoadEquipment();
                    MessageBox.Show("Оборудование удалено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        /// <summary>
        /// Обработчик кнопки входа
        /// </summary>
        private async void LoginButton_Click(object sender, RoutedEventArgs e)
        {
            string login = LoginBox.Text.Trim();
            string password = PasswordBox.Password;

            if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
            {
                ShowLoginError("Введите логин и пароль");
                return;
            }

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
                    ShowLoginError("Пользователь не найден");
                    return;
                }

                if (user.PasswordHash != password)
                {
                    ShowLoginError("Неверный пароль");
                    return;
                }

                if (user.Role.ToString() != "Administrator")
                {
                    ShowLoginError("Доступ запрещён. Только для администраторов.");
                    return;
                }

                // Успешный вход
                Models.AuthData.UserId = user.Id;
                Models.AuthData.FullName = user.FullName;
                Models.AuthData.Role = "Administrator";
                Models.AuthData.IsAuthenticated = true;

                UserInfoText.Text = $"{user.FullName} (Администратор)";

                // Обновляем строку подключения в сервисе
                _dbService.UpdateConnectionString(_connectionString);

                // Загружаем данные
                await LoadEquipment();
                await LoadUsers();

                // Показываем основную панель
                LoginPanel.Visibility = Visibility.Collapsed;
                MainPanel.Visibility = Visibility.Visible;
            }
            catch (Exception ex)
            {
                ShowLoginError($"Ошибка: {ex.Message}");
            }
            finally
            {
                LoginButton.IsEnabled = true;
                LoginProgress.Visibility = Visibility.Collapsed;
            }
        }

        /// <summary>
        /// Показать ошибку входа
        /// </summary>
        private void ShowLoginError(string message)
        {
            ErrorMessage.Text = message;
            ErrorMessage.Visibility = Visibility.Visible;
        }

        private async void DialogSaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(EquipNameBox.Text) || string.IsNullOrWhiteSpace(EquipInvBox.Text))
            {
                MessageBox.Show("Заполните наименование и инвентарный номер", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!int.TryParse(EquipQuantityBox.Text, out int quantity) || quantity < 0)
            {
                MessageBox.Show("Введите корректное количество", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!decimal.TryParse(EquipPriceBox.Text, out decimal price) || price < 0)
            {
                MessageBox.Show("Введите корректную стоимость", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var category = (EquipCategoryCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "Прочее";
            var unit = (EquipUnitCombo.SelectedItem as ComboBoxItem)?.Content.ToString() ?? "шт";

            var equipment = new Equipment
            {
                Id = _isEditEquipmentMode ? (_selectedEquipment?.Id ?? 0) : 0,
                Name = EquipNameBox.Text.Trim(),
                InventoryNumber = EquipInvBox.Text.Trim(),
                Category = category,
                Unit = unit,
                Quantity = quantity,
                Price = price,
                Note = EquipNoteBox.Text?.Trim(),
                CreatedAt = DateTime.Now
            };

            bool success = _isEditEquipmentMode ? await _dbService.UpdateEquipment(equipment) : await _dbService.CreateEquipment(equipment);

            if (success)
            {
                await LoadEquipment();
                EquipmentDialog.Visibility = Visibility.Collapsed;
                MessageBox.Show(_isEditEquipmentMode ? "Оборудование обновлено" : "Оборудование добавлено", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Ошибка сохранения. Возможно, инвентарный номер уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void DialogCancelButton_Click(object sender, RoutedEventArgs e)
        {
            EquipmentDialog.Visibility = Visibility.Collapsed;
        }

        private void AddUserButton_Click(object sender, RoutedEventArgs e)
        {
            _isEditUserMode = false;
            UserDialogTitle.Text = "Добавление пользователя";

            UserLoginBox.Text = string.Empty;
            UserPasswordBox.Password = string.Empty;
            UserFullNameBox.Text = string.Empty;
            UserRoleCombo.SelectedIndex = 0;

            UserDialog.Visibility = Visibility.Visible;
        }

        private void EditUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            _isEditUserMode = true;
            UserDialogTitle.Text = "Редактирование пользователя";

            UserLoginBox.Text = _selectedUser.Login;
            UserPasswordBox.Password = string.Empty;
            UserFullNameBox.Text = _selectedUser.FullName;

            string roleStr = _selectedUser.Role.ToString();
            for (int i = 0; i < UserRoleCombo.Items.Count; i++)
            {
                var item = (ComboBoxItem)UserRoleCombo.Items[i];
                if (item.Tag.ToString() == roleStr)
                {
                    UserRoleCombo.SelectedIndex = i;
                    break;
                }
            }

            UserDialog.Visibility = Visibility.Visible;
        }



        private async void DeleteUserButton_Click(object sender, RoutedEventArgs e)
        {
            if (_selectedUser == null)
            {
                MessageBox.Show("Выберите пользователя", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (_selectedUser.Id == Models.AuthData.UserId)
            {
                MessageBox.Show("Нельзя удалить самого себя", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var result = MessageBox.Show($"Удалить пользователя '{_selectedUser.Login}'?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
            if (result == MessageBoxResult.Yes)
            {
                bool success = await _dbService.DeleteUser(_selectedUser.Id);
                if (success)
                {
                    await LoadUsers();
                    MessageBox.Show("Пользователь удалён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка удаления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private async void UserDialogSaveButton_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(UserLoginBox.Text) || string.IsNullOrWhiteSpace(UserFullNameBox.Text))
            {
                MessageBox.Show("Заполните логин и ФИО", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            var role = (UserRoleCombo.SelectedItem as ComboBoxItem)?.Tag.ToString() ?? "Storekeeper";

            if (_isEditUserMode && _selectedUser != null)
            {
                _selectedUser.Login = UserLoginBox.Text;
                if (!string.IsNullOrWhiteSpace(UserPasswordBox.Password))
                {
                    _selectedUser.PasswordHash = UserPasswordBox.Password;
                }
                _selectedUser.FullName = UserFullNameBox.Text;
                _selectedUser.Role = Enum.Parse<UserRole>(role);

                bool success = await _dbService.UpdateUser(_selectedUser);
                if (success)
                {
                    await LoadUsers();
                    UserDialog.Visibility = Visibility.Collapsed;
                    MessageBox.Show("Пользователь обновлён", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка обновления", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
            else
            {
                if (string.IsNullOrWhiteSpace(UserPasswordBox.Password))
                {
                    MessageBox.Show("Введите пароль", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }

                bool success = await _dbService.CreateUser(UserLoginBox.Text, UserPasswordBox.Password, UserFullNameBox.Text, role);
                if (success)
                {
                    await LoadUsers();
                    UserDialog.Visibility = Visibility.Collapsed;
                    MessageBox.Show("Пользователь добавлен", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                }
                else
                {
                    MessageBox.Show("Ошибка создания. Возможно, логин уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }

        private void UserDialogCancelButton_Click(object sender, RoutedEventArgs e)
        {
            UserDialog.Visibility = Visibility.Collapsed;
        }

        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            var mainWindow = new MainWindow();
            mainWindow.Show();
            this.Close();
        }
    }
    
}
