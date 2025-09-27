using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SOS_main.Infrastructure;
using Npgsql;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class ClientServiceImpl : IClientDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public ClientServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task<Client?> GetClientByIdAsync(Guid clientId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                             FROM clients WHERE Id = @ClientId";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@ClientId", clientId);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapClientFromReader(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<Client?> GetClientByCodeAsync(string code)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                             FROM clients WHERE Code = @Code";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Code", code);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapClientFromReader(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<Client?> GetClientByEmailAsync(string email)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                             FROM clients WHERE Email = @Email";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Email", email);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapClientFromReader(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<List<Client>> GetAllClientsAsync()
        {
            var clients = new List<Client>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                             FROM clients ORDER BY Name";

                using var command = new NpgsqlCommand(query, _connectionDb);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    clients.Add(MapClientFromReader(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
            return clients;
        }

        public async Task<List<Client>> GetActiveClientsAsync()
        {
            var clients = new List<Client>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                             FROM clients WHERE IsActive = true ORDER BY Name";

                using var command = new NpgsqlCommand(query, _connectionDb);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    clients.Add(MapClientFromReader(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
            return clients;
        }

        public async Task<bool> AddClientAsync(Client client)
        {
            try
            {
                await _connectionDb.OpenAsync();

                var query = @"INSERT INTO clients (Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt) 
                             VALUES (@Id, @Name, @Code, @Email, @Phone, @Address, @CompanyName, @IsActive, @CreatedAt, @UpdatedAt)";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Id", client.Id);
                command.Parameters.AddWithValue("@Name", client.Name);
                command.Parameters.AddWithValue("@Code", client.Code);
                command.Parameters.AddWithValue("@Email", client.Email ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Phone", client.Phone ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Address", client.Address ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CompanyName", client.CompanyName ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", client.IsActive);
                command.Parameters.AddWithValue("@CreatedAt", client.CreatedAt);
                command.Parameters.AddWithValue("@UpdatedAt", client.UpdatedAt);

                await command.ExecuteNonQueryAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error adding client: {ex.Message}");
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<bool> UpdateClientAsync(Client client)
        {
            try
            {
                await _connectionDb.OpenAsync();

                var query = @"UPDATE clients 
                             SET Name = @Name, Code = @Code, Email = @Email, Phone = @Phone, 
                                 Address = @Address, CompanyName = @CompanyName, IsActive = @IsActive, 
                                 UpdatedAt = @UpdatedAt 
                             WHERE Id = @Id";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Id", client.Id);
                command.Parameters.AddWithValue("@Name", client.Name);
                command.Parameters.AddWithValue("@Code", client.Code);
                command.Parameters.AddWithValue("@Email", client.Email ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Phone", client.Phone ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Address", client.Address ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@CompanyName", client.CompanyName ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@IsActive", client.IsActive);
                command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating client: {ex.Message}");
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<bool> DeleteClientAsync(Guid clientId)
        {
            try
            {
                await _connectionDb.OpenAsync();

                var query = "DELETE FROM clients WHERE Id = @ClientId";
                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@ClientId", clientId);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting client: {ex.Message}");
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<bool> SoftDeleteClientAsync(Guid clientId)
        {
            try
            {
                await _connectionDb.OpenAsync();

                var query = "UPDATE clients SET IsActive = false, UpdatedAt = @UpdatedAt WHERE Id = @ClientId";
                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@ClientId", clientId);
                command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error soft deleting client: {ex.Message}");
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<List<Client>> SearchClientsByNameAsync(string name)
        {
            var clients = new List<Client>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                             FROM clients WHERE LOWER(Name) LIKE LOWER(@Name) ORDER BY Name";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Name", $"%{name}%");

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    clients.Add(MapClientFromReader(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
            return clients;
        }

        public async Task<List<Client>> SearchClientsByCompanyAsync(string companyName)
        {
            var clients = new List<Client>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                             FROM clients WHERE LOWER(CompanyName) LIKE LOWER(@CompanyName) ORDER BY CompanyName";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@CompanyName", $"%{companyName}%");

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    clients.Add(MapClientFromReader(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
            return clients;
        }

        public async Task<List<Client>> GetClientsByStatusAsync(bool isActive)
        {
            var clients = new List<Client>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                             FROM clients WHERE IsActive = @IsActive ORDER BY Name";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@IsActive", isActive);

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    clients.Add(MapClientFromReader(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
            return clients;
        }

        public async Task<(List<Client> clients, int totalCount)> GetClientsPagedAsync(
            int pageNumber, int pageSize, string? searchTerm = null, bool? isActive = null)
        {
            var clients = new List<Client>();
            int totalCount = 0;

            try
            {
                await _connectionDb.OpenAsync();

                // Build WHERE clause
                var whereConditions = new List<string>();
                if (!string.IsNullOrEmpty(searchTerm))
                {
                    whereConditions.Add("(LOWER(Name) LIKE LOWER(@SearchTerm) OR LOWER(CompanyName) LIKE LOWER(@SearchTerm) OR LOWER(Email) LIKE LOWER(@SearchTerm))");
                }
                if (isActive.HasValue)
                {
                    whereConditions.Add("IsActive = @IsActive");
                }

                var whereClause = whereConditions.Count > 0 ? "WHERE " + string.Join(" AND ", whereConditions) : "";

                // Get total count
                var countQuery = $"SELECT COUNT(*) FROM clients {whereClause}";
                using var countCommand = new NpgsqlCommand(countQuery, _connectionDb);

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    countCommand.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");
                }
                if (isActive.HasValue)
                {
                    countCommand.Parameters.AddWithValue("@IsActive", isActive.Value);
                }

                totalCount = Convert.ToInt32(await countCommand.ExecuteScalarAsync());

                // Get paged data
                var dataQuery = $@"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                                  FROM clients {whereClause} 
                                  ORDER BY Name 
                                  LIMIT @PageSize OFFSET @Offset";

                using var dataCommand = new NpgsqlCommand(dataQuery, _connectionDb);

                if (!string.IsNullOrEmpty(searchTerm))
                {
                    dataCommand.Parameters.AddWithValue("@SearchTerm", $"%{searchTerm}%");
                }
                if (isActive.HasValue)
                {
                    dataCommand.Parameters.AddWithValue("@IsActive", isActive.Value);
                }

                dataCommand.Parameters.AddWithValue("@PageSize", pageSize);
                dataCommand.Parameters.AddWithValue("@Offset", (pageNumber - 1) * pageSize);

                using var reader = await dataCommand.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    clients.Add(MapClientFromReader(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }

            return (clients, totalCount);
        }

        public async Task<bool> ClientExistsByIdAsync(Guid clientId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(*) FROM clients WHERE Id = @ClientId";
                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@ClientId", clientId);

                var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                return count > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<bool> ClientExistsByCodeAsync(string code)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(*) FROM clients WHERE Code = @Code";
                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Code", code);

                var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                return count > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<bool> ClientExistsByEmailAsync(string email)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(*) FROM clients WHERE Email = @Email";
                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Email", email);

                var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                return count > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<bool> IsClientCodeUniqueAsync(string code, Guid? excludeClientId = null)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = excludeClientId.HasValue
                    ? "SELECT COUNT(*) FROM clients WHERE Code = @Code AND Id != @ExcludeId"
                    : "SELECT COUNT(*) FROM clients WHERE Code = @Code";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Code", code);

                if (excludeClientId.HasValue)
                {
                    command.Parameters.AddWithValue("@ExcludeId", excludeClientId.Value);
                }

                var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                return count == 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<bool> IsClientEmailUniqueAsync(string email, Guid? excludeClientId = null)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = excludeClientId.HasValue
                    ? "SELECT COUNT(*) FROM clients WHERE Email = @Email AND Id != @ExcludeId"
                    : "SELECT COUNT(*) FROM clients WHERE Email = @Email";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Email", email);

                if (excludeClientId.HasValue)
                {
                    command.Parameters.AddWithValue("@ExcludeId", excludeClientId.Value);
                }

                var count = Convert.ToInt32(await command.ExecuteScalarAsync());
                return count == 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<int> GetActiveClientsCountAsync()
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(*) FROM clients WHERE IsActive = true";
                using var command = new NpgsqlCommand(query, _connectionDb);

                return Convert.ToInt32(await command.ExecuteScalarAsync());
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<int> GetTotalClientsCountAsync()
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(*) FROM clients";
                using var command = new NpgsqlCommand(query, _connectionDb);

                return Convert.ToInt32(await command.ExecuteScalarAsync());
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<List<Client>> GetRecentlyCreatedClientsAsync(int count = 10)
        {
            var clients = new List<Client>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                             FROM clients 
                             ORDER BY CreatedAt DESC 
                             LIMIT @Count";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Count", count);

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    clients.Add(MapClientFromReader(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
            return clients;
        }

        public async Task<List<Client>> GetClientsCreatedBetweenAsync(DateTime startDate, DateTime endDate)
        {
            var clients = new List<Client>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, Name, Code, Email, Phone, Address, CompanyName, IsActive, CreatedAt, UpdatedAt 
                             FROM clients 
                             WHERE CreatedAt >= @StartDate AND CreatedAt <= @EndDate 
                             ORDER BY CreatedAt DESC";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@StartDate", startDate);
                command.Parameters.AddWithValue("@EndDate", endDate);

                using var reader = await command.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    clients.Add(MapClientFromReader(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
            return clients;
        }

        public async Task<bool> BulkUpdateClientStatusAsync(List<Guid> clientIds, bool isActive)
        {
            try
            {
                await _connectionDb.OpenAsync();
                using var transaction = await _connectionDb.BeginTransactionAsync();

                var query = "UPDATE clients SET IsActive = @IsActive, UpdatedAt = @UpdatedAt WHERE Id = ANY(@ClientIds)";
                using var command = new NpgsqlCommand(query, _connectionDb, transaction);
                command.Parameters.AddWithValue("@IsActive", isActive);
                command.Parameters.AddWithValue("@UpdatedAt", DateTime.UtcNow);
                command.Parameters.AddWithValue("@ClientIds", clientIds.ToArray());

                var rowsAffected = await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error bulk updating client status: {ex.Message}");
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<bool> BulkDeleteClientsAsync(List<Guid> clientIds)
        {
            try
            {
                await _connectionDb.OpenAsync();
                using var transaction = await _connectionDb.BeginTransactionAsync();

                var query = "DELETE FROM clients WHERE Id = ANY(@ClientIds)";
                using var command = new NpgsqlCommand(query, _connectionDb, transaction);
                command.Parameters.AddWithValue("@ClientIds", clientIds.ToArray());

                var rowsAffected = await command.ExecuteNonQueryAsync();
                await transaction.CommitAsync();

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error bulk deleting clients: {ex.Message}");
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        // Helper method to map client from database reader
        private Client MapClientFromReader(NpgsqlDataReader reader)
        {
            return new Client
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                Name = reader.GetString(reader.GetOrdinal("Name")),
                Code = reader.GetString(reader.GetOrdinal("Code")),
                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                CompanyName = reader.IsDBNull(reader.GetOrdinal("CompanyName")) ? null : reader.GetString(reader.GetOrdinal("CompanyName")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}