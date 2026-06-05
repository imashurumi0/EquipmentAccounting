using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EquipmentAccounting.Data.Entities
{
    /// <summary>
    /// Тип контрагента
    /// </summary>
    public enum CounterpartyType
    {
        Supplier,       // Поставщик
        Department      // Подразделение-получатель
    }

    /// <summary>
    /// Сущность "Контрагент" (поставщик или подразделение)
    /// </summary>
    public class Counterparty : BaseEntity
    {
        /// <summary>
        /// Наименование контрагента
        /// </summary>
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// Тип контрагента
        /// </summary>
        public CounterpartyType Type { get; set; }

        /// <summary>
        /// Контактное лицо
        /// </summary>
        [MaxLength(100)]
        public string? ContactPerson { get; set; }

        /// <summary>
        /// Телефон
        /// </summary>
        [MaxLength(20)]
        public string? Phone { get; set; }

        /// <summary>
        /// Адрес
        /// </summary>
        [MaxLength(300)]
        public string? Address { get; set; }

        /// <summary>
        /// Навигационное свойство для документов
        /// </summary>
        public virtual ICollection<ElectronicDocument> Documents { get; set; } = new List<ElectronicDocument>();
    }
}
