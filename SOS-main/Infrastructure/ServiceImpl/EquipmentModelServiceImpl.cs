using Npgsql;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System.Data;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class EquipmentModelServiceImpl : IEquipmentModelDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public EquipmentModelServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task<List<EquipmentModel>> GetAllEquipmentModelsAsync()
        {
            var equipmentModels = new List<EquipmentModel>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT em.Id, em.BrandId, em.ModelName, em.SystemType, em.Category, em.SubCategory, 
       em.Description, em.Specifications, em.MaintenanceRequirements, em.RecommendedMaintenanceInterval,
       em.MaintenanceFrequency, em.MaintenanceFrequencyDays, em.CreatedAt, em.UpdatedAt,
       b.Name
FROM EquipmentModels em
LEFT JOIN Brands b ON em.BrandId = b.Id
ORDER BY em.ModelName;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var equipmentModel = MapReaderToEquipmentModel(reader);
                    equipmentModels.Add(equipmentModel);
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipmentModels;
        }

        public async Task<EquipmentModel?> GetEquipmentModelByIdAsync(Guid equipmentModelId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT em.Id, em.BrandId, em.ModelName, em.SystemType, em.Category, em.SubCategory, 
       em.Description, em.Specifications, em.MaintenanceRequirements, em.RecommendedMaintenanceInterval,
       em.MaintenanceFrequency, em.MaintenanceFrequencyDays, em.CreatedAt, em.UpdatedAt,
       b.Name
FROM EquipmentModels em
LEFT JOIN Brands b ON em.BrandId = b.Id
WHERE em.Id = @Id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", equipmentModelId);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapReaderToEquipmentModel(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<EquipmentModel> AddEquipmentModelAsync(EquipmentModel equipmentModel)
        {
            try
            {
                await _connectionDb.OpenAsync();
                equipmentModel.Id = equipmentModel.Id == Guid.Empty ? Guid.NewGuid() : equipmentModel.Id;
                equipmentModel.CreatedAt = equipmentModel.CreatedAt == default ? DateTime.UtcNow : equipmentModel.CreatedAt;
                equipmentModel.UpdatedAt = DateTime.UtcNow;

                var query = @"INSERT INTO EquipmentModels 
                             (Id, BrandId, ModelName, SystemType, Category, SubCategory, Description, Specifications, 
                              MaintenanceRequirements, RecommendedMaintenanceInterval, MaintenanceFrequency, 
                              MaintenanceFrequencyDays, CreatedAt, UpdatedAt) 
                             VALUES 
                             (@Id, @BrandId, @ModelName, @SystemType, @Category, @SubCategory, @Description, @Specifications, 
                              @MaintenanceRequirements, @RecommendedMaintenanceInterval, @MaintenanceFrequency, 
                              @MaintenanceFrequencyDays, @CreatedAt, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                AddEquipmentModelParameters(cmd, equipmentModel);

                await cmd.ExecuteNonQueryAsync();
                return equipmentModel;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<EquipmentModel> UpdateEquipmentModelAsync(EquipmentModel equipmentModel)
        {
            try
            {
                await _connectionDb.OpenAsync();
                equipmentModel.UpdatedAt = DateTime.UtcNow;

                var query = @"UPDATE EquipmentModels SET 
                             BrandId = @BrandId, 
                             ModelName = @ModelName, 
                             SystemType = @SystemType, 
                             Category = @Category, 
                             SubCategory = @SubCategory, 
                             Description = @Description, 
                             Specifications = @Specifications, 
                             MaintenanceRequirements = @MaintenanceRequirements, 
                             RecommendedMaintenanceInterval = @RecommendedMaintenanceInterval, 
                             MaintenanceFrequency = @MaintenanceFrequency, 
                             MaintenanceFrequencyDays = @MaintenanceFrequencyDays, 
                             UpdatedAt = @UpdatedAt 
                             WHERE Id = @Id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                AddEquipmentModelParameters(cmd, equipmentModel);

                await cmd.ExecuteNonQueryAsync();
                return equipmentModel;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteEquipmentModelAsync(Guid equipmentModelId)
        {
            try
            {
                await _connectionDb.OpenAsync();

                // Check if equipment model is used by any equipment
                var checkQuery = "SELECT COUNT(1) FROM Equipment WHERE EquipmentModelId = @Id;";
                using var checkCmd = new NpgsqlCommand(checkQuery, _connectionDb);
                checkCmd.Parameters.AddWithValue("@Id", equipmentModelId);

                var countObj = await checkCmd.ExecuteScalarAsync();
                var count = Convert.ToInt32(countObj ?? 0);
                if (count > 0)
                {
                    throw new InvalidOperationException("Cannot delete equipment model that is referenced by existing equipment.");
                }

                var deleteQuery = "DELETE FROM EquipmentModels WHERE Id = @Id;";
                using var deleteCmd = new NpgsqlCommand(deleteQuery, _connectionDb);
                deleteCmd.Parameters.AddWithValue("@Id", equipmentModelId);

                var rowsAffected = await deleteCmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> EquipmentModelExistsAsync(Guid equipmentModelId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(1) FROM EquipmentModels WHERE Id = @Id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", equipmentModelId);

                var result = await cmd.ExecuteScalarAsync();
                var count = Convert.ToInt64(result ?? 0L);
                return count > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<EquipmentModel>> GetEquipmentModelsByBrandAsync(Guid brandId)
        {
            var equipmentModels = new List<EquipmentModel>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT em.Id, em.BrandId, em.ModelName, em.SystemType, em.Category, em.SubCategory, 
       em.Description, em.Specifications, em.MaintenanceRequirements, em.RecommendedMaintenanceInterval,
       em.MaintenanceFrequency, em.MaintenanceFrequencyDays, em.CreatedAt, em.UpdatedAt,
       b.Name
FROM EquipmentModels em
LEFT JOIN Brands b ON em.BrandId = b.Id
WHERE em.BrandId = @BrandId
ORDER BY em.ModelName;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@BrandId", brandId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    equipmentModels.Add(MapReaderToEquipmentModel(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipmentModels;
        }

        public async Task<List<EquipmentModel>> GetEquipmentModelsBySystemTypeAsync(string systemType)
        {
            var equipmentModels = new List<EquipmentModel>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT em.Id, em.BrandId, em.ModelName, em.SystemType, em.Category, em.SubCategory, 
       em.Description, em.Specifications, em.MaintenanceRequirements, em.RecommendedMaintenanceInterval,
       em.MaintenanceFrequency, em.MaintenanceFrequencyDays, em.CreatedAt, em.UpdatedAt,
       b.Name
FROM EquipmentModels em
LEFT JOIN Brands b ON em.BrandId = b.Id
WHERE em.SystemType = @SystemType
ORDER BY em.ModelName;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@SystemType", systemType ?? (object)DBNull.Value);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    equipmentModels.Add(MapReaderToEquipmentModel(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipmentModels;
        }

        public async Task<List<EquipmentModel>> GetEquipmentModelsByCategoryAsync(string category)
        {
            var equipmentModels = new List<EquipmentModel>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT em.Id, em.BrandId, em.ModelName, em.SystemType, em.Category, em.SubCategory, 
       em.Description, em.Specifications, em.MaintenanceRequirements, em.RecommendedMaintenanceInterval,
       em.MaintenanceFrequency, em.MaintenanceFrequencyDays, em.CreatedAt, em.UpdatedAt,
       b.Name
FROM EquipmentModels em
LEFT JOIN Brands b ON em.BrandId = b.Id
WHERE em.Category = @Category
ORDER BY em.ModelName;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Category", category ?? (object)DBNull.Value);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    equipmentModels.Add(MapReaderToEquipmentModel(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipmentModels;
        }

        // New: filter by maintenance frequency (string)
        public async Task<List<EquipmentModel>> GetEquipmentModelsByMaintenanceFrequencyAsync(string frequency)
        {
            var equipmentModels = new List<EquipmentModel>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT em.Id, em.BrandId, em.ModelName, em.SystemType, em.Category, em.SubCategory, 
       em.Description, em.Specifications, em.MaintenanceRequirements, em.RecommendedMaintenanceInterval,
       em.MaintenanceFrequency, em.MaintenanceFrequencyDays, em.CreatedAt, em.UpdatedAt,
       b.Name
FROM EquipmentModels em
LEFT JOIN Brands b ON em.BrandId = b.Id
WHERE em.MaintenanceFrequency ILIKE @Freq
ORDER BY em.ModelName;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Freq", $"%{frequency}%");
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    equipmentModels.Add(MapReaderToEquipmentModel(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipmentModels;
        }

        // New: update maintenance frequency and days for an equipment model
        public async Task<bool> UpdateMaintenanceFrequencyAsync(Guid equipmentModelId, string frequency, int frequencyDays)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
UPDATE EquipmentModels
SET MaintenanceFrequency = @Freq,
    MaintenanceFrequencyDays = @FreqDays,
    UpdatedAt = @UpdatedAt
WHERE Id = @Id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Freq", (object?)frequency ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@FreqDays", frequencyDays);
                cmd.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);
                cmd.Parameters.AddWithValue("@Id", equipmentModelId);

                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        // Distinct lists
        public async Task<List<string>> GetDistinctCategoriesAsync()
        {
            var list = new List<string>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT DISTINCT Category FROM EquipmentModels WHERE Category IS NOT NULL ORDER BY Category;";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(reader.GetString(0));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return list;
        }

        public async Task<List<string>> GetDistinctSystemTypesAsync()
        {
            var list = new List<string>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT DISTINCT SystemType FROM EquipmentModels WHERE SystemType IS NOT NULL ORDER BY SystemType;";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(reader.GetString(0));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return list;
        }

        public async Task<List<string>> GetDistinctMaintenanceFrequenciesAsync()
        {
            var list = new List<string>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT DISTINCT MaintenanceFrequency FROM EquipmentModels WHERE MaintenanceFrequency IS NOT NULL ORDER BY MaintenanceFrequency;";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    list.Add(reader.GetString(0));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return list;
        }

        // Helper methods
        private EquipmentModel MapReaderToEquipmentModel(NpgsqlDataReader reader)
        {
            // use GetOrdinal to be safe and consistent
            var em = new EquipmentModel
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                BrandId = reader.GetGuid(reader.GetOrdinal("BrandId")),
                ModelName = reader.IsDBNull(reader.GetOrdinal("ModelName")) ? null : reader.GetString(reader.GetOrdinal("ModelName")),
                SystemType = reader.IsDBNull(reader.GetOrdinal("SystemType")) ? null : reader.GetString(reader.GetOrdinal("SystemType")),
                Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                SubCategory = reader.IsDBNull(reader.GetOrdinal("SubCategory")) ? null : reader.GetString(reader.GetOrdinal("SubCategory")),
                Description = reader.IsDBNull(reader.GetOrdinal("Description")) ? null : reader.GetString(reader.GetOrdinal("Description")),
                Specifications = reader.IsDBNull(reader.GetOrdinal("Specifications")) ? null : reader.GetString(reader.GetOrdinal("Specifications")),
                MaintenanceRequirements = reader.IsDBNull(reader.GetOrdinal("MaintenanceRequirements")) ? null : reader.GetString(reader.GetOrdinal("MaintenanceRequirements")),
                RecommendedMaintenanceInterval = reader.IsDBNull(reader.GetOrdinal("RecommendedMaintenanceInterval")) ? 0 : reader.GetInt32(reader.GetOrdinal("RecommendedMaintenanceInterval")),
                MaintenanceFrequency = reader.IsDBNull(reader.GetOrdinal("MaintenanceFrequency")) ? null : reader.GetString(reader.GetOrdinal("MaintenanceFrequency")),
                MaintenanceFrequencyDays = reader.IsDBNull(reader.GetOrdinal("MaintenanceFrequencyDays")) ? 0 : reader.GetInt32(reader.GetOrdinal("MaintenanceFrequencyDays")),
                CreatedAt = reader.IsDBNull(reader.GetOrdinal("CreatedAt")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.IsDBNull(reader.GetOrdinal("UpdatedAt")) ? DateTime.MinValue : reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
                        return em;
        }

        private void AddEquipmentModelParameters(NpgsqlCommand cmd, EquipmentModel equipmentModel)
        {
            cmd.Parameters.AddWithValue("@Id", equipmentModel.Id);
            cmd.Parameters.AddWithValue("@BrandId", equipmentModel.BrandId);
            cmd.Parameters.AddWithValue("@ModelName", (object?)equipmentModel.ModelName ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SystemType", (object?)equipmentModel.SystemType ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Category", (object?)equipmentModel.Category ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SubCategory", (object?)equipmentModel.SubCategory ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Description", (object?)equipmentModel.Description ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Specifications", (object?)equipmentModel.Specifications ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MaintenanceRequirements", (object?)equipmentModel.MaintenanceRequirements ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@RecommendedMaintenanceInterval", equipmentModel.RecommendedMaintenanceInterval);
            cmd.Parameters.AddWithValue("@MaintenanceFrequency", (object?)equipmentModel.MaintenanceFrequency ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@MaintenanceFrequencyDays", equipmentModel.MaintenanceFrequencyDays);
            cmd.Parameters.AddWithValue("@CreatedAt", equipmentModel.CreatedAt);
            cmd.Parameters.AddWithValue("@UpdatedAt", equipmentModel.UpdatedAt);
        }
    }
}
