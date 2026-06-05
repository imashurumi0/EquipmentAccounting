using ClosedXML.Excel;
using EquipmentAccounting.Shared.Dto;
using System;
using System.Collections.Generic;
using System.Text;

namespace EquipmentAccounting.Shared.Export
{
    /// <summary>
    /// Сервис для экспорта данных в Excel
    /// </summary>
    public static class ExcelExportService
    {
        /// <summary>
        /// Экспорт списка операций в Excel файл
        /// </summary>
        public static byte[] ExportOperationsToExcel(List<OperationReportItemDto> operations, DateTime startDate, DateTime endDate)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Отчёт по операциям");

            // Заголовок
            worksheet.Cell(1, 1).Value = $"Отчёт по движению оборудования за период с {startDate:dd.MM.yyyy} по {endDate:dd.MM.yyyy}";
            worksheet.Range(1, 1, 1, 6).Merge().Style.Font.SetBold(true).Font.SetFontSize(14);

            // Заголовки колонок
            worksheet.Cell(3, 1).Value = "Дата";
            worksheet.Cell(3, 2).Value = "Тип операции";
            worksheet.Cell(3, 3).Value = "Оборудование";
            worksheet.Cell(3, 4).Value = "Количество";
            worksheet.Cell(3, 5).Value = "Документ";
            worksheet.Cell(3, 6).Value = "Контрагент";

            var headerRange = worksheet.Range(3, 1, 3, 6);
            headerRange.Style.Font.SetBold(true);
            headerRange.Style.Fill.SetBackgroundColor(XLColor.LightGray);

            // Данные
            int row = 4;
            foreach (var op in operations)
            {
                worksheet.Cell(row, 1).Value = op.OperationDate.ToString("dd.MM.yyyy HH:mm");
                worksheet.Cell(row, 2).Value = op.OperationType;
                worksheet.Cell(row, 3).Value = op.EquipmentName;
                worksheet.Cell(row, 4).Value = op.Quantity;
                worksheet.Cell(row, 5).Value = op.DocumentNumber;
                worksheet.Cell(row, 6).Value = op.CounterpartyName;
                row++;
            }

            // Итоговая строка
            worksheet.Cell(row + 1, 3).Value = "Итого:";
            worksheet.Cell(row + 1, 4).Value = operations.Sum(o => o.Quantity);
            worksheet.Range(row + 1, 3, row + 1, 4).Style.Font.SetBold(true);

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }

        /// <summary>
        /// Экспорт списка оборудования в Excel
        /// </summary>
        public static byte[] ExportEquipmentToExcel(List<EquipmentDto> equipment)
        {
            using var workbook = new XLWorkbook();
            var worksheet = workbook.Worksheets.Add("Оборудование");

            worksheet.Cell(1, 1).Value = "Список оборудования на складе";
            worksheet.Range(1, 1, 1, 6).Merge().Style.Font.SetBold(true).Font.SetFontSize(14);

            worksheet.Cell(3, 1).Value = "Инв. номер";
            worksheet.Cell(3, 2).Value = "Наименование";
            worksheet.Cell(3, 3).Value = "Категория";
            worksheet.Cell(3, 4).Value = "Количество";
            worksheet.Cell(3, 5).Value = "Ед. изм.";
            worksheet.Cell(3, 6).Value = "Стоимость";

            var headerRange = worksheet.Range(3, 1, 3, 6);
            headerRange.Style.Font.SetBold(true);
            headerRange.Style.Fill.SetBackgroundColor(XLColor.LightGray);

            int row = 4;
            foreach (var eq in equipment)
            {
                worksheet.Cell(row, 1).Value = eq.InventoryNumber;
                worksheet.Cell(row, 2).Value = eq.Name;
                worksheet.Cell(row, 3).Value = eq.Category;
                worksheet.Cell(row, 4).Value = eq.Quantity;
                worksheet.Cell(row, 5).Value = eq.Unit;
                worksheet.Cell(row, 6).Value = eq.Price;
                row++;
            }

            worksheet.Columns().AdjustToContents();

            using var stream = new MemoryStream();
            workbook.SaveAs(stream);
            return stream.ToArray();
        }
    }
}
