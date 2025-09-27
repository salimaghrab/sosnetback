using Npgsql;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System.Data;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class MaintenanceTypeServiceImpl : IMaintenanceTypeDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public MaintenanceTypeServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task<List<MaintenanceType>> GetAllMaintenanceTypesAsync()
        {
            var maintenanceTypes = new List<MaintenanceType>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Code, IntervalDays, CreatedAt, UpdatedAt FROM MaintenanceTypes ORDER BY Code";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    maintenanceTypes.Add(new MaintenanceType
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        IntervalDays = reader.GetInt32(reader.GetOrdinal("IntervalDays")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                    });
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return maintenanceTypes;
        }

        public async Task<MaintenanceType?> GetMaintenanceTypeByIdAsync(Guid maintenanceTypeId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Code, IntervalDays, CreatedAt, UpdatedAt FROM MaintenanceTypes WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", maintenanceTypeId);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new MaintenanceType
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        IntervalDays = reader.GetInt32(reader.GetOrdinal("IntervalDays")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                    };
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<MaintenanceType?> GetMaintenanceTypeByCodeAsync(string code)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Code, IntervalDays, CreatedAt, UpdatedAt FROM MaintenanceTypes WHERE Code = @Code";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Code", code);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new MaintenanceType
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        IntervalDays = reader.GetInt32(reader.GetOrdinal("IntervalDays")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                    };
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<MaintenanceType> AddMaintenanceTypeAsync(MaintenanceType maintenanceType)
        {
            try
            {
                await _connectionDb.OpenAsync();
                maintenanceType.Id = Guid.NewGuid();
                maintenanceType.CreatedAt = DateTime.UtcNow;
                maintenanceType.UpdatedAt = DateTime.UtcNow;

                var query = @"INSERT INTO MaintenanceTypes (Id, Name, Code, IntervalDays, CreatedAt, UpdatedAt) 
                              VALUES (@Id, @Name, @Code, @IntervalDays, @CreatedAt, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", maintenanceType.Id);
                cmd.Parameters.AddWithValue("@Name", maintenanceType.Name);
                cmd.Parameters.AddWithValue("@Code", maintenanceType.Code);
                cmd.Parameters.AddWithValue("@IntervalDays", maintenanceType.IntervalDays);
                cmd.Parameters.AddWithValue("@CreatedAt", maintenanceType.CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedAt", maintenanceType.UpdatedAt);

                await cmd.ExecuteNonQueryAsync();
                return maintenanceType;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<MaintenanceType> UpdateMaintenanceTypeAsync(MaintenanceType maintenanceType)
        {
            try
            {
                await _connectionDb.OpenAsync();
                maintenanceType.UpdatedAt = DateTime.UtcNow;

                var query = @"UPDATE MaintenanceTypes 
                              SET Name = @Name, Code = @Code, IntervalDays = @IntervalDays, UpdatedAt = @UpdatedAt
                              WHERE Id = @Id";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", maintenanceType.Id);
                cmd.Parameters.AddWithValue("@Name", maintenanceType.Name);
                cmd.Parameters.AddWithValue("@Code", maintenanceType.Code);
                cmd.Parameters.AddWithValue("@IntervalDays", maintenanceType.IntervalDays);
                cmd.Parameters.AddWithValue("@UpdatedAt", maintenanceType.UpdatedAt);

                await cmd.ExecuteNonQueryAsync();
                return maintenanceType;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteMaintenanceTypeAsync(Guid maintenanceTypeId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "DELETE FROM MaintenanceTypes WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", maintenanceTypeId);
                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> MaintenanceTypeExistsAsync(Guid maintenanceTypeId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(1) FROM MaintenanceTypes WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", maintenanceTypeId);
                var result = (long)await cmd.ExecuteScalarAsync();
                return result > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> MaintenanceTypeCodeExistsAsync(string code)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(1) FROM MaintenanceTypes WHERE Code = @Code";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Code", code);
                var result = (long)await cmd.ExecuteScalarAsync();
                return result > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }
    }
}
