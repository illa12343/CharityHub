using CharityHub.Data;
using CharityHub.Models;
using MySqlConnector;

namespace CharityHub.Services
{
    /// <summary>
    /// Складські операції, які змінюють залишки товарів:
    ///  1) прийом гуманітарного вантажу (залишки збільшуються);
    ///  2) формування наборів (товари списуються зі складу).
    /// Обидві операції виконуються в ТРАНЗАКЦІЇ: або всі зміни зберігаються, або жодна.
    /// </summary>
    public static class WarehouseService
    {
        /// <summary>
        /// Прийом вантажу від донора.
        /// Для кожного товару: збільшуємо залишок і записуємо рух «IN» в історію складу.
        /// </summary>
        public static void ReceiveShipment(int donorId, DateTime date, string note, List<ShipmentItem> items)
        {
            if (donorId == 0) throw new Exception("Виберіть донора.");
            if (items.Count == 0) throw new Exception("Додайте хоча б один товар до вантажу.");
            if (date.Date > DateTime.Today) throw new Exception("Дата надходження не може бути в майбутньому.");

            using (MySqlConnection connection = Db.Open())
            using (MySqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    foreach (ShipmentItem item in items)
                    {
                        Db.Run(connection, transaction,
                            "UPDATE products SET quantity = quantity + @qty WHERE id = @id",
                            Db.P("@qty", item.Quantity), Db.P("@id", item.ProductId));

                        Db.Run(connection, transaction,
                            @"INSERT INTO stock_movements (product_id, donor_id, movement_type, quantity, movement_date, note, user_id)
                              VALUES (@product, @donor, 'IN', @qty, @date, @note, @user)",
                            Db.P("@product", item.ProductId), Db.P("@donor", donorId), Db.P("@qty", item.Quantity),
                            Db.P("@date", date.Date), Db.P("@note", note), Db.P("@user", AuthService.CurrentUser.Id));
                    }
                    transaction.Commit();     // усе пройшло успішно — зберігаємо
                }
                catch
                {
                    transaction.Rollback();   // помилка — скасовуємо всі зміни
                    throw;
                }
            }
        }

        /// <summary>
        /// Перевірка наявності товарів для count наборів (кнопка «Перевірити наявність», нічого не змінює).
        /// Повертає null, якщо товарів достатньо, або список того, чого не вистачає.
        /// </summary>
        public static string CheckShortage(int kitId, int count)
        {
            using (MySqlConnection connection = Db.Open())
                return FindShortage(connection, null, kitId, count);
        }

        /// <summary>
        /// Формування count наборів:
        ///  1. Перевіряємо, чи вистачає КОЖНОГО товару (FOR UPDATE блокує рядки товарів до кінця транзакції).
        ///  2. Списуємо товари зі складу і записуємо рух «OUT».
        ///  3. Збільшуємо кількість готових наборів.
        /// </summary>
        public static void PackKits(int kitId, int count)
        {
            if (kitId == 0) throw new Exception("Виберіть набір.");
            if (count <= 0) throw new Exception("Кількість наборів має бути більшою за 0.");

            using (MySqlConnection connection = Db.Open())
            using (MySqlTransaction transaction = connection.BeginTransaction())
            {
                try
                {
                    // Блокуємо товари набору, щоб ніхто інший не змінив залишки одночасно з нами
                    Db.Run(connection, transaction,
                        "SELECT p.id FROM products p JOIN kit_items k ON k.product_id = p.id WHERE k.kit_id = @kit FOR UPDATE",
                        Db.P("@kit", kitId));

                    string shortage = FindShortage(connection, transaction, kitId, count);
                    if (shortage != null)
                        throw new Exception("Недостатньо товарів на складі:\n\n" + shortage);

                    // Крок 2: списання (одним запитом для всіх товарів набору)
                    Db.Run(connection, transaction,
                        @"UPDATE products p JOIN kit_items k ON k.product_id = p.id
                          SET p.quantity = p.quantity - k.quantity * @count
                          WHERE k.kit_id = @kit",
                        Db.P("@count", count), Db.P("@kit", kitId));

                    Db.Run(connection, transaction,
                        @"INSERT INTO stock_movements (product_id, movement_type, quantity, movement_date, note, user_id)
                          SELECT k.product_id, 'OUT', -k.quantity * @count, CURDATE(),
                                 CONCAT('Формування наборів: ', kt.name, ' × ', @count), @user
                          FROM kit_items k JOIN kits kt ON kt.id = k.kit_id
                          WHERE k.kit_id = @kit",
                        Db.P("@count", count), Db.P("@kit", kitId), Db.P("@user", AuthService.CurrentUser.Id));

                    // Крок 3: готових наборів стало більше
                    Db.Run(connection, transaction,
                        "UPDATE kits SET ready_quantity = ready_quantity + @count WHERE id = @kit",
                        Db.P("@count", count), Db.P("@kit", kitId));

                    transaction.Commit();
                }
                catch
                {
                    transaction.Rollback();
                    throw;
                }
            }
        }

        /// <summary>
        /// Шукає товари, яких не вистачає: на складі менше, ніж «кількість у наборі × кількість наборів».
        /// transaction може бути null (звичайна перевірка без змін).
        /// </summary>
        private static string FindShortage(MySqlConnection connection, MySqlTransaction transaction, int kitId, int count)
        {
            object itemsCount = Db.Run(connection, transaction,
                "SELECT COUNT(*) FROM kit_items WHERE kit_id = @kit", Db.P("@kit", kitId));
            if (Convert.ToInt32(itemsCount) == 0) return "У наборі немає жодного товару.";

            object missing = Db.Run(connection, transaction,
                @"SELECT GROUP_CONCAT(CONCAT('• ', p.name, ': потрібно ', k.quantity * @count, ' ', p.unit,
                                             ', на складі ', p.quantity) SEPARATOR '\n')
                  FROM kit_items k JOIN products p ON p.id = k.product_id
                  WHERE k.kit_id = @kit AND p.quantity < k.quantity * @count",
                Db.P("@kit", kitId), Db.P("@count", count));
            return missing == null || missing == DBNull.Value ? null : missing.ToString();
        }
    }
}
