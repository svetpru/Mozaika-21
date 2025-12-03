using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;

namespace MaterialInventoryApp
{
    public class DatabaseHelper
    {
        private string connectionString;

        public DatabaseHelper(string dbPath)
        {
            connectionString = $"Data Source={dbPath};";
        }

        // Метод аутентификации пользователя
        public User AuthenticateUser(string username, string password)
        {
            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM \"Пользователи\" WHERE username = @username AND password = @password";

                using (var command = new SqliteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);

                    using (var reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Username = reader["username"].ToString(),
                                Password = reader["password"].ToString(),
                                Role = reader["role"].ToString(),
                                FullName = reader["full_name"] != DBNull.Value ? reader["full_name"].ToString() : null,
                                BirthDate = reader["birth_date"] != DBNull.Value ? reader["birth_date"].ToString() : null,
                                Passport = reader["passport"] != DBNull.Value ? reader["passport"].ToString() : null,
                                BankDetails = reader["bank_details"] != DBNull.Value ? reader["bank_details"].ToString() : null,
                                MaritalStatus = reader["marital_status"] != DBNull.Value ? reader["marital_status"].ToString() : null,
                                HealthStatus = reader["health_status"] != DBNull.Value ? reader["health_status"].ToString() : null,
                                Position = reader["position"] != DBNull.Value ? reader["position"].ToString() : null
                            };
                        }
                    }
                }
            }

            return null;
        }

        // Получение всех пользователей
        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Пользователи ORDER BY username";

                using (var command = new SqliteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Username = reader["username"].ToString(),
                            Password = reader["password"].ToString(),
                            Role = reader["role"].ToString(),
                            FullName = reader["full_name"] != DBNull.Value ? reader["full_name"].ToString() : null,
                            BirthDate = reader["birth_date"] != DBNull.Value ? reader["birth_date"].ToString() : null,
                            Passport = reader["passport"] != DBNull.Value ? reader["passport"].ToString() : null,
                            BankDetails = reader["bank_details"] != DBNull.Value ? reader["bank_details"].ToString() : null,
                            MaritalStatus = reader["marital_status"] != DBNull.Value ? reader["marital_status"].ToString() : null,
                            HealthStatus = reader["health_status"] != DBNull.Value ? reader["health_status"].ToString() : null,
                            Position = reader["position"] != DBNull.Value ? reader["position"].ToString() : null
                        });
                    }
                }
            }

            return users;
        }

        // Добавление пользователя
        public bool AddUser(User user)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                    INSERT INTO Пользователи 
                    (username, password, role, full_name, birth_date, passport, 
                     bank_details, marital_status, health_status, position) 
                    VALUES (@username, @password, @role, @full_name, @birth_date, @passport, 
                            @bank_details, @marital_status, @health_status, @position)";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@username", user.Username);
                        command.Parameters.AddWithValue("@password", user.Password);
                        command.Parameters.AddWithValue("@role", user.Role);
                        command.Parameters.AddWithValue("@full_name", user.FullName ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@birth_date", user.BirthDate ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@passport", user.Passport ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@bank_details", user.BankDetails ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@marital_status", user.MaritalStatus ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@health_status", user.HealthStatus ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@position", user.Position ?? (object)DBNull.Value);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении пользователя: {ex.Message}", ex);
            }
        }

        // Обновление пользователя
        public bool UpdateUser(User user)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                    UPDATE Пользователи SET 
                    password = @password, 
                    full_name = @full_name, 
                    birth_date = @birth_date, 
                    passport = @passport, 
                    bank_details = @bank_details, 
                    marital_status = @marital_status, 
                    health_status = @health_status, 
                    position = @position
                    WHERE id = @id AND username = @username";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", user.Id);
                        command.Parameters.AddWithValue("@username", user.Username);
                        command.Parameters.AddWithValue("@password", user.Password);
                        command.Parameters.AddWithValue("@full_name", user.FullName ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@birth_date", user.BirthDate ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@passport", user.Passport ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@bank_details", user.BankDetails ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@marital_status", user.MaritalStatus ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@health_status", user.HealthStatus ?? (object)DBNull.Value);
                        command.Parameters.AddWithValue("@position", user.Position ?? (object)DBNull.Value);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении пользователя: {ex.Message}", ex);
            }
        }

        // Удаление пользователя
        public bool DeleteUser(int id)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Пользователи WHERE id = @id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении пользователя: {ex.Message}", ex);
            }
        }


        public List<Material> GetAllMaterials()
        {
            var materials = new List<Material>();

            using (var connection = new SqliteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Материалы ORDER BY наименование";

                using (var command = new SqliteCommand(query, connection))
                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        materials.Add(new Material
                        {
                            Id = Convert.ToInt32(reader["id"]),
                            Type = reader["тип"] != DBNull.Value ? reader["тип"].ToString() : null,
                            Name = reader["наименование"].ToString(),
                            QuantityPerPackage = reader["колво_в_уп"] != DBNull.Value ?
                                Convert.ToInt32(reader["колво_в_уп"]) : (int?)null,
                            Unit = reader["ед_изм"].ToString(),
                            Description = reader["описание"] != DBNull.Value ?
                                reader["описание"].ToString() : null,
                            Price = Convert.ToDecimal(reader["цена"]),
                            StockQuantity = Convert.ToInt32(reader["остаток_на_складе"]),
                            MinQuantity = Convert.ToInt32(reader["мин_остаток"])
                        });
                    }
                }
            }

            return materials;
        }

        // Добавление нового материала
        public bool AddMaterial(Material material)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"INSERT INTO Материалы 
                                    (тип, наименование, колво_в_уп, ед_изм, описание, 
                                     цена, остаток_на_складе, мин_остаток) 
                                    VALUES (@тип, @наименование, @колво_в_уп, @ед_изм, 
                                            @описание, @цена, @остаток_на_складе, @мин_остаток)";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@тип", (object)material.Type ?? DBNull.Value);
                        command.Parameters.AddWithValue("@наименование", material.Name);
                        command.Parameters.AddWithValue("@колво_в_уп",
                            material.QuantityPerPackage.HasValue ? (object)material.QuantityPerPackage.Value : DBNull.Value);
                        command.Parameters.AddWithValue("@ед_изм", material.Unit);
                        command.Parameters.AddWithValue("@описание",
                            (object)material.Description ?? DBNull.Value);
                        command.Parameters.AddWithValue("@цена", material.Price);
                        command.Parameters.AddWithValue("@остаток_на_складе", material.StockQuantity);
                        command.Parameters.AddWithValue("@мин_остаток", material.MinQuantity);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при добавлении материала: {ex.Message}", ex);
            }
        }

        // Обновление материала
        public bool UpdateMaterial(Material material)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"UPDATE Материалы SET 
                                    тип = @тип, 
                                    наименование = @наименование, 
                                    колво_в_уп = @колво_в_уп, 
                                    ед_изм = @ед_изм, 
                                    описание = @описание, 
                                    цена = @цена, 
                                    остаток_на_складе = @остаток_на_складе, 
                                    мин_остаток = @мин_остаток 
                                    WHERE id = @id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", material.Id);
                        command.Parameters.AddWithValue("@тип", (object)material.Type ?? DBNull.Value);
                        command.Parameters.AddWithValue("@наименование", material.Name);
                        command.Parameters.AddWithValue("@колво_в_уп",
                            material.QuantityPerPackage.HasValue ? (object)material.QuantityPerPackage.Value : DBNull.Value);
                        command.Parameters.AddWithValue("@ед_изм", material.Unit);
                        command.Parameters.AddWithValue("@описание",
                            (object)material.Description ?? DBNull.Value);
                        command.Parameters.AddWithValue("@цена", material.Price);
                        command.Parameters.AddWithValue("@остаток_на_складе", material.StockQuantity);
                        command.Parameters.AddWithValue("@мин_остаток", material.MinQuantity);

                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при обновлении материала: {ex.Message}", ex);
            }
        }

        // Удаление материала
        public bool DeleteMaterial(int id)
        {
            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "DELETE FROM Материалы WHERE id = @id";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@id", id);
                        return command.ExecuteNonQuery() > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка при удалении материала: {ex.Message}", ex);
            }
        }
        // Получение поставщиков для конкретного материала
        public List<MaterialSupplier> GetSuppliersForMaterial(int materialId)
        {
            var suppliers = new List<MaterialSupplier>();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                    SELECT 
                        p.id_поставщик as SupplierId,
                        p.id_материал as MaterialId,
                        p.цена_поставки as SupplyPrice,
                        p.мин_заказ as MinOrder,
                        s.название as SupplierName,
                        s.тип as SupplierType,
                        s.ИНН as INN,
                        m.наименование as MaterialName
                    FROM Поставщик_Материал p
                    INNER JOIN Поставщики s ON p.id_поставщик = s.id
                    INNER JOIN Материалы m ON p.id_материал = m.id
                    WHERE p.id_материал = @materialId
                    ORDER BY s.название";

                    using (var command = new SqliteCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@materialId", materialId);

                        using (var reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                suppliers.Add(new MaterialSupplier
                                {
                                    SupplierId = Convert.ToInt32(reader["SupplierId"]),
                                    MaterialId = Convert.ToInt32(reader["MaterialId"]),
                                    SupplyPrice = Convert.ToDecimal(reader["SupplyPrice"]),
                                    MinOrder = Convert.ToInt32(reader["MinOrder"]),
                                    SupplierName = reader["SupplierName"].ToString(),
                                    MaterialName = reader["MaterialName"].ToString()
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки поставщиков: {ex.Message}", ex);
            }

            return suppliers;
        }

        // Получение всех связей материал-поставщик
        public List<MaterialSupplier> GetAllMaterialSuppliers()
        {
            var suppliers = new List<MaterialSupplier>();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = @"
                    SELECT 
                        p.id_поставщик as SupplierId,
                        p.id_материал as MaterialId,
                        p.цена_поставки as SupplyPrice,
                        p.мин_заказ as MinOrder,
                        s.название as SupplierName,
                        s.тип as SupplierType,
                        s.ИНН as INN,
                        m.наименование as MaterialName
                    FROM Поставщик_Материал p
                    INNER JOIN Поставщики s ON p.id_поставщик = s.id
                    INNER JOIN Материалы m ON p.id_материал = m.id
                    ORDER BY m.наименование, s.название";

                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            suppliers.Add(new MaterialSupplier
                            {
                                SupplierId = Convert.ToInt32(reader["SupplierId"]),
                                MaterialId = Convert.ToInt32(reader["MaterialId"]),
                                SupplyPrice = Convert.ToDecimal(reader["SupplyPrice"]),
                                MinOrder = Convert.ToInt32(reader["MinOrder"]),
                                SupplierName = reader["SupplierName"].ToString(),
                                MaterialName = reader["MaterialName"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки поставщиков: {ex.Message}", ex);
            }

            return suppliers;
        }

        // Получение всех поставщиков
        public List<Supplier> GetAllSuppliers()
        {
            var suppliers = new List<Supplier>();

            try
            {
                using (var connection = new SqliteConnection(connectionString))
                {
                    connection.Open();
                    string query = "SELECT * FROM Поставщики ORDER BY название";

                    using (var command = new SqliteCommand(query, connection))
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            suppliers.Add(new Supplier
                            {
                                Id = Convert.ToInt32(reader["id"]),
                                Type = reader["тип"] != DBNull.Value ? reader["тип"].ToString() : null,
                                Name = reader["название"].ToString(),
                                INN = reader["ИНН"].ToString()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка загрузки поставщиков: {ex.Message}", ex);
            }

            return suppliers;
        }
    }
}