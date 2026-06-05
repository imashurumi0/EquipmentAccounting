using DocumentFormat.OpenXml.Spreadsheet;
using EquipmentAccounting.Client.Employee.Models;
using EquipmentAccounting.Client.Employee.Services;
using EquipmentAccounting.Data.Entities;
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

namespace EquipmentAccounting.Client.Employee
{
    /// <summary>
    /// Главное окно приложения для сотрудника
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DatabaseService _dbService;
        private List<Equipment> _equipmentList;
        private List<Counterparty> _suppliers;
        private List<Counterparty> _departments;

        public MainWindow()
        {
            InitializeComponent();
            _dbService = new DatabaseService();
            _equipmentList = new List<Equipment>();
            _suppliers = new List<Counterparty>();
            _departments = new List<Counterparty>();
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
                ErrorMessage.Text = "Введите логин и пароль";
                ErrorMessage.Visibility = Visibility.Visible;
                return;
            }

            LoginButton.IsEnabled = false;
            ErrorMessage.Visibility = Visibility.Collapsed;

            var (success, userId, fullName, role) = await _dbService.Login(login, password);

            if (success && (role == "Storekeeper" || role == "Accountant"))
            {
                Models.AuthData.UserId = userId;
                Models.AuthData.FullName = fullName;
                Models.AuthData.Role = role;
                Models.AuthData.IsAuthenticated = true;

                UserInfoText.Text = $"{Models.AuthData.FullName} ({Models.AuthData.Role})";

                await LoadEquipment();
                await LoadCounterparties();
                await LoadHistory();
                await LoadSummary();
                await LoadEquipmentForCombos();

                LoginPanel.Visibility = Visibility.Collapsed;
                MainPanel.Visibility = Visibility.Visible;
            }
            else
            {
                ErrorMessage.Text = "Неверный логин, пароль или недостаточно прав";
                ErrorMessage.Visibility = Visibility.Visible;
            }

            LoginButton.IsEnabled = true;
        }

        /// <summary>
        /// Обработчик кнопки выхода
        /// </summary>
        private void LogoutButton_Click(object sender, RoutedEventArgs e)
        {
            Models.AuthData.Clear();
            LoginBox.Text = string.Empty;
            PasswordBox.Password = string.Empty;
            ErrorMessage.Visibility = Visibility.Collapsed;

            LoginPanel.Visibility = Visibility.Visible;
            MainPanel.Visibility = Visibility.Collapsed;
        }

        /// <summary>
        /// Загрузка списка оборудования
        /// </summary>
        private async Task LoadEquipment()
        {
            _equipmentList = await _dbService.GetEquipment();
            EquipmentGrid.ItemsSource = _equipmentList;
        }

        /// <summary>
        /// Загрузка оборудования для выпадающих списков
        /// </summary>
        private async Task LoadEquipmentForCombos()
        {
            var equipment = await _dbService.GetEquipment();

            // Для приёмки
            ReceiptEquipmentCombo.Items.Clear();
            ReceiptEquipmentCombo.ItemsSource = equipment;
            ReceiptEquipmentCombo.DisplayMemberPath = "Name";
            ReceiptEquipmentCombo.SelectedValuePath = "Id";

            // Для выдачи
            IssueEquipmentCombo.Items.Clear();
            IssueEquipmentCombo.ItemsSource = equipment;
            IssueEquipmentCombo.DisplayMemberPath = "Name";
            IssueEquipmentCombo.SelectedValuePath = "Id";

            // Для отчётов (с опцией "Все")
            ReportEquipmentCombo.Items.Clear();
            var equipmentList = equipment.ToList();
            var allOption = new Equipment
            {
                Id = 0,
                Name = "Все оборудование",
                InventoryNumber = "ALL",
                Category = "",
                Unit = "",
                Quantity = 0,
                Price = 0
            };
            var listWithAll = new List<Equipment> { allOption };
            listWithAll.AddRange(equipmentList);
            ReportEquipmentCombo.ItemsSource = listWithAll;
            ReportEquipmentCombo.DisplayMemberPath = "Name";
            ReportEquipmentCombo.SelectedValuePath = "Id";
        }

        /// <summary>
        /// Загрузка контрагентов
        /// </summary>

        private async Task LoadCounterparties()
        {
            _suppliers = await _dbService.GetSuppliers();
            _departments = await _dbService.GetDepartments();

            ReceiptSupplierCombo.Items.Clear();
            ReceiptSupplierCombo.ItemsSource = _suppliers;
            ReceiptSupplierCombo.DisplayMemberPath = "Name";
            ReceiptSupplierCombo.SelectedValuePath = "Id";

            IssueDepartmentCombo.Items.Clear();
            IssueDepartmentCombo.ItemsSource = _departments;
            IssueDepartmentCombo.DisplayMemberPath = "Name";
            IssueDepartmentCombo.SelectedValuePath = "Id";
        }

        
        

        /// <summary>
        /// Загрузка истории операций
        /// </summary>
        private async Task LoadHistory()
        {
            var operations = await _dbService.GetOperations();
            HistoryGrid.ItemsSource = operations;
        }

        /// <summary>
        /// Загрузка сводки
        /// </summary>
        private async Task LoadSummary()
        {
            var (totalQuantity, totalValue, todayOpsCount, todayReceipt, todayIssue) = await _dbService.GetSummary();
            TotalQuantityText.Text = totalQuantity.ToString();
            TotalValueText.Text = totalValue.ToString("N0");
            TodayOpsText.Text = todayOpsCount.ToString();
            TodayReceiptIssueText.Text = $"+{todayReceipt}/-{todayIssue}";
        }

        /// <summary>
        /// Поиск оборудования
        /// </summary>
        private async void SearchButton_Click(object sender, RoutedEventArgs e)
        {
            string query = SearchBox.Text.Trim();
            if (string.IsNullOrEmpty(query))
            {
                await LoadEquipment();
            }
            else
            {
                var results = await _dbService.SearchEquipment(query);
                EquipmentGrid.ItemsSource = results;
            }
        }

        /// <summary>
        /// Приёмка оборудования
        /// </summary>
        private async void ReceiptButton_Click(object sender, RoutedEventArgs e)
        {
            if (ReceiptEquipmentCombo.SelectedItem == null)
            {
                ReceiptResultText.Text = "Выберите оборудование";
                ReceiptResultText.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (!int.TryParse(ReceiptQuantityBox.Text, out int quantity) || quantity <= 0)
            {
                ReceiptResultText.Text = "Введите корректное количество";
                ReceiptResultText.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (ReceiptSupplierCombo.SelectedItem == null)
            {
                ReceiptResultText.Text = "Выберите поставщика";
                ReceiptResultText.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            var equipment = (Equipment)ReceiptEquipmentCombo.SelectedItem;
            var supplier = (Counterparty)ReceiptSupplierCombo.SelectedItem;

            ReceiptButton.IsEnabled = false;

            var (success, message, documentNumber) = await _dbService.Receipt(
                equipment.Id, quantity, supplier.Id, ReceiptReasonBox.Text, Models.AuthData.UserId);

            if (success)
            {
                ReceiptResultText.Text = $"Приёмка выполнена. Документ: {documentNumber}";
                ReceiptResultText.Foreground = System.Windows.Media.Brushes.Green;

                await LoadEquipment();
                await LoadHistory();
                await LoadSummary();
                await LoadEquipmentForCombos();

                ReceiptQuantityBox.Text = string.Empty;
                ReceiptReasonBox.Text = string.Empty;
            }
            else
            {
                ReceiptResultText.Text = message;
                ReceiptResultText.Foreground = System.Windows.Media.Brushes.Red;
            }

            ReceiptButton.IsEnabled = true;
        }

        /// <summary>
        /// Выдача оборудования
        /// </summary>
        private async void IssueButton_Click(object sender, RoutedEventArgs e)
        {
            if (IssueEquipmentCombo.SelectedItem == null)
            {
                IssueResultText.Text = "Выберите оборудование";
                IssueResultText.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (!int.TryParse(IssueQuantityBox.Text, out int quantity) || quantity <= 0)
            {
                IssueResultText.Text = "Введите корректное количество";
                IssueResultText.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            if (IssueDepartmentCombo.SelectedItem == null)
            {
                IssueResultText.Text = "Выберите получателя";
                IssueResultText.Foreground = System.Windows.Media.Brushes.Red;
                return;
            }

            var equipment = (Equipment)IssueEquipmentCombo.SelectedItem;
            var department = (Counterparty)IssueDepartmentCombo.SelectedItem;

            IssueButton.IsEnabled = false;

            var (success, message, documentNumber) = await _dbService.Issue(
                equipment.Id, quantity, department.Id, IssueReasonBox.Text, Models.AuthData.UserId);

            if (success)
            {
                IssueResultText.Text = $"Выдача выполнена. Документ: {documentNumber}";
                IssueResultText.Foreground = System.Windows.Media.Brushes.Green;

                await LoadEquipment();
                await LoadHistory();
                await LoadSummary();
                await LoadEquipmentForCombos();

                IssueQuantityBox.Text = string.Empty;
                IssueReasonBox.Text = string.Empty;
            }
            else
            {
                IssueResultText.Text = message;
                IssueResultText.Foreground = System.Windows.Media.Brushes.Red;
            }

            IssueButton.IsEnabled = true;
        }

        /// <summary>
        /// Формирование отчёта (простой вывод сообщения)
        /// </summary>
        private void ReportButton_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Функция формирования отчёта в разработке.\nВ без-API версии отчёты формируются через прямой запрос к БД.",
                "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }
}