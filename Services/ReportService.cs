using System.Data;
using ClosedXML.Excel;
using CharityHub.Data;
using MySqlConnector;

namespace CharityHub.Services
{
    /// <summary>
    /// Створення Excel-звіту за період за допомогою бібліотеки ClosedXML.
    /// Порядок: беремо дані SQL-запитами → кожну таблицю записуємо на окремий аркуш → зберігаємо файл.
    /// </summary>
    public static class ReportService
    {
        public const string FundName = "Благодійний фонд «Надія Поруч» (демо)";

        /// <summary>Підсумкові показники за період (таблиця «Показник — Значення»).</summary>
        public static DataTable GetSummary(DateTime from, DateTime to)
        {
            // Один запит, кожен рядок — окремий показник (UNION ALL об'єднує результати)
            return Db.GetTable(@"
                SELECT 'Отримувачів у базі' AS `Показник`, COUNT(*) AS `Значення` FROM recipients
                UNION ALL
                SELECT 'Отримувачів, які отримали допомогу', COUNT(DISTINCT recipient_id)
                  FROM issuances WHERE issue_date BETWEEN @from AND @to
                UNION ALL
                SELECT CONCAT('Видано: ', k.aid_type), IFNULL(SUM(i.quantity), 0)
                  FROM kits k LEFT JOIN issuances i ON i.kit_id = k.id AND i.issue_date BETWEEN @from AND @to
                  GROUP BY k.aid_type
                UNION ALL
                SELECT 'Передано товарів (одиниць)', IFNULL(SUM(ki.quantity * i.quantity), 0)
                  FROM issuances i JOIN kit_items ki ON ki.kit_id = i.kit_id
                  WHERE i.issue_date BETWEEN @from AND @to
                UNION ALL
                SELECT 'Донорів, які передали допомогу', COUNT(DISTINCT donor_id)
                  FROM stock_movements WHERE movement_type = 'IN' AND movement_date BETWEEN @from AND @to
                UNION ALL
                SELECT 'Залучено волонтерів', COUNT(DISTINCT volunteer_id)
                  FROM volunteer_hours WHERE work_date BETWEEN @from AND @to
                UNION ALL
                SELECT 'Волонтерських годин', IFNULL(SUM(hours), 0)
                  FROM volunteer_hours WHERE work_date BETWEEN @from AND @to",
                Db.P("@from", from.Date), Db.P("@to", to.Date));
        }

        /// <summary>Створює файл звіту в папці folder і повертає повний шлях до нього.</summary>
        public static string CreateReport(DateTime from, DateTime to, string folder)
        {
            if (from.Date > to.Date) throw new Exception("Дата початку періоду не може бути пізніше дати завершення.");

            DataTable issued = Db.GetTable(@"
                SELECT i.issue_date AS `Дата`, CONCAT(r.last_name, ' ', r.first_name) AS `Отримувач`,
                       k.aid_type AS `Тип допомоги`, k.name AS `Набір`, i.quantity AS `Кількість`,
                       u.full_name AS `Видав`
                FROM issuances i
                JOIN recipients r ON r.id = i.recipient_id
                JOIN kits k ON k.id = i.kit_id
                JOIN users u ON u.id = i.user_id
                WHERE i.issue_date BETWEEN @from AND @to ORDER BY i.issue_date", Period(from, to));

            DataTable incoming = Db.GetTable(@"
                SELECT m.movement_date AS `Дата`, d.name AS `Донор`, p.name AS `Товар`,
                       m.quantity AS `Кількість`, p.unit AS `Од.`
                FROM stock_movements m
                JOIN products p ON p.id = m.product_id
                JOIN donors d ON d.id = m.donor_id
                WHERE m.movement_type = 'IN' AND m.movement_date BETWEEN @from AND @to
                ORDER BY m.movement_date", Period(from, to));

            DataTable donors = Db.GetTable(@"
                SELECT d.name AS `Донор`, d.donor_type AS `Тип`, d.phone AS `Телефон`,
                       COUNT(m.id) AS `Позицій надійшло`
                FROM donors d
                LEFT JOIN stock_movements m ON m.donor_id = d.id AND m.movement_date BETWEEN @from AND @to
                GROUP BY d.id, d.name, d.donor_type, d.phone ORDER BY d.name", Period(from, to));

            DataTable volunteers = Db.GetTable(@"
                SELECT CONCAT(v.last_name, ' ', v.first_name) AS `Волонтер`, SUM(h.hours) AS `Годин`
                FROM volunteer_hours h JOIN volunteers v ON v.id = h.volunteer_id
                WHERE h.work_date BETWEEN @from AND @to
                GROUP BY v.id, v.last_name, v.first_name ORDER BY `Годин` DESC", Period(from, to));

            DataTable stock = Db.GetTable(@"
                SELECT name AS `Товар`, category AS `Категорія`, quantity AS `Залишок`, unit AS `Од.`,
                       min_quantity AS `Мінімум`
                FROM products ORDER BY category, name");

            using (XLWorkbook book = new XLWorkbook())
            {
                string period = $"Період: {from:dd.MM.yyyy} — {to:dd.MM.yyyy}";
                AddSheet(book, "Підсумок", "Звіт про діяльність фонду", period, GetSummary(from, to), false);
                AddSheet(book, "Видачі", "Статистика видач", period, issued, true);
                AddSheet(book, "Надходження", "Складські надходження", period, incoming, true);
                AddSheet(book, "Донори", "Інформація про донорів", period, donors, true);
                AddSheet(book, "Волонтери", "Волонтерські години", period, volunteers, true);
                AddSheet(book, "Залишки", "Залишки на складі", "Станом на " + DateTime.Today.ToString("dd.MM.yyyy"), stock, false);

                string path = Path.Combine(folder, $"CharityHub_звіт_{DateTime.Now:yyyyMMdd_HHmmss}.xlsx");
                book.SaveAs(path);
                return path;
            }
        }

        /// <summary>Параметри періоду @from і @to (для кожного запиту створюються нові).</summary>
        private static MySqlParameter[] Period(DateTime from, DateTime to)
        {
            return new[] { Db.P("@from", from.Date), Db.P("@to", to.Date) };
        }

        /// <summary>
        /// Додає аркуш: назва фонду, назва звіту, період, дата створення,
        /// далі таблиця з оформленим заголовком і рядок «Разом» для числових стовпців.
        /// </summary>
        private static void AddSheet(XLWorkbook book, string sheetName, string title, string period, DataTable table, bool withTotals)
        {
            IXLWorksheet sheet = book.Worksheets.Add(sheetName);
            sheet.Cell(1, 1).Value = FundName;
            sheet.Cell(1, 1).Style.Font.Bold = true;
            sheet.Cell(1, 1).Style.Font.FontSize = 14;
            sheet.Cell(2, 1).Value = title;
            sheet.Cell(2, 1).Style.Font.Bold = true;
            sheet.Cell(3, 1).Value = period;
            sheet.Cell(4, 1).Value = "Дата створення: " + DateTime.Now.ToString("dd.MM.yyyy HH:mm");

            int headerRow = 6;
            if (table.Rows.Count == 0)
            {
                sheet.Cell(headerRow, 1).Value = "Немає даних за вибраний період";
                return;
            }

            // InsertTable сам записує заголовки і всі рядки та оформлює їх як таблицю Excel
            IXLTable excelTable = sheet.Cell(headerRow, 1).InsertTable(table);
            excelTable.Theme = XLTableTheme.TableStyleMedium2;

            for (int i = 0; i < table.Columns.Count; i++)
            {
                Type type = table.Columns[i].DataType;

                // Дати показуємо без часу
                if (type == typeof(DateTime))
                    excelTable.DataRange.Column(i + 1).Style.DateFormat.Format = "dd.MM.yyyy";

                // Рядок «Разом»: сума для числових стовпців (крім першого, де підпис)
                bool isNumber = type == typeof(decimal) || type == typeof(int) || type == typeof(long) || type == typeof(double);
                if (withTotals && i > 0 && isNumber)
                {
                    excelTable.ShowTotalsRow = true;
                    excelTable.Field(0).TotalsRowLabel = "Разом";
                    excelTable.Field(i).TotalsRowFunction = XLTotalsRowFunction.Sum;
                }
            }

            sheet.Columns().AdjustToContents(headerRow);   // автоматична ширина стовпців
        }
    }
}
