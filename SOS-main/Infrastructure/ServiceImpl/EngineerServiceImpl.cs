
using Npgsql;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System.Data;
namespace SOS_main.Infrastructure.ServiceImpl
{
    public class EngineerServiceImpl : IEngineerDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public EngineerServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task<Engineer> AddEngineerAsync(Engineer engineer)
        {
            try
            {
                await _connectionDb.OpenAsync();
                engineer.Id = Guid.NewGuid();
                engineer.CreatedAt = DateTime.UtcNow;
                engineer.UpdatedAt = DateTime.UtcNow;

                var query = @"INSERT INTO Engineers (Id, Name, Code, Email, Phone, IsActive, CreatedAt, UpdatedAt) 
                             VALUES (@Id, @Name, @Code, @Email, @Phone, @IsActive, @CreatedAt, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", engineer.Id);
                cmd.Parameters.AddWithValue("@Name", engineer.Name);
                cmd.Parameters.AddWithValue("@Code", engineer.Code);
                cmd.Parameters.AddWithValue("@Email", (object?)engineer.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", (object?)engineer.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", engineer.IsActive);
                cmd.Parameters.AddWithValue("@CreatedAt", engineer.CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedAt", engineer.UpdatedAt);

                await cmd.ExecuteNonQueryAsync();
                return engineer;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteEngineerAsync(Guid engineerId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "DELETE FROM Engineers WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", engineerId);
                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting engineer: " + ex.Message);
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Engineer>> GetAllEngineersAsync()
        {
            var engineers = new List<Engineer>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Code, Email, Phone, IsActive, CreatedAt, UpdatedAt FROM Engineers ORDER BY Name";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    engineers.Add(new Engineer
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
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
            return engineers;
        }

        public async Task<Engineer?> GetEngineerByIdAsync(Guid engineerId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Code, Email, Phone, IsActive, CreatedAt, UpdatedAt FROM Engineers WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", engineerId);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new Engineer
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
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

        public async Task<Engineer?> GetEngineerByCodeAsync(string code)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Code, Email, Phone, IsActive, CreatedAt, UpdatedAt FROM Engineers WHERE Code = @Code";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Code", code);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new Engineer
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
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

        public async Task<Engineer> UpdateEngineerAsync(Engineer engineer)
        {
            try
            {
                await _connectionDb.OpenAsync();
                engineer.UpdatedAt = DateTime.UtcNow;

                var query = @"UPDATE Engineers SET Name = @Name, Code = @Code, Email = @Email, 
                             Phone = @Phone, IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = @Id";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Name", engineer.Name);
                cmd.Parameters.AddWithValue("@Code", engineer.Code);
                cmd.Parameters.AddWithValue("@Email", (object?)engineer.Email ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@Phone", (object?)engineer.Phone ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", engineer.IsActive);
                cmd.Parameters.AddWithValue("@UpdatedAt", engineer.UpdatedAt);
                cmd.Parameters.AddWithValue("@Id", engineer.Id);

                await cmd.ExecuteNonQueryAsync();
                return engineer;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> EngineerExistsAsync(Guid engineerId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT 1 FROM Engineers WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", engineerId);
                var result = await cmd.ExecuteScalarAsync();
                return result != null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> EngineerCodeExistsAsync(string code)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT 1 FROM Engineers WHERE Code = @Code";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Code", code);
                var result = await cmd.ExecuteScalarAsync();
                return result != null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Engineer>> GetActiveEngineersAsync()
        {
            var engineers = new List<Engineer>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Code, Email, Phone, IsActive, CreatedAt, UpdatedAt FROM Engineers WHERE IsActive = true ORDER BY Name";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    engineers.Add(new Engineer
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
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
            return engineers;
        }

        public async Task<List<Contract>> GetEngineerContractsAsync(Guid engineerId)
        {
            var contracts = new List<Contract>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT c.Id, c.ContractNumber, c.SiteId, c.ResponsibleEngineerId, c.StartDate, 
                             c.EndDate, c.DurationYears, c.Status, c.ContractValue, c.Currency, c.CreatedAt, c.UpdatedAt
                             FROM Contracts c WHERE c.ResponsibleEngineerId = @EngineerId ORDER BY c.StartDate DESC";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@EngineerId", engineerId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    contracts.Add(new Contract
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        ContractNumber = reader.IsDBNull(reader.GetOrdinal("ContractNumber")) ? null : reader.GetString(reader.GetOrdinal("ContractNumber")),
                        SiteId = reader.GetGuid(reader.GetOrdinal("SiteId")),
                        ResponsibleEngineerId = reader.GetGuid(reader.GetOrdinal("ResponsibleEngineerId")),
                        StartDate = reader.GetDateTime(reader.GetOrdinal("StartDate")),
                        EndDate = reader.GetDateTime(reader.GetOrdinal("EndDate")),
                        DurationYears = reader.GetInt32(reader.GetOrdinal("DurationYears")),
                        Status = reader.GetString(reader.GetOrdinal("Status")),
                        ContractValue = reader.IsDBNull(reader.GetOrdinal("ContractValue")) ? null : reader.GetDecimal(reader.GetOrdinal("ContractValue")),
                        Currency = reader.GetString(reader.GetOrdinal("Currency")),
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
            return contracts;
        }

       }
}
