using Npgsql;
using SOS_main.Models.IDAO;
using System.Data;
using SOS_main.Models.Domaine;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class ContractServiceImpl : IContractDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public ContractServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task<List<Contract>> GetAllContractsAsync()
        {
            var contracts = new List<Contract>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT c.Id, c.ContractNumber, c.SiteId, s.sitename AS SiteName, s.ClientName, s.Location,
       c.ResponsibleEngineerId, e.Name AS EngineerName,
       c.StartDate, c.EndDate, c.DurationYears, c.Status, c.ContractValue, c.Currency,
       c.CreatedAt, c.UpdatedAt
FROM Contracts c
LEFT JOIN Sites s ON s.Id = c.SiteId
LEFT JOIN Engineers e ON e.Id = c.ResponsibleEngineerId
ORDER BY c.StartDate DESC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var contract = MapReaderToContract(reader);
                    contracts.Add(contract);
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return contracts;
        }

        public async Task<Contract?> GetContractByIdAsync(Guid contractId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT c.Id, c.ContractNumber, c.SiteId, s.sitename AS SiteName, s.ClientName, s.Location,
       c.ResponsibleEngineerId, e.Name AS EngineerName,
       c.StartDate, c.EndDate, c.DurationYears, c.Status, c.ContractValue, c.Currency,
       c.CreatedAt, c.UpdatedAt
FROM Contracts c
LEFT JOIN Sites s ON s.Id = c.SiteId
LEFT JOIN Engineers e ON e.Id = c.ResponsibleEngineerId
WHERE c.Id = @Id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", contractId);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapReaderToContract(reader);
                }

                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<Contract> AddContractAsync(Contract contract)
        {
            try
            {
                await _connectionDb.OpenAsync();

                // Validate that the site exists
                if (!await SiteExistsInternalAsync(contract.SiteId))
                {
                    throw new ArgumentException($"Site with ID {contract.SiteId} does not exist.");
                }

                // Validate engineer if provided
                if (contract.ResponsibleEngineerId.HasValue && !await EngineerExistsAsync(contract.ResponsibleEngineerId.Value))
                {
                    throw new ArgumentException($"Engineer with ID {contract.ResponsibleEngineerId} does not exist.");
                }

                contract.Id = Guid.NewGuid();
                contract.CreatedAt = DateTime.UtcNow;
                contract.UpdatedAt = DateTime.UtcNow;

                // Generate contract number if not provided
                if (string.IsNullOrEmpty(contract.ContractNumber))
                {
                    contract.ContractNumber = await GenerateContractNumberInternalAsync();
                }

                var query = @"INSERT INTO Contracts (Id, ContractNumber, SiteId, ResponsibleEngineerId, StartDate, EndDate, 
                             DurationYears, Status, ContractValue, Currency, CreatedAt, UpdatedAt) 
                             VALUES (@Id, @ContractNumber, @SiteId, @ResponsibleEngineerId, @StartDate, @EndDate, 
                             @DurationYears, @Status, @ContractValue, @Currency, @CreatedAt, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                AddContractParameters(cmd, contract);

                await cmd.ExecuteNonQueryAsync();
                return contract;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<Contract> AddContractWithSiteAsync(Contract contract, Site site)
        {
            NpgsqlTransaction? transaction = null;
            try
            {
                await _connectionDb.OpenAsync();
                transaction = await _connectionDb.BeginTransactionAsync();

                try
                {
                    // Validate engineer if provided
                    if (contract.ResponsibleEngineerId.HasValue && !await EngineerExistsAsync(contract.ResponsibleEngineerId.Value))
                    {
                        throw new ArgumentException($"Engineer with ID {contract.ResponsibleEngineerId} does not exist.");
                    }

                    // First, create the site if it doesn't exist
                    if (site.Id == Guid.Empty)
                    {
                        site.Id = Guid.NewGuid();
                    }

                    site.CreatedAt = DateTime.UtcNow;
                    site.UpdatedAt = DateTime.UtcNow;

                    // Check if site already exists
                    var siteExists = await SiteExistsInternalAsync(site.Id);
                    if (!siteExists)
                    {
                        var siteQuery = @"INSERT INTO Sites (Id, SiteName, ClientName, Location, CreatedAt, UpdatedAt) 
                                 VALUES (@Id, @SiteName, @ClientName, @Location, @CreatedAt, @UpdatedAt);";

                        using var siteCmd = new NpgsqlCommand(siteQuery, _connectionDb, transaction);
                        siteCmd.Parameters.AddWithValue("@Id", site.Id);
                        siteCmd.Parameters.AddWithValue("@SiteName", site.SiteName);
                        siteCmd.Parameters.AddWithValue("@ClientName", site.ClientName);
                        siteCmd.Parameters.AddWithValue("@Location", site.Location);
                        siteCmd.Parameters.AddWithValue("@CreatedAt", site.CreatedAt);
                        siteCmd.Parameters.AddWithValue("@UpdatedAt", site.UpdatedAt);

                        await siteCmd.ExecuteNonQueryAsync();
                    }

                    // Now create the contract
                    contract.Id = Guid.NewGuid();
                    contract.SiteId = site.Id;
                    contract.CreatedAt = DateTime.UtcNow;
                    contract.UpdatedAt = DateTime.UtcNow;

                    // Generate contract number if not provided
                    if (string.IsNullOrEmpty(contract.ContractNumber))
                    {
                        contract.ContractNumber = await GenerateContractNumberInternalAsync();
                    }

                    var contractQuery = @"INSERT INTO Contracts (Id, ContractNumber, SiteId, ResponsibleEngineerId, StartDate, EndDate, 
                                 DurationYears, Status, ContractValue, Currency, CreatedAt, UpdatedAt) 
                                 VALUES (@Id, @ContractNumber, @SiteId, @ResponsibleEngineerId, @StartDate, @EndDate, 
                                 @DurationYears, @Status, @ContractValue, @Currency, @CreatedAt, @UpdatedAt);";

                    using var contractCmd = new NpgsqlCommand(contractQuery, _connectionDb, transaction);
                    AddContractParameters(contractCmd, contract);

                    await contractCmd.ExecuteNonQueryAsync();

                    // Set the site navigation property
                    contract.Site = site;

                    await transaction.CommitAsync();
                    return contract;
                }
                catch (Exception)
                {
                    // Only rollback if transaction is still active
                    if (transaction != null && transaction.Connection != null)
                    {
                        try
                        {
                            await transaction.RollbackAsync();
                        }
                        catch (ObjectDisposedException)
                        {
                            // Transaction was already disposed, ignore this error
                        }
                        catch (InvalidOperationException)
                        {
                            // Transaction was already completed, ignore this error
                        }
                    }
                    throw;
                }
                finally
                {
                    // Dispose transaction if it exists and hasn't been disposed
                    if (transaction != null)
                    {
                        try
                        {
                            await transaction.DisposeAsync();
                        }
                        catch (ObjectDisposedException)
                        {
                            // Already disposed, ignore
                        }
                    }
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }
        public async Task<Contract> UpdateContractAsync(Contract contract)
        {
            try
            {
                await _connectionDb.OpenAsync();

                // Validate that the site exists
                if (!await SiteExistsInternalAsync(contract.SiteId))
                {
                    throw new ArgumentException($"Site with ID {contract.SiteId} does not exist.");
                }

                // Validate engineer if provided
                if (contract.ResponsibleEngineerId.HasValue && !await EngineerExistsAsync(contract.ResponsibleEngineerId.Value))
                {
                    throw new ArgumentException($"Engineer with ID {contract.ResponsibleEngineerId} does not exist.");
                }

                contract.UpdatedAt = DateTime.UtcNow;

                var query = @"UPDATE Contracts SET 
                             ContractNumber = @ContractNumber, 
                             SiteId = @SiteId, 
                             ResponsibleEngineerId = @ResponsibleEngineerId, 
                             StartDate = @StartDate, 
                             EndDate = @EndDate, 
                             DurationYears = @DurationYears, 
                             Status = @Status, 
                             ContractValue = @ContractValue, 
                             Currency = @Currency, 
                             UpdatedAt = @UpdatedAt
                             WHERE Id = @Id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                AddContractParameters(cmd, contract);

                var rowsAffected = await cmd.ExecuteNonQueryAsync();
                if (rowsAffected == 0)
                {
                    throw new InvalidOperationException($"Contract with ID {contract.Id} not found.");
                }

                return contract;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteContractAsync(Guid contractId)
        {
            try
            {
                await _connectionDb.OpenAsync();

                using var transaction = await _connectionDb.BeginTransactionAsync();

                try
                {
                    // Delete related maintenance records first
                    var deleteMaintenanceQuery = "DELETE FROM Maintenances WHERE ContractId = @ContractId;";
                    using var maintenanceCmd = new NpgsqlCommand(deleteMaintenanceQuery, _connectionDb, transaction);
                    maintenanceCmd.Parameters.AddWithValue("@ContractId", contractId);
                    await maintenanceCmd.ExecuteNonQueryAsync();

                    // Delete contract equipment relationships
                    var deleteEquipmentQuery = "DELETE FROM ContractEquipments WHERE ContractId = @ContractId;";
                    using var equipmentCmd = new NpgsqlCommand(deleteEquipmentQuery, _connectionDb, transaction);
                    equipmentCmd.Parameters.AddWithValue("@ContractId", contractId);
                    await equipmentCmd.ExecuteNonQueryAsync();

                    // Delete the contract
                    var deleteContractQuery = "DELETE FROM Contracts WHERE Id = @Id;";
                    using var contractCmd = new NpgsqlCommand(deleteContractQuery, _connectionDb, transaction);
                    contractCmd.Parameters.AddWithValue("@Id", contractId);
                    var rowsAffected = await contractCmd.ExecuteNonQueryAsync();

                    await transaction.CommitAsync();
                    return rowsAffected > 0;
                }
                catch
                {
                    await transaction.RollbackAsync();
                    throw;
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> ContractExistsAsync(Guid contractId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(1) FROM Contracts WHERE Id = @Id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", contractId);

                var count = (long?)await cmd.ExecuteScalarAsync();
                return count > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }


        public async Task<bool> SiteExistsAsync(Guid siteId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                return await SiteExistsInternalAsync(siteId);
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        // Internal helper method to avoid opening connection multiple times
        private async Task<bool> SiteExistsInternalAsync(Guid siteId)
        {
            var query = "SELECT COUNT(1) FROM Sites WHERE Id = @Id;";
            using var cmd = new NpgsqlCommand(query, _connectionDb);
            cmd.Parameters.AddWithValue("@Id", siteId);

            var count = (long?)await cmd.ExecuteScalarAsync();
            return count > 0;
        }

        private async Task<bool> EngineerExistsAsync(Guid engineerId)
        {
            var query = "SELECT COUNT(1) FROM Engineers WHERE Id = @Id;";
            using var cmd = new NpgsqlCommand(query, _connectionDb);
            cmd.Parameters.AddWithValue("@Id", engineerId);

            var count = (long?)await cmd.ExecuteScalarAsync();
            return count > 0;
        }

        public async Task<List<Contract>> GetContractsBySiteAsync(Guid siteId)
        {
            var contracts = new List<Contract>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT c.Id, c.ContractNumber, c.SiteId, s.sitename AS SiteName, s.ClientName, s.Location,
       c.ResponsibleEngineerId, e.Name AS EngineerName,
       c.StartDate, c.EndDate, c.DurationYears, c.Status, c.ContractValue, c.Currency,
       c.CreatedAt, c.UpdatedAt
FROM Contracts c
LEFT JOIN Sites s ON s.Id = c.SiteId
LEFT JOIN Engineers e ON e.Id = c.ResponsibleEngineerId
WHERE c.SiteId = @SiteId
ORDER BY c.StartDate DESC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@SiteId", siteId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    contracts.Add(MapReaderToContract(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return contracts;
        }

        public async Task<List<Contract>> GetContractsByEngineerAsync(Guid engineerId)
        {
            var contracts = new List<Contract>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT c.Id, c.ContractNumber, c.SiteId, s.sitename AS SiteName, s.ClientName, s.Location,
       c.ResponsibleEngineerId, e.Name AS EngineerName,
       c.StartDate, c.EndDate, c.DurationYears, c.Status, c.ContractValue, c.Currency,
       c.CreatedAt, c.UpdatedAt
FROM Contracts c
LEFT JOIN Sites s ON s.Id = c.SiteId
LEFT JOIN Engineers e ON e.Id = c.ResponsibleEngineerId
WHERE c.ResponsibleEngineerId = @EngineerId
ORDER BY c.StartDate DESC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@EngineerId", engineerId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    contracts.Add(MapReaderToContract(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return contracts;
        }

        public async Task<List<Contract>> GetActiveContractsAsync()
        {
            return await GetContractsByStatusAsync("Active");
        }

        public async Task<List<Contract>> GetExpiredContractsAsync()
        {
            var contracts = new List<Contract>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT c.Id, c.ContractNumber, c.SiteId, s.sitename AS SiteName, s.ClientName, s.Location,
       c.ResponsibleEngineerId, e.Name AS EngineerName,
       c.StartDate, c.EndDate, c.DurationYears, c.Status, c.ContractValue, c.Currency,
       c.CreatedAt, c.UpdatedAt
FROM Contracts c
LEFT JOIN Sites s ON s.Id = c.SiteId
LEFT JOIN Engineers e ON e.Id = c.ResponsibleEngineerId
WHERE c.EndDate < @CurrentDate
ORDER BY c.EndDate DESC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@CurrentDate", DateTime.UtcNow);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    contracts.Add(MapReaderToContract(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return contracts;
        }

        public async Task<List<Contract>> GetContractsNearingExpiryAsync(int days = 30)
        {
            var contracts = new List<Contract>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT c.Id, c.ContractNumber, c.SiteId, s.sitename AS SiteName, s.ClientName, s.Location,
       c.ResponsibleEngineerId, e.Name AS EngineerName,
       c.StartDate, c.EndDate, c.DurationYears, c.Status, c.ContractValue, c.Currency,
       c.CreatedAt, c.UpdatedAt
FROM Contracts c
LEFT JOIN Sites s ON s.Id = c.SiteId
LEFT JOIN Engineers e ON e.Id = c.ResponsibleEngineerId
WHERE c.EndDate BETWEEN @CurrentDate AND @ExpiryDate
ORDER BY c.EndDate ASC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@CurrentDate", DateTime.UtcNow);
                cmd.Parameters.AddWithValue("@ExpiryDate", DateTime.UtcNow.AddDays(days));
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    contracts.Add(MapReaderToContract(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return contracts;
        }

        public async Task<List<Contract>> GetContractsByStatusAsync(string status)
        {
            var contracts = new List<Contract>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT c.Id, c.ContractNumber, c.SiteId, s.sitename AS SiteName, s.ClientName, s.Location,
       c.ResponsibleEngineerId, e.Name AS EngineerName,
       c.StartDate, c.EndDate, c.DurationYears, c.Status, c.ContractValue, c.Currency,
       c.CreatedAt, c.UpdatedAt
FROM Contracts c
LEFT JOIN Sites s ON s.Id = c.SiteId
LEFT JOIN Engineers e ON e.Id = c.ResponsibleEngineerId
WHERE c.Status = @Status
ORDER BY c.StartDate DESC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Status", status);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    contracts.Add(MapReaderToContract(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return contracts;
        }

        public async Task<List<Contract>> GetContractsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var contracts = new List<Contract>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT c.Id, c.ContractNumber, c.SiteId, s.sitename AS SiteName, s.ClientName, s.Location,
       c.ResponsibleEngineerId, e.Name AS EngineerName,
       c.StartDate, c.EndDate, c.DurationYears, c.Status, c.ContractValue, c.Currency,
       c.CreatedAt, c.UpdatedAt
FROM Contracts c
LEFT JOIN Sites s ON s.Id = c.SiteId
LEFT JOIN Engineers e ON e.Id = c.ResponsibleEngineerId
WHERE c.StartDate >= @StartDate AND c.StartDate <= @EndDate
ORDER BY c.StartDate DESC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@StartDate", startDate);
                cmd.Parameters.AddWithValue("@EndDate", endDate);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    contracts.Add(MapReaderToContract(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return contracts;
        }

        public async Task<string> GenerateContractNumberAsync()
        {
            try
            {
                await _connectionDb.OpenAsync();
                return await GenerateContractNumberInternalAsync();
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        private async Task<string> GenerateContractNumberInternalAsync()
        {
            var query = "SELECT COUNT(*) FROM Contracts WHERE EXTRACT(YEAR FROM CreatedAt) = @Year;";
            using var cmd = new NpgsqlCommand(query, _connectionDb);
            cmd.Parameters.AddWithValue("@Year", DateTime.UtcNow.Year);

            var count = Convert.ToInt32(await cmd.ExecuteScalarAsync());
            return $"CON-{DateTime.UtcNow.Year}-{(count + 1):D4}";
        }

        // Contract Equipment methods
        public async Task<bool> AddEquipmentToContractAsync(Guid contractId, Guid equipmentId, string? notes = null)
        {
            try
            {
                await _connectionDb.OpenAsync();

                // Check if relationship already exists
                var checkQuery = "SELECT COUNT(1) FROM ContractEquipments WHERE ContractId = @ContractId AND EquipmentId = @EquipmentId;";
                using var checkCmd = new NpgsqlCommand(checkQuery, _connectionDb);
                checkCmd.Parameters.AddWithValue("@ContractId", contractId);
                checkCmd.Parameters.AddWithValue("@EquipmentId", equipmentId);

                var exists = Convert.ToInt32(await checkCmd.ExecuteScalarAsync()) > 0;
                if (exists) return false;

                // Get equipment model frequency
                var frequencyQuery = @"
                SELECT em.MaintenanceFrequency, em.MaintenanceFrequencyDays 
                FROM Equipment eq 
                JOIN EquipmentModels em ON eq.EquipmentModelId = em.Id 
                WHERE eq.Id = @EquipmentId;";

                using var freqCmd = new NpgsqlCommand(frequencyQuery, _connectionDb);
                freqCmd.Parameters.AddWithValue("@EquipmentId", equipmentId);

                string frequency = "Quarterly";
                int frequencyDays = 90;

                using var freqReader = await freqCmd.ExecuteReaderAsync();
                if (await freqReader.ReadAsync())
                {
                    frequency = freqReader.IsDBNull("MaintenanceFrequency") ? "Quarterly" : freqReader.GetString("MaintenanceFrequency");
                    frequencyDays = freqReader.IsDBNull("MaintenanceFrequencyDays") ? 90 : freqReader.GetInt32("MaintenanceFrequencyDays");
                }
                freqReader.Close();

                // Insert the relationship
                var insertQuery = @"INSERT INTO ContractEquipments 
                                   (ContractId, EquipmentId, MaintenanceFrequency, MaintenanceFrequencyDays, IsActive, CreatedAt, Notes) 
                                   VALUES (@ContractId, @EquipmentId, @MaintenanceFrequency, @MaintenanceFrequencyDays, @IsActive, @CreatedAt, @Notes);";

                using var insertCmd = new NpgsqlCommand(insertQuery, _connectionDb);
                insertCmd.Parameters.AddWithValue("@ContractId", contractId);
                insertCmd.Parameters.AddWithValue("@EquipmentId", equipmentId);
                insertCmd.Parameters.AddWithValue("@MaintenanceFrequency", frequency);
                insertCmd.Parameters.AddWithValue("@MaintenanceFrequencyDays", frequencyDays);
                insertCmd.Parameters.AddWithValue("@IsActive", true);
                insertCmd.Parameters.AddWithValue("@CreatedAt", DateTime.UtcNow);
                insertCmd.Parameters.AddWithValue("@Notes", (object?)notes ?? DBNull.Value);

                var rowsAffected = await insertCmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> RemoveEquipmentFromContractAsync(Guid contractId, Guid equipmentId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "DELETE FROM ContractEquipments WHERE ContractId = @ContractId AND EquipmentId = @EquipmentId;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@ContractId", contractId);
                cmd.Parameters.AddWithValue("@EquipmentId", equipmentId);

                var rowsAffected = await cmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Equipment>> GetContractEquipmentsAsync(Guid contractId)
        {
            var equipments = new List<Equipment>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT e.Id, e.SiteId, e.EquipmentModelId, e.SerialNumber, e.Location, e.Quantity, e.Status,
       e.BackupAvailable, e.EmergencyStickerUpdated, e.HasZoneChart, e.HasOMManual,
       e.InstallationDate, e.LastMaintenanceDate, e.NextMaintenanceDate, e.CreatedAt, e.UpdatedAt,
       s.SiteName, s.ClientName, s.Location AS SiteLocation,
       em.ModelName, em.SystemType, em.Category, em.SubCategory, em.MaintenanceFrequency, em.MaintenanceFrequencyDays,
       b.Name,
       ce.MaintenanceFrequency AS ContractMaintenanceFrequency, 
       ce.MaintenanceFrequencyDays AS ContractMaintenanceFrequencyDays,
       ce.Notes AS ContractNotes
FROM ContractEquipments ce
JOIN Equipment e ON ce.EquipmentId = e.Id
LEFT JOIN Sites s ON e.SiteId = s.Id
LEFT JOIN EquipmentModels em ON e.EquipmentModelId = em.Id
LEFT JOIN Brands b ON em.BrandId = b.Id
WHERE ce.ContractId = @ContractId AND ce.IsActive = true
ORDER BY e.Location, em.ModelName;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@ContractId", contractId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var equipment = new Equipment
                    {
                        Id = reader.GetGuid("Id"),
                        EquipmentModelId = reader.GetGuid("EquipmentModelId"),
                        SerialNumber = reader.IsDBNull("SerialNumber") ? string.Empty : reader.GetString("SerialNumber"),
                        Location = reader.IsDBNull("Location") ? string.Empty : reader.GetString("Location"),
                        Quantity = reader.GetInt32("Quantity"),
                        Status = reader.IsDBNull("Status") ? "Active" : reader.GetString("Status"),
                        BackupAvailable = reader.GetBoolean("BackupAvailable"),
                        EmergencyStickerUpdated = reader.GetBoolean("EmergencyStickerUpdated"),
                        HasZoneChart = reader.GetBoolean("HasZoneChart"),
                        HasOMManual = reader.GetBoolean("HasOMManual"),
                        InstallationDate = reader.IsDBNull("InstallationDate") ? null : reader.GetDateTime("InstallationDate"),
                        LastMaintenanceDate = reader.IsDBNull("LastMaintenanceDate") ? null : reader.GetDateTime("LastMaintenanceDate"),
                        NextMaintenanceDate = reader.IsDBNull("NextMaintenanceDate") ? null : reader.GetDateTime("NextMaintenanceDate"),
                        CreatedAt = reader.GetDateTime("CreatedAt"),
                        UpdatedAt = reader.GetDateTime("UpdatedAt"),
                        EquipmentModel = new EquipmentModel
                        {
                            Id = reader.GetGuid("EquipmentModelId"),
                            ModelName = reader.IsDBNull("ModelName") ? string.Empty : reader.GetString("ModelName"),
                            SystemType = reader.IsDBNull("SystemType") ? string.Empty : reader.GetString("SystemType"),
                            Category = reader.IsDBNull("Category") ? string.Empty : reader.GetString("Category"),
                            SubCategory = reader.IsDBNull("SubCategory") ? string.Empty : reader.GetString("SubCategory"),
                            MaintenanceFrequency = reader.IsDBNull("MaintenanceFrequency") ? "Quarterly" : reader.GetString("MaintenanceFrequency"),
                            MaintenanceFrequencyDays = reader.IsDBNull("MaintenanceFrequencyDays") ? 90 : reader.GetInt32("MaintenanceFrequencyDays")
                        }
                    };

                    equipments.Add(equipment);
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return equipments;
        }

        public async Task<bool> UpdateContractEquipmentFrequencyAsync(Guid contractId, Guid equipmentId, string frequency, int frequencyDays)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"UPDATE ContractEquipments 
                             SET MaintenanceFrequency = @MaintenanceFrequency, 
                                 MaintenanceFrequencyDays = @MaintenanceFrequencyDays 
                             WHERE ContractId = @ContractId AND EquipmentId = @EquipmentId;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@ContractId", contractId);
                cmd.Parameters.AddWithValue("@EquipmentId", equipmentId);
                cmd.Parameters.AddWithValue("@MaintenanceFrequency", frequency);
                cmd.Parameters.AddWithValue("@MaintenanceFrequencyDays", frequencyDays);

                var rowsAffected = await cmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        // Helper methods
        private Contract MapReaderToContract(NpgsqlDataReader reader)
        {
            return new Contract
            {
                Id = reader.GetGuid("Id"),
                ContractNumber = reader.IsDBNull("ContractNumber") ? null : reader.GetString("ContractNumber"),
                SiteId = reader.GetGuid("SiteId"),
                Site = new Site
                {
                    Id = reader.GetGuid("SiteId"),
                    SiteName = reader.IsDBNull("SiteName") ? string.Empty : reader.GetString("SiteName"),
                    ClientName = reader.IsDBNull("ClientName") ? string.Empty : reader.GetString("ClientName"),
                    Location = reader.IsDBNull("Location") ? string.Empty : reader.GetString("Location")
                },
                ResponsibleEngineerId = reader.IsDBNull("ResponsibleEngineerId") ? null : reader.GetGuid("ResponsibleEngineerId"),
                ResponsibleEngineer = reader.IsDBNull("ResponsibleEngineerId") ? null : new Engineer
                {
                    Id = reader.GetGuid("ResponsibleEngineerId"),
                    Name = reader.IsDBNull("EngineerName") ? string.Empty : reader.GetString("EngineerName")
                },
                StartDate = reader.GetDateTime("StartDate"),
                EndDate = reader.GetDateTime("EndDate"),
                DurationYears = reader.GetInt32("DurationYears"),
                Status = reader.IsDBNull("Status") ? "Active" : reader.GetString("Status"),
                ContractValue = reader.IsDBNull("ContractValue") ? null : reader.GetDecimal("ContractValue"),
                Currency = reader.IsDBNull("Currency") ? "QAR" : reader.GetString("Currency"),
                CreatedAt = reader.GetDateTime("CreatedAt"),
                UpdatedAt = reader.GetDateTime("UpdatedAt")
            };
        }

        private void AddContractParameters(NpgsqlCommand cmd, Contract contract)
        {
            cmd.Parameters.AddWithValue("@Id", contract.Id);
            cmd.Parameters.AddWithValue("@ContractNumber", (object?)contract.ContractNumber ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@SiteId", contract.SiteId);
            cmd.Parameters.AddWithValue("@ResponsibleEngineerId", (object?)contract.ResponsibleEngineerId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@StartDate", contract.StartDate);
            cmd.Parameters.AddWithValue("@EndDate", contract.EndDate);
            cmd.Parameters.AddWithValue("@DurationYears", contract.DurationYears);
            cmd.Parameters.AddWithValue("@Status", contract.Status);
            cmd.Parameters.AddWithValue("@ContractValue", (object?)contract.ContractValue ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@Currency", contract.Currency);
            cmd.Parameters.AddWithValue("@CreatedAt", contract.CreatedAt);
            cmd.Parameters.AddWithValue("@UpdatedAt", contract.UpdatedAt);
        }
    }
}