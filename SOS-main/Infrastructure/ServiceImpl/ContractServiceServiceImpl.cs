using Npgsql;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System.Data;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class ContractServiceServiceImpl : IContractServiceDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public ContractServiceServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        // ✅ Get all
        public async Task<List<ContractService>> GetAllContractServicesAsync()
        {
            var contractServices = new List<ContractService>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, ContractId, ServiceTypeId, Quantity, Notes, CreatedAt, UpdatedAt 
                              FROM ContractServices ORDER BY CreatedAt DESC";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    contractServices.Add(MapReader(reader));
                }
            }
            finally { if (_connectionDb.State == ConnectionState.Open) await _connectionDb.CloseAsync(); }

            return contractServices;
        }

        // ✅ Get by Id
        public async Task<ContractService?> GetContractServiceByIdAsync(Guid contractServiceId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, ContractId, ServiceTypeId, Quantity, Notes, CreatedAt, UpdatedAt 
                              FROM ContractServices WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", contractServiceId);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                    return MapReader(reader);

                return null;
            }
            finally { if (_connectionDb.State == ConnectionState.Open) await _connectionDb.CloseAsync(); }
        }

        // ✅ Add
        public async Task<ContractService> AddContractServiceAsync(ContractService contractService)
        {
            try
            {
                await _connectionDb.OpenAsync();
                contractService.Id = Guid.NewGuid();
                contractService.CreatedAt = DateTime.UtcNow;
                contractService.UpdatedAt = DateTime.UtcNow;

                var query = @"INSERT INTO ContractServices (Id, ContractId, ServiceTypeId, Quantity, Notes, CreatedAt, UpdatedAt) 
                              VALUES (@Id, @ContractId, @ServiceTypeId, @Quantity, @Notes, @CreatedAt, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", contractService.Id);
                cmd.Parameters.AddWithValue("@ContractId", contractService.ContractId);
                cmd.Parameters.AddWithValue("@ServiceTypeId", contractService.ServiceTypeId);
                cmd.Parameters.AddWithValue("@Quantity", contractService.Quantity);
                cmd.Parameters.AddWithValue("@Notes", (object?)contractService.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedAt", contractService.CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedAt", contractService.UpdatedAt);

                await cmd.ExecuteNonQueryAsync();
                return contractService;
            }
            finally { if (_connectionDb.State == ConnectionState.Open) await _connectionDb.CloseAsync(); }
        }

        // ✅ Update
        public async Task<ContractService> UpdateContractServiceAsync(ContractService contractService)
        {
            try
            {
                await _connectionDb.OpenAsync();
                contractService.UpdatedAt = DateTime.UtcNow;

                var query = @"UPDATE ContractServices 
                              SET ContractId = @ContractId, ServiceTypeId = @ServiceTypeId, Quantity = @Quantity, 
                                  Notes = @Notes, UpdatedAt = @UpdatedAt
                              WHERE Id = @Id";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", contractService.Id);
                cmd.Parameters.AddWithValue("@ContractId", contractService.ContractId);
                cmd.Parameters.AddWithValue("@ServiceTypeId", contractService.ServiceTypeId);
                cmd.Parameters.AddWithValue("@Quantity", contractService.Quantity);
                cmd.Parameters.AddWithValue("@Notes", (object?)contractService.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UpdatedAt", contractService.UpdatedAt);

                await cmd.ExecuteNonQueryAsync();
                return contractService;
            }
            finally { if (_connectionDb.State == ConnectionState.Open) await _connectionDb.CloseAsync(); }
        }

        // ✅ Delete one
        public async Task<bool> DeleteContractServiceAsync(Guid contractServiceId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "DELETE FROM ContractServices WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", contractServiceId);
                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            finally { if (_connectionDb.State == ConnectionState.Open) await _connectionDb.CloseAsync(); }
        }

        // ✅ Delete all for a contract
        public async Task<bool> DeleteContractServicesAsync(Guid contractId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "DELETE FROM ContractServices WHERE ContractId = @ContractId";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@ContractId", contractId);
                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            finally { if (_connectionDb.State == ConnectionState.Open) await _connectionDb.CloseAsync(); }
        }

        // ✅ Get all services for a contract
        public async Task<List<ContractService>> GetServicesByContractAsync(Guid contractId)
        {
            var contractServices = new List<ContractService>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, ContractId, ServiceTypeId, Quantity, Notes, CreatedAt, UpdatedAt 
                              FROM ContractServices WHERE ContractId = @ContractId ORDER BY CreatedAt";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@ContractId", contractId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    contractServices.Add(MapReader(reader));
                }
            }
            finally { if (_connectionDb.State == ConnectionState.Open) await _connectionDb.CloseAsync(); }

            return contractServices;
        }

        // ✅ Get all contracts by a service type
        public async Task<List<ContractService>> GetContractsByServiceTypeAsync(Guid serviceTypeId)
        {
            var contractServices = new List<ContractService>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT Id, ContractId, ServiceTypeId, Quantity, Notes, CreatedAt, UpdatedAt 
                              FROM ContractServices WHERE ServiceTypeId = @ServiceTypeId ORDER BY CreatedAt";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@ServiceTypeId", serviceTypeId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    contractServices.Add(MapReader(reader));
                }
            }
            finally { if (_connectionDb.State == ConnectionState.Open) await _connectionDb.CloseAsync(); }

            return contractServices;
        }

        // ✅ Existence check
        public async Task<bool> ContractServiceExistsAsync(Guid contractId, Guid serviceTypeId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT 1 FROM ContractServices WHERE ContractId = @ContractId AND ServiceTypeId = @ServiceTypeId";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@ContractId", contractId);
                cmd.Parameters.AddWithValue("@ServiceTypeId", serviceTypeId);
                var result = await cmd.ExecuteScalarAsync();
                return result != null;
            }
            finally { if (_connectionDb.State == ConnectionState.Open) await _connectionDb.CloseAsync(); }
        }

        // 🔧 Helper to avoid duplication
        private ContractService MapReader(NpgsqlDataReader reader)
        {
            return new ContractService
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                ContractId = reader.GetGuid(reader.GetOrdinal("ContractId")),
                ServiceTypeId = reader.GetGuid(reader.GetOrdinal("ServiceTypeId")),
                Quantity = reader.GetInt32(reader.GetOrdinal("Quantity")),
                Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
            };
        }
    }
}
