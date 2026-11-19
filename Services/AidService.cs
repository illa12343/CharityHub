using System.Data;
using CharityHub.Data;
using MySqlConnector;

namespace CharityHub.Services
{
    /// <summary>
    /// ГОЛОВНА БІЗНЕС-ЛОГІКА: видача гуманітарної допомоги.
    ///
    /// Правило фонду: людина (визначається за ІПН або номером документа) може отримати
    /// ОДИН І ТОЙ САМИЙ тип допомоги не частіше ніж раз на 30 днів.
    /// Інший тип допомоги (наприклад, гігієнічний бокс після продуктового набору) не блокується.
    /// </summary>
    public static class AidService
    {
        public const int RepeatDays = 30;

        /// <summary>
        /// Перевірка правила 30 днів.
        /// Повертає null, якщо видавати можна, або текст причини блокування.
        /// transaction може бути null (перевірка кнопкою «Перевірити право»).
        /// </summary>
        public static string CheckRepeat(MySqlConnection connection, MySqlTransaction transaction,
                                         int recipientId, int kitId, DateTime issueDate)
        {
            // Крок 1. Дізнаємося ІПН і номер документа отримувача та тип допомоги вибраного набору
            DataTable info = new DataTable();
            using (MySqlCommand command = new MySqlCommand(
                @"SELECT r.ipn, r.document_number, k.aid_type
                  FROM recipients r, kits k
                  WHERE r.id = @recipient AND k.id = @kit", connection, transaction))
            {
                command.Parameters.AddWithValue("@recipient", recipientId);
                command.Parameters.AddWithValue("@kit", kitId);
                using (MySqlDataReader reader = command.ExecuteReader())
                    info.Load(reader);
            }
            if (info.Rows.Count == 0) throw new Exception("Отримувача або набір не знайдено.");

            object ipn = info.Rows[0]["ipn"];
            string document = info.Rows[0]["document_number"].ToString();
            string aidType = info.Rows[0]["aid_type"].ToString();

            // Крок 2. Шукаємо ОСТАННЮ видачу ТОГО САМОГО типу цій людині (за ІПН або документом),
            //         яка була менше ніж 30 днів тому
            object lastDate = Db.Run(connection, transaction,
                @"SELECT MAX(i.issue_date)
                  FROM issuances i
                  JOIN recipients r ON r.id = i.recipient_id
                  JOIN kits k       ON k.id = i.kit_id
                  WHERE (r.ipn = @ipn OR r.document_number = @doc)
                    AND k.aid_type = @type
                    AND i.issue_date > DATE_SUB(@date, INTERVAL 30 DAY)",
                Db.P("@ipn", ipn), Db.P("@doc", document), Db.P("@type", aidType), Db.P("@date", issueDate.Date));

            // Крок 3. Якщо такої видачі немає — видавати можна
            if (lastDate == null || lastDate == DBNull.Value)
                return null;

            // Крок 4. Формуємо зрозуміле повідомлення з датою, коли можна прийти знову
            DateTime last = Convert.ToDateTime(lastDate);
            return $"Видачу ЗАБЛОКОВАНО.\n\n" +
                   $"«{aidType}» уже видавався цьому отримувачу {last:dd.MM.yyyy}.\n" +
                   $"Повторно отримати цей тип допомоги можна не раніше {last.AddDays(RepeatDays):dd.MM.yyyy}.\n\n" +
                   "Інші типи допомоги видаються без обмежень.";
        }

        /// <summary>Перевірка без збереження — для кнопки «Перевірити право на отримання».</summary>
        public static string CheckRepeat(int recipientId, int kitId, DateTime issueDate)
        {
            using (MySqlConnection connection = Db.Open())
                return CheckRepeat(connection, null, recipientId, kitId, issueDate);
        }

        /// <summary>
        /// Оформлення видачі (усе в одній транзакції):
        ///  1. Повторно перевіряємо правило 30 днів (навіть якщо кнопку перевірки не натискали).
        ///  2. Перевіряємо, чи є потрібна кількість готових наборів.
        ///  3. Записуємо видачу і зменшуємо кількість готових наборів.
        ///  4. Якщо вибрано фото — зберігаємо його як фотозвіт.
        /// </summary>
        public static int Issue(int recipientId, int kitId, DateTime issueDate, int quantity, string comment,
                                byte[] photo, string photoName)
        {
            if (recipientId == 0) throw new Exception("Виберіть отримувача.");
            if (kitId == 0) throw new Exception("Виберіть набір.");
            if (quantity < 1) throw new Exception("Кількість має бути не менше 1.");
            if (issueDate.Date > DateTime.Today) throw new Exception("Дата видачі не може бути в майбутньому.");

            using (MySqlConnection connection = Db.Open())
            using (MySqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    // 1. Правило 30 днів
                    string blockReason = CheckRepeat(connection, transaction, recipientId, kitId, issueDate);
                    if (blockReason != null) throw new Exception(blockReason);

                    // 2. Готові набори (FOR UPDATE — рядок набору блокується до кінця транзакції)
                    int ready = Convert.ToInt32(Db.Run(connection, transaction,
                        "SELECT ready_quantity FROM kits WHERE id = @kit FOR UPDATE", Db.P("@kit", kitId)));
                    if (ready < quantity)
                        throw new Exception($"Недостатньо готових наборів: є {ready}, потрібно {quantity}.\n" +
                                            "Спочатку сформуйте набори в розділі «Набори».");

                    // 3. Запис видачі. LAST_INSERT_ID() повертає номер щойно доданого рядка
                    int issuanceId = Convert.ToInt32(Db.Run(connection, transaction,
                        @"INSERT INTO issuances (recipient_id, kit_id, issue_date, quantity, user_id, comment)
                          VALUES (@recipient, @kit, @date, @qty, @user, @comment);
                          SELECT LAST_INSERT_ID();",
                        Db.P("@recipient", recipientId), Db.P("@kit", kitId), Db.P("@date", issueDate.Date),
                        Db.P("@qty", quantity), Db.P("@user", AuthService.CurrentUser.Id), Db.P("@comment", comment)));

                    Db.Run(connection, transaction,
                        "UPDATE kits SET ready_quantity = ready_quantity - @qty WHERE id = @kit",
                        Db.P("@qty", quantity), Db.P("@kit", kitId));

                    // 4. Фотозвіт (необов'язковий)
                    if (photo != null)
                        Db.Run(connection, transaction,
                            @"INSERT INTO documents (issuance_id, doc_type, file_name, file_data, user_id)
                              VALUES (@issuance, 'Фотозвіт видачі', @name, @data, @user)",
                            Db.P("@issuance", issuanceId), Db.P("@name", photoName), Db.P("@data", photo),
                            Db.P("@user", AuthService.CurrentUser.Id));

                    transaction.Commit();
                    return issuanceId;
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }
    }
}
