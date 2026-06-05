using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Windows;


namespace EquipmentAccounting.Client.Employee
{

    /// <summary>
    /// Класс приложения для клиента-сотрудника
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Строка подключения к SQL Server
        /// </summary>
        public static readonly string ConnectionString = "Server=(localdb)\\MSSQLLocalDB;Database=EquipmentAccountingDB;Trusted_Connection=True;MultipleActiveResultSets=true";
    }
}
