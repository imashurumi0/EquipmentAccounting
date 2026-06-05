using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace EquipmentAccounting.Data.Entities
{
    /// <summary>
    /// Тип электронного документа
    /// </summary>
    public enum DocumentType
    {
        Invoice,        // Приходная накладная
        Request,        // Требование на выдачу
        WriteOffAct     // Акт списания
    }

    /// <summary>
    /// Статус электронного документа
    /// </summary>
    public enum DocumentStatus
    {
        Draft,      // Черновик
        Completed,  // Проведён
        Cancelled   // Аннулирован
    }

    /// <summary>
    /// Сущность "Электронный документ"
    /// </summary>
    public class ElectronicDocument : BaseEntity
    {
        /// <summary>
        /// Тип документа
        /// </summary>
        public DocumentType Type { get; set; }

        /// <summary>
        /// Номер документа
        /// </summary>
        [Required]
        [MaxLength(50)]
        public string DocumentNumber { get; set; } = string.Empty;

        /// <summary>
        /// Дата создания документа
        /// </summary>
        public DateTime DocumentDate { get; set; } = DateTime.Now;

        /// <summary>
        /// Идентификатор контрагента (поставщика или подразделения-получателя)
        /// </summary>
        public int? CounterpartyId { get; set; }

        /// <summary>
        /// Статус документа
        /// </summary>
        public DocumentStatus Status { get; set; } = DocumentStatus.Draft;

        /// <summary>
        /// Основание (причина операции)
        /// </summary>
        [MaxLength(500)]
        public string? Reason { get; set; }

        /// <summary>
        /// Идентификатор пользователя, создавшего документ
        /// </summary>
        public int CreatedByUserId { get; set; }

        /// <summary>
        /// Навигационное свойство к контрагенту
        /// </summary>
        public virtual Counterparty? Counterparty { get; set; }

        /// <summary>
        /// Навигационное свойство к пользователю
        /// </summary>
        public virtual User? CreatedByUser { get; set; }

        /// <summary>
        /// Навигационное свойство к операциям
        /// </summary>
        public virtual ICollection<WarehouseOperation> Operations { get; set; } = new List<WarehouseOperation>();
    }
}
