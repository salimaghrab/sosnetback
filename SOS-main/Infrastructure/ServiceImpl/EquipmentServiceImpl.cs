using Npgsql;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System.Data;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class EquipmentServiceImpl : IEquipmentDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public EquipmentServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task AddEquipmentAsync(Equipment equipment)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"INSERT INTO equipment 
                     (Id, EquipmentModelId, SerialNumber, Location, Quantity, Status, 
                      BackupAvailable, EmergencyStickerUpdated, HasZoneChart, HasOMManual, 
                      InstallationDate, LastMaintenanceDate, NextMaintenanceDate, CreatedAt, UpdatedAt) 
                      VALUES (@Id, @EquipmentModelId, @SerialNumber, @Location, @Quantity, @Status, 
                              @BackupAvailable, @EmergencyStickerUpdated, @HasZoneChart, @HasOMManual, 
                              @InstallationDate, @LastMaintenanceDate, @NextMaintenanceDate, @CreatedAt, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", equipment.Id);
                cmd.Parameters.AddWithValue("@EquipmentModelId", equipment.EquipmentModelId);
                cmd.Parameters.AddWithValue("@SerialNumber", (object?)equipment.SerialNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", (object?)equipment.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Quantity", equipment.Quantity);
                cmd.Parameters.AddWithValue("@Status", (object?)equipment.Status ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BackupAvailable", equipment.BackupAvailable);
                cmd.Parameters.AddWithValue("@EmergencyStickerUpdated", equipment.EmergencyStickerUpdated);
                cmd.Parameters.AddWithValue("@HasZoneChart", equipment.HasZoneChart);
                cmd.Parameters.AddWithValue("@HasOMManual", equipment.HasOMManual);
                cmd.Parameters.AddWithValue("@InstallationDate", (object?)equipment.InstallationDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastMaintenanceDate", (object?)equipment.LastMaintenanceDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NextMaintenanceDate", (object?)equipment.NextMaintenanceDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedAt", equipment.CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedAt", equipment.UpdatedAt);

                await cmd.ExecuteNonQueryAsync();
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteEquipmentAsync(Guid equipmentId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "DELETE FROM equipment WHERE Id = @EquipmentId";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@EquipmentId", equipmentId);
                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting equipment: " + ex.Message);
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Equipment>> GetAllEquipmentsAsync()
        {
            var equipments = new List<Equipment>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
            SELECT 
                e.*,
                em.ModelName as EquipmentModelName,
                em.SystemType,
                em.Category,
                em.SubCategory,
                em.Description as ModelDescription,
                em.Specifications,
                em.MaintenanceRequirements,
                em.RecommendedMaintenanceInterval,
                b.Name as BrandName,
                b.Category as BrandCategory
            FROM equipment e
            INNER JOIN equipmentmodels em ON e.EquipmentModelId = em.Id
            INNER JOIN brands b ON em.BrandId = b.Id
            ORDER BY e.InstallationDate DESC";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    equipments.Add(MapEquipmentWithRelatedData(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipments;
        }

        private Equipment MapEquipmentWithRelatedData(NpgsqlDataReader reader)
        {
            var equipment = new Equipment
            {
                Id = reader.GetGuid("Id"),
                EquipmentModelId = reader.GetGuid("EquipmentModelId"),
                SerialNumber = reader.IsDBNull("serialNumber") ? null: reader.GetString("SerialNumber"),
                Location = reader.IsDBNull("Location") ? null : reader.GetString("Location"),
                Quantity = reader.GetInt32("Quantity"),
                Status = reader.IsDBNull("Status") ? null : reader.GetString("Status"),
                BackupAvailable = reader.GetBoolean("BackupAvailable"),
                EmergencyStickerUpdated = reader.GetBoolean("EmergencyStickerUpdated"),
                HasZoneChart = reader.GetBoolean("HasZoneChart"),
                HasOMManual = reader.GetBoolean("HasOMManual"),
                InstallationDate = reader.IsDBNull("InstallationDate") ? null : reader.GetDateTime("InstallationDate"),
                LastMaintenanceDate = reader.IsDBNull("LastMaintenanceDate") ? null : reader.GetDateTime("LastMaintenanceDate"),
                NextMaintenanceDate = reader.IsDBNull("NextMaintenanceDate") ? null : reader.GetDateTime("NextMaintenanceDate"),
                CreatedAt = reader.GetDateTime("CreatedAt"),
                UpdatedAt = reader.GetDateTime("UpdatedAt"),

                // Map the EquipmentModel with Brand
                EquipmentModel = new EquipmentModel
                {
                    Id = reader.GetGuid("EquipmentModelId"),
                    ModelName = reader.IsDBNull("EquipmentModelName") ? null : reader.GetString("EquipmentModelName"),
                    SystemType = reader.IsDBNull("SystemType") ? null : reader.GetString("SystemType"),
                    Category = reader.IsDBNull("Category") ? null : reader.GetString("Category"),
                    SubCategory = reader.IsDBNull("SubCategory") ? null : reader.GetString("SubCategory"),
                    Description = reader.IsDBNull("ModelDescription") ? null : reader.GetString("ModelDescription"),
                    Specifications = reader.IsDBNull("Specifications") ? null : reader.GetString("Specifications"),
                    MaintenanceRequirements = reader.IsDBNull("MaintenanceRequirements") ? null : reader.GetString("MaintenanceRequirements"),
                    RecommendedMaintenanceInterval = reader.GetInt32("RecommendedMaintenanceInterval"),

                    // Map the Brand
                    Brand = new Brand
                    {
                        Name = reader.GetString("BrandName"),
                        Category = reader.IsDBNull("BrandCategory") ? null : reader.GetString("BrandCategory")
                    }
                }
            };

            return equipment;
        }
        public async Task<Equipment?> GetEquipmentByIdAsync(Guid equipmentId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT * FROM equipment WHERE Id = @Id";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", equipmentId);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapEquipment(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> UpdateEquipmentAsync(Equipment equipment)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"UPDATE equipment 
                              SET  EquipmentModelId = @EquipmentModelId, 
                                  SerialNumber = @SerialNumber, Location = @Location, Quantity = @Quantity, 
                                  Status = @Status, BackupAvailable = @BackupAvailable, 
                                  EmergencyStickerUpdated = @EmergencyStickerUpdated, HasZoneChart = @HasZoneChart, 
                                  HasOMManual = @HasOMManual, InstallationDate = @InstallationDate, 
                                  LastMaintenanceDate = @LastMaintenanceDate, NextMaintenanceDate = @NextMaintenanceDate, 
                                  UpdatedAt = @UpdatedAt
                              WHERE Id = @Id";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", equipment.Id);
                cmd.Parameters.AddWithValue("@EquipmentModelId", equipment.EquipmentModelId);
                cmd.Parameters.AddWithValue("@SerialNumber", (object?)equipment.SerialNumber ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Location", (object?)equipment.Location ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Quantity", equipment.Quantity);
                cmd.Parameters.AddWithValue("@Status", (object?)equipment.Status ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@BackupAvailable", equipment.BackupAvailable);
                cmd.Parameters.AddWithValue("@EmergencyStickerUpdated", equipment.EmergencyStickerUpdated);
                cmd.Parameters.AddWithValue("@HasZoneChart", equipment.HasZoneChart);
                cmd.Parameters.AddWithValue("@HasOMManual", equipment.HasOMManual);
                cmd.Parameters.AddWithValue("@InstallationDate", (object?)equipment.InstallationDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LastMaintenanceDate", (object?)equipment.LastMaintenanceDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@NextMaintenanceDate", (object?)equipment.NextMaintenanceDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UpdatedAt", equipment.UpdatedAt);

                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating equipment: " + ex.Message);
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> EquipmentExistsAsync(Guid equipmentId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT 1 FROM equipment WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", equipmentId);
                var result = await cmd.ExecuteScalarAsync();
                return result != null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Equipment>> FindBySiteIdAsync(Guid siteId)
        {
            var equipments = new List<Equipment>();
            try
            {
                await _connectionDb.OpenAsync();

                // Updated query to include EquipmentModel and Brand data
                var query = @"
SELECT 
    e.*,
    em.ModelName as EquipmentModelName,
    em.SystemType,
    em.Category,
    em.SubCategory,
    em.Description as ModelDescription,
    em.Specifications,
    em.MaintenanceRequirements,
    em.RecommendedMaintenanceInterval,
    em.MaintenanceFrequency,
    em.MaintenanceFrequencyDays,
    b.Name as BrandName,
    b.Category as BrandCategory
FROM equipment e
INNER JOIN equipmentmodels em ON e.EquipmentModelId = em.Id
INNER JOIN brands b ON em.BrandId = b.Id
WHERE e.SiteId = @SiteId 
ORDER BY e.InstallationDate DESC";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@SiteId", siteId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    equipments.Add(MapEquipmentWithRelatedData(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipments;
        }
        public async Task<List<Equipment>> FindByEquipmentModelIdAsync(Guid equipmentModelId)
        {
            var equipments = new List<Equipment>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT * FROM equipment WHERE EquipmentModelId = @EquipmentModelId ORDER BY InstallationDate DESC";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@EquipmentModelId", equipmentModelId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    equipments.Add(MapEquipment(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipments;
        }

        public async Task<List<Equipment>> FindByCategoryAsync(string category)
        {
            var equipments = new List<Equipment>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT e.* FROM equipment e 
                              INNER JOIN equipment_models em ON e.EquipmentModelId = em.Id 
                              WHERE em.Category ILIKE @Category ORDER BY e.InstallationDate DESC";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Category", $"%{category}%");
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    equipments.Add(MapEquipment(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipments;
        }

        public async Task<List<Equipment>> FindByStatusAsync(string status)
        {
            var equipments = new List<Equipment>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT * FROM equipment WHERE Status ILIKE @Status ORDER BY InstallationDate DESC";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Status", $"%{status}%");
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    equipments.Add(MapEquipment(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipments;
        }

        public async Task<List<Equipment>> FindBySystemTypeAsync(string systemType)
        {
            var equipments = new List<Equipment>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT e.* FROM equipment e 
                              INNER JOIN equipment_models em ON e.EquipmentModelId = em.Id 
                              WHERE em.SystemType ILIKE @SystemType ORDER BY e.InstallationDate DESC";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@SystemType", $"%{systemType}%");
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    equipments.Add(MapEquipment(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return equipments;
        }

        // ✅ Mapper to avoid duplication
        private Equipment MapEquipment(NpgsqlDataReader reader)
        {
            return new Equipment
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                EquipmentModelId = reader.GetGuid(reader.GetOrdinal("EquipmentModelId")),
                SerialNumber = reader.IsDBNull(reader.GetOrdinal("SerialNumber")) ? null : reader.GetString(reader.GetOrdinal("SerialNumber")),
                Location = reader.IsDBNull(reader.GetOrdinal("Location")) ? null : reader.GetString(reader.GetOrdinal("Location")),
                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                Status = reader.IsDBNull(reader.GetOrdinal("Status")) ? null : reader.GetString(reader.GetOrdinal("Status")),
                BackupAvailable = reader.GetBoolean(reader.GetOrdinal("BackupAvailable")),
                EmergencyStickerUpdated = reader.GetBoolean(reader.GetOrdinal("EmergencyStickerUpdated")),
                HasZoneChart = reader.GetBoolean(reader.GetOrdinal("HasZoneChart")),
                HasOMManual = reader.GetBoolean(reader.GetOrdinal("HasOMManual")),
                InstallationDate = reader.IsDBNull(reader.GetOrdinal("InstallationDate")) ? null : reader.GetDateTime(reader.GetOrdinal("InstallationDate")),
                LastMaintenanceDate = reader.IsDBNull(reader.GetOrdinal("LastMaintenanceDate")) ? null : reader.GetDateTime(reader.GetOrdinal("LastMaintenanceDate")),
                NextMaintenanceDate = reader.IsDBNull(reader.GetOrdinal("NextMaintenanceDate")) ? null : reader.GetDateTime(reader.GetOrdinal("NextMaintenanceDate")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}
