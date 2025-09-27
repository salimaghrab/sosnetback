using Npgsql;
using SOS_main.Models.Domaine;
using System.Data;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class ServiceTypeServiceImpl : IServiceTypeDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public ServiceTypeServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task<List<ServiceType>> GetAllServiceTypesAsync()
        {
            var serviceTypes = new List<ServiceType>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Code, Description, Category, CreatedAt, UpdatedAt FROM ServiceTypes ORDER BY Code";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    serviceTypes.Add(MapReaderToServiceType(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return serviceTypes;
        }

        public async Task<ServiceType?> GetServiceTypeByIdAsync(Guid serviceTypeId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Code, Description, Category, CreatedAt, UpdatedAt FROM ServiceTypes WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", serviceTypeId);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapReaderToServiceType(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<ServiceType?> GetServiceTypeByCodeAsync(string code)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Code, Description, Category, CreatedAt, UpdatedAt FROM ServiceTypes WHERE Code = @Code";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Code", code);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapReaderToServiceType(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<ServiceType> AddServiceTypeAsync(ServiceType serviceType)
        {
            try
            {
                await _connectionDb.OpenAsync();
                serviceType.Id = Guid.NewGuid();
                serviceType.CreatedAt = DateTime.UtcNow;
                serviceType.UpdatedAt = DateTime.UtcNow;

                var query = @"INSERT INTO ServiceTypes (Id, Code, Description, Category, CreatedAt, UpdatedAt) 
                             VALUES (@Id, @Code, @Description, @Category, @CreatedAt, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", serviceType.Id);
                cmd.Parameters.AddWithValue("@Code", serviceType.Code);
                cmd.Parameters.AddWithValue("@Description", serviceType.Description);
                cmd.Parameters.AddWithValue("@Category", (object?)serviceType.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedAt", serviceType.CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedAt", serviceType.UpdatedAt);

                await cmd.ExecuteNonQueryAsync();
                return serviceType;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<ServiceType> UpdateServiceTypeAsync(ServiceType serviceType)
        {
            try
            {
                await _connectionDb.OpenAsync();
                serviceType.UpdatedAt = DateTime.UtcNow;

                var query = @"UPDATE ServiceTypes 
                              SET Code = @Code, Description = @Description, Category = @Category, UpdatedAt = @UpdatedAt
                              WHERE Id = @Id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", serviceType.Id);
                cmd.Parameters.AddWithValue("@Code", serviceType.Code);
                cmd.Parameters.AddWithValue("@Description", serviceType.Description);
                cmd.Parameters.AddWithValue("@Category", (object?)serviceType.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UpdatedAt", serviceType.UpdatedAt);

                await cmd.ExecuteNonQueryAsync();
                return serviceType;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteServiceTypeAsync(Guid serviceTypeId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "DELETE FROM ServiceTypes WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", serviceTypeId);

                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> ServiceTypeExistsAsync(Guid serviceTypeId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(1) FROM ServiceTypes WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", serviceTypeId);

                var count = (long)await cmd.ExecuteScalarAsync();
                return count > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> ServiceTypeCodeExistsAsync(string code)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(1) FROM ServiceTypes WHERE Code = @Code";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Code", code);

                var count = (long)await cmd.ExecuteScalarAsync();
                return count > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<ServiceType>> GetServiceTypesByCategoryAsync(string category)
        {
            var serviceTypes = new List<ServiceType>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Code, Description, Category, CreatedAt, UpdatedAt FROM ServiceTypes WHERE Category = @Category";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Category", category);

                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    serviceTypes.Add(MapReaderToServiceType(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return serviceTypes;
        }

        // Small helper to avoid repeating field mapping
        private ServiceType MapReaderToServiceType(NpgsqlDataReader reader)
        {
            return new ServiceType
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                Code = reader.GetString(reader.GetOrdinal("Code")),
                Description = reader.GetString(reader.GetOrdinal("Description")),
                Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}
