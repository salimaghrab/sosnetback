using Npgsql;
using SOS_main.Models.IDAO;
using System.Data;
using SOS_main.Models.Domaine;
using SOS_main.Models.DTOs;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class MaintenanceServiceImpl : IMaintenanceDAO
    {
        private readonly NpgsqlConnection _connectionDb;
        private readonly IContractDAO _contractDAO;
        private readonly IEquipmentDAO _equipmentDAO;

        public MaintenanceServiceImpl(IContractDAO contractDAO, IEquipmentDAO equipmentDAO)
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
            _contractDAO = contractDAO;
            _equipmentDAO = equipmentDAO;
        }

        public async Task<Maintenance> AddMaintenanceAsync(Maintenance maintenance)
        {
            try
            {
                await _connectionDb.OpenAsync();
                maintenance.Id = Guid.NewGuid();
                maintenance.CreatedAt = DateTime.UtcNow;
                maintenance.UpdatedAt = DateTime.UtcNow;

                var query = @"INSERT INTO maintenances 
                             (id, contractid, equipmentid, scheduleddate, completeddate, assignedengineerid, 
                              status, maintenancetype, period, remarks, completionnotes, createdat, updatedat) 
                             VALUES 
                             (@id, @contractid, @equipmentid, @scheduleddate, @completeddate, @assignedengineerid, 
                              @status, @maintenancetype, @period, @remarks, @completionnotes, @createdat, @updatedat);";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                AddMaintenanceParameters(cmd, maintenance);

                await cmd.ExecuteNonQueryAsync();
                return maintenance;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteMaintenanceAsync(Guid maintenanceId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "DELETE FROM maintenances WHERE id = @id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@id", maintenanceId);

                var rowsAffected = await cmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Maintenance>> GetAllMaintenancesAsync()
        {
            var maintenances = new List<Maintenance>();
            try
            {
                Console.WriteLine("=== DEBUG: Starting GetAllMaintenancesAsync ===");

                await _connectionDb.OpenAsync();
                Console.WriteLine("Database connection opened successfully");

                var query = @"
SELECT id, contractid, equipmentid, scheduleddate, completeddate, assignedengineerid,
       status, maintenancetype, period, remarks, completionnotes, createdat, updatedat
FROM maintenances
ORDER BY scheduleddate DESC;";

                Console.WriteLine($"Executing query: {query}");

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                // Debug: Print all available columns
                Console.WriteLine($"Query executed successfully. Total columns returned: {reader.FieldCount}");
                Console.WriteLine("Available columns:");
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    Console.WriteLine($"  Column {i}: '{reader.GetName(i)}' (Type: {reader.GetDataTypeName(i)})");
                }

                // Check if specific columns exist
                var columnNames = new List<string>();
                for (int i = 0; i < reader.FieldCount; i++)
                {
                    columnNames.Add(reader.GetName(i).ToLower());
                }

                Console.WriteLine("\nChecking for required columns:");
                var requiredColumns = new[] { "id", "contractid", "equipmentid", "scheduleddate", "completeddate",
                                    "assignedengineerid", "status", "maintenancetype", "period",
                                    "remarks", "completionnotes", "createdat", "updatedat" };

                foreach (var col in requiredColumns)
                {
                    bool exists = columnNames.Contains(col);
                    Console.WriteLine($"  {col}: {(exists ? "EXISTS" : "MISSING")}");
                    if (!exists)
                    {
                        Console.WriteLine($"    ERROR: Required column '{col}' not found in result set!");
                    }
                }

                int rowCount = 0;
                while (await reader.ReadAsync())
                {
                    rowCount++;
                    Console.WriteLine($"\n--- Processing row {rowCount} ---");

                    try
                    {
                        // Debug each field access
                        Console.WriteLine("Reading ID...");
                        var id = reader.GetGuid("id");
                        Console.WriteLine($"ID: {id}");

                        Console.WriteLine("Reading ContractId...");
                        var contractId = reader.GetGuid("contractid");
                        Console.WriteLine($"ContractId: {contractId}");

                        Console.WriteLine("Reading EquipmentId...");
                        var equipmentId = reader.GetGuid("equipmentid");
                        Console.WriteLine($"EquipmentId: {equipmentId}");

                        Console.WriteLine("Reading ScheduledDate...");
                        var scheduledDate = reader.GetDateTime("scheduleddate");
                        Console.WriteLine($"ScheduledDate: {scheduledDate}");

                        Console.WriteLine("Reading CompletedDate...");
                        DateTime? completedDate = reader.IsDBNull("completeddate") ? null : reader.GetDateTime("completeddate");
                        Console.WriteLine($"CompletedDate: {completedDate}");

                        Console.WriteLine("Reading AssignedEngineerId...");
                        Guid? assignedEngineerId = reader.IsDBNull("assignedengineerid") ? null : reader.GetGuid("assignedengineerid");
                        Console.WriteLine($"AssignedEngineerId: {assignedEngineerId}");

                        Console.WriteLine("Reading Status...");
                        var status = reader.IsDBNull("status") ? "Scheduled" : reader.GetString("status");
                        Console.WriteLine($"Status: {status}");

                        Console.WriteLine("Reading MaintenanceType...");
                        var maintenanceType = reader.IsDBNull("maintenancetype") ? "Preventive" : reader.GetString("maintenancetype");
                        Console.WriteLine($"MaintenanceType: {maintenanceType}");

                        Console.WriteLine("Reading Period...");
                        var period = reader.IsDBNull("period") ? null : reader.GetString("period");
                        Console.WriteLine($"Period: {period}");

                        Console.WriteLine("Reading Remarks...");
                        var remarks = reader.IsDBNull("remarks") ? null : reader.GetString("remarks");
                        Console.WriteLine($"Remarks: {remarks}");

                        Console.WriteLine("Reading CompletionNotes...");
                        var completionNotes = reader.IsDBNull("completionnotes") ? null : reader.GetString("completionnotes");
                        Console.WriteLine($"CompletionNotes: {completionNotes}");

                        Console.WriteLine("Reading CreatedAt...");
                        var createdAt = reader.GetDateTime("createdat");
                        Console.WriteLine($"CreatedAt: {createdAt}");

                        Console.WriteLine("Reading UpdatedAt...");
                        var updatedAt = reader.GetDateTime("updatedat");
                        Console.WriteLine($"UpdatedAt: {updatedAt}");

                        Console.WriteLine("Creating Maintenance object...");
                        var maintenance = new Maintenance
                        {
                            Id = id,
                            ContractId = contractId,
                            EquipmentId = equipmentId,
                            ScheduledDate = scheduledDate,
                            CompletedDate = completedDate,
                            AssignedEngineerId = assignedEngineerId,
                            Status = status,
                            MaintenanceType = maintenanceType,
                            Period = period,
                            Remarks = remarks,
                            CompletionNotes = completionNotes,
                            CreatedAt = createdAt,
                            UpdatedAt = updatedAt
                        };

                        maintenances.Add(maintenance);
                        Console.WriteLine($"Successfully added maintenance record {rowCount}");
                    }
                    catch (Exception rowEx)
                    {
                        Console.WriteLine($"ERROR processing row {rowCount}: {rowEx.Message}");
                        Console.WriteLine($"Stack trace: {rowEx.StackTrace}");

                        // Try to get more specific information about which column failed
                        for (int i = 0; i < reader.FieldCount; i++)
                        {
                            try
                            {
                                var columnName = reader.GetName(i);
                                var value = reader.IsDBNull(i) ? "NULL" : reader.GetValue(i).ToString();
                                Console.WriteLine($"  Column '{columnName}': {value}");
                            }
                            catch (Exception colEx)
                            {
                                Console.WriteLine($"  Error reading column {i}: {colEx.Message}");
                            }
                        }
                        throw; // Re-throw to see the full error
                    }
                }

                Console.WriteLine($"\nSUCCESS: Processed {rowCount} rows total");
                Console.WriteLine($"Returning {maintenances.Count} maintenance records");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"FATAL ERROR in GetAllMaintenancesAsync: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");

                // Additional database connection debugging
                Console.WriteLine($"Connection state: {_connectionDb.State}");
                Console.WriteLine($"Connection string: {_connectionDb.ConnectionString}");

                throw;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                    Console.WriteLine("Database connection closed");
                }
                Console.WriteLine("=== DEBUG: Finished GetAllMaintenancesAsync ===\n");
            }

            return maintenances;
        }
        public async Task<Maintenance?> GetMaintenanceByIdAsync(Guid maintenanceId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT m.id, m.contractid, m.equipmentid, m.scheduleddate, m.completeddate, m.assignedengineerid,
       m.status, m.maintenancetype, m.period, m.remarks, m.completionnotes, m.createdat, m.updatedat,
       c.contractnumber, c.siteid,
       e.serialnumber, e.location AS equipmentlocation,
       em.modelname, em.category,
       s.sitename, s.clientname,
       eng.name AS engineername
FROM maintenances m
LEFT JOIN contracts c ON m.contractid = c.id
LEFT JOIN equipment e ON m.equipmentid = e.id
LEFT JOIN equipmentmodels em ON e.equipmentmodelid = em.id
LEFT JOIN sites s ON c.siteid = s.id
LEFT JOIN engineers eng ON m.assignedengineerid = eng.id
WHERE m.id = @id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@id", maintenanceId);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapReaderToMaintenance(reader);
                }

                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<Maintenance> UpdateMaintenanceAsync(Maintenance maintenance)
        {
            try
            {
                await _connectionDb.OpenAsync();
                maintenance.UpdatedAt = DateTime.UtcNow;

                var query = @"UPDATE maintenances SET 
                             contractid = @contractid, 
                             equipmentid = @equipmentid, 
                             scheduleddate = @scheduleddate, 
                             completeddate = @completeddate, 
                             assignedengineerid = @assignedengineerid, 
                             status = @status, 
                             maintenancetype = @maintenancetype, 
                             period = @period, 
                             remarks = @remarks, 
                             completionnotes = @completionnotes, 
                             updatedat = @updatedat 
                             WHERE id = @id;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                AddMaintenanceParameters(cmd, maintenance);

                await cmd.ExecuteNonQueryAsync();
                return maintenance;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Maintenance>> GetMaintenancesByContractAsync(Guid contractId)
        {
            var maintenances = new List<Maintenance>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT m.id, m.contractid, m.equipmentid, m.scheduleddate, m.completeddate, m.assignedengineerid,
       m.status, m.maintenancetype, m.period, m.remarks, m.completionnotes, m.createdat, m.updatedat,
       c.contractnumber, c.siteid,
       e.serialnumber, e.location AS equipmentlocation,
       em.modelname, em.category,
       s.sitename, s.clientname,
       eng.name AS engineername
FROM maintenances m
LEFT JOIN contracts c ON m.contractid = c.id
LEFT JOIN equipment e ON m.equipmentid = e.id
LEFT JOIN equipmentmodels em ON e.equipmentmodelid = em.id
LEFT JOIN sites s ON c.siteid = s.id
LEFT JOIN engineers eng ON m.assignedengineerid = eng.id
WHERE m.contractid = @contractid
ORDER BY m.scheduleddate ASC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@contractid", contractId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    maintenances.Add(MapReaderToMaintenance(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return maintenances;
        }

        public async Task<List<Maintenance>> GetMaintenancesByEquipmentAsync(Guid equipmentId)
        {
            var maintenances = new List<Maintenance>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT m.id, m.contractid, m.equipmentid, m.scheduleddate, m.completeddate, m.assignedengineerid,
       m.status, m.maintenancetype, m.period, m.remarks, m.completionnotes, m.createdat, m.updatedat,
       c.contractnumber, c.siteid,
       e.serialnumber, e.location AS equipmentlocation,
       em.modelname, em.category,
       s.sitename, s.clientname,
       eng.name AS engineername
FROM maintenances m
LEFT JOIN contracts c ON m.contractid = c.id
LEFT JOIN equipment e ON m.equipmentid = e.id
LEFT JOIN equipmentmodels em ON e.equipmentmodelid = em.id
LEFT JOIN sites s ON c.siteid = s.id
LEFT JOIN engineers eng ON m.assignedengineerid = eng.id
WHERE m.equipmentid = @equipmentid
ORDER BY m.scheduleddate DESC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@equipmentid", equipmentId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    maintenances.Add(MapReaderToMaintenance(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return maintenances;
        }

        public async Task<List<Maintenance>> GetMaintenancesByEngineerAsync(Guid engineerId)
        {
            var maintenances = new List<Maintenance>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT m.id, m.contractid, m.equipmentid, m.scheduleddate, m.completeddate, m.assignedengineerid,
       m.status, m.maintenancetype, m.period, m.remarks, m.completionnotes, m.createdat, m.updatedat,
       c.contractnumber, c.siteid,
       e.serialnumber, e.location AS equipmentlocation,
       em.modelname, em.category,
       s.sitename, s.clientname,
       eng.name AS engineername
FROM maintenances m
LEFT JOIN contracts c ON m.contractid = c.id
LEFT JOIN equipment e ON m.equipmentid = e.id
LEFT JOIN equipmentmodels em ON e.equipmentmodelid = em.id
LEFT JOIN sites s ON c.siteid = s.id
LEFT JOIN engineers eng ON m.assignedengineerid = eng.id
WHERE m.assignedengineerid = @engineerid
ORDER BY m.scheduleddate ASC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@engineerid", engineerId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    maintenances.Add(MapReaderToMaintenance(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return maintenances;
        }

        public async Task<List<Maintenance>> GetScheduledMaintenancesAsync()
        {
            return await GetMaintenancesByStatusAsync("Scheduled");
        }

        public async Task<List<Maintenance>> GetOverdueMaintenancesAsync()
        {
            var maintenances = new List<Maintenance>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT m.id, m.contractid, m.equipmentid, m.scheduleddate, m.completeddate, m.assignedengineerid,
       m.status, m.maintenancetype, m.period, m.remarks, m.completionnotes, m.createdat, m.updatedat,
       c.contractnumber, c.siteid,
       e.serialnumber, e.location AS equipmentlocation,
       em.modelname, em.category,
       s.sitename, s.clientname,
       eng.name AS engineername
FROM maintenances m
LEFT JOIN contracts c ON m.contractid = c.id
LEFT JOIN equipment e ON m.equipmentid = e.id
LEFT JOIN equipmentmodels em ON e.equipmentmodelid = em.id
LEFT JOIN sites s ON c.siteid = s.id
LEFT JOIN engineers eng ON m.assignedengineerid = eng.id
WHERE m.completeddate IS NULL AND m.scheduleddate < @currentdate AND m.status != 'Cancelled'
ORDER BY m.scheduleddate ASC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@currentdate", DateTime.UtcNow);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    maintenances.Add(MapReaderToMaintenance(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return maintenances;
        }

        public async Task<List<Maintenance>> GetMaintenancesByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            var maintenances = new List<Maintenance>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT m.id, m.contractid, m.equipmentid, m.scheduleddate, m.completeddate, m.assignedengineerid,
       m.status, m.maintenancetype, m.period, m.remarks, m.completionnotes, m.createdat, m.updatedat,
       c.contractnumber, c.siteid,
       e.serialnumber, e.location AS equipmentlocation,
       em.modelname, em.category,
       s.sitename, s.clientname,
       eng.name AS engineername
FROM maintenances m
LEFT JOIN contracts c ON m.contractid = c.id
LEFT JOIN equipment e ON m.equipmentid = e.id
LEFT JOIN equipmentmodels em ON e.equipmentmodelid = em.id
LEFT JOIN sites s ON c.siteid = s.id
LEFT JOIN engineers eng ON m.assignedengineerid = eng.id
WHERE m.scheduleddate >= @startdate AND m.scheduleddate <= @enddate
ORDER BY m.scheduleddate ASC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@startdate", startDate);
                cmd.Parameters.AddWithValue("@enddate", endDate);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    maintenances.Add(MapReaderToMaintenance(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return maintenances;
        }

        public async Task<List<Maintenance>> GetMaintenancesByStatusAsync(string status)
        {
            var maintenances = new List<Maintenance>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
SELECT m.id, m.contractid, m.equipmentid, m.scheduleddate, m.completeddate, m.assignedengineerid,
       m.status, m.maintenancetype, m.period, m.remarks, m.completionnotes, m.createdat, m.updatedat,
       c.contractnumber, c.siteid,
       e.serialnumber, e.location AS equipmentlocation,
       em.modelname, em.category,
       s.sitename, s.clientname,
       eng.name AS engineername
FROM maintenances m
LEFT JOIN contracts c ON m.contractid = c.id
LEFT JOIN equipment e ON m.equipmentid = e.id
LEFT JOIN equipmentmodels em ON e.equipmentmodelid = em.id
LEFT JOIN sites s ON c.siteid = s.id
LEFT JOIN engineers eng ON m.assignedengineerid = eng.id
WHERE m.status = @status
ORDER BY m.scheduleddate ASC;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@status", status);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    maintenances.Add(MapReaderToMaintenance(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return maintenances;
        }

        // Maintenance generation methods (keeping the rest of the implementation)
        public async Task<List<Maintenance>> GenerateMaintenanceScheduleAsync(Contract contract, List<Equipment> equipments)
        {
            var maintenances = new List<Maintenance>();

            foreach (var equipment in equipments)
            {
                var frequency = await GetEquipmentMaintenanceFrequency(contract.Id, equipment.Id);
                var schedules = GenerateScheduleForEquipment(contract, equipment, frequency.frequencyDays, frequency.frequency);
                maintenances.AddRange(schedules);
            }

            return maintenances;
        }

        public async Task<bool> GenerateAndSaveMaintenanceScheduleAsync(Guid contractId)
        {
            try
            {
                var contract = await _contractDAO.GetContractByIdAsync(contractId);
                if (contract == null) return false;

                var equipments = await _contractDAO.GetContractEquipmentsAsync(contractId);
                if (!equipments.Any()) return false;

                var maintenances = await GenerateMaintenanceScheduleAsync(contract, equipments);

                var result = await BulkAddMaintenancesAsync(maintenances);
                return result > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error generating maintenance schedule: {ex.Message}");
                return false;
            }
        }

        public async Task<bool> RegenerateMaintenanceScheduleAsync(Guid contractId)
        {
            try
            {
                await _connectionDb.OpenAsync();

                using var transaction = await _connectionDb.BeginTransactionAsync();

                var deleteQuery = "DELETE FROM maintenances WHERE contractid = @contractid AND status = 'Scheduled';";
                using var deleteCmd = new NpgsqlCommand(deleteQuery, _connectionDb, transaction);
                deleteCmd.Parameters.AddWithValue("@contractid", contractId);
                await deleteCmd.ExecuteNonQueryAsync();

                await transaction.CommitAsync();

                return await GenerateAndSaveMaintenanceScheduleAsync(contractId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error regenerating maintenance schedule: {ex.Message}");
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<int> BulkAddMaintenancesAsync(List<Maintenance> maintenances)
        {
            if (!maintenances.Any()) return 0;

            try
            {
                await _connectionDb.OpenAsync();

                using var transaction = await _connectionDb.BeginTransactionAsync();

                var query = @"INSERT INTO maintenances 
                             (id, contractid, equipmentid, scheduleddate, completeddate, assignedengineerid, 
                              status, maintenancetype, period, remarks, completionnotes, createdat, updatedat) 
                             VALUES 
                             (@id, @contractid, @equipmentid, @scheduleddate, @completeddate, @assignedengineerid, 
                              @status, @maintenancetype, @period, @remarks, @completionnotes, @createdat, @updatedat);";

                int insertedCount = 0;
                foreach (var maintenance in maintenances)
                {
                    maintenance.Id = Guid.NewGuid();
                    maintenance.CreatedAt = DateTime.UtcNow;
                    maintenance.UpdatedAt = DateTime.UtcNow;

                    using var cmd = new NpgsqlCommand(query, _connectionDb, transaction);
                    AddMaintenanceParameters(cmd, maintenance);

                    var result = await cmd.ExecuteNonQueryAsync();
                    if (result > 0) insertedCount++;
                }

                await transaction.CommitAsync();
                return insertedCount;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error bulk adding maintenances: {ex.Message}");
                return 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        // Helper methods
        private List<Maintenance> GenerateScheduleForEquipment(Contract contract, Equipment equipment, int frequencyDays, string frequency)
        {
            var maintenances = new List<Maintenance>();
            var currentDate = contract.StartDate;
            var quarterCount = 1;
            var year = currentDate.Year;

            while (currentDate <= contract.EndDate)
            {
                var period = GeneratePeriodString(currentDate, frequency, quarterCount, year);

                var maintenance = new Maintenance
                {
                    ContractId = contract.Id,
                    EquipmentId = equipment.Id,
                    ScheduledDate = currentDate,
                    Status = "Scheduled",
                    MaintenanceType = "Preventive",
                    AssignedEngineerId = contract.ResponsibleEngineerId,
                    Period = period,
                    Remarks = $"Scheduled {frequency} maintenance for {equipment.EquipmentModel?.ModelName ?? "Equipment"}"
                };

                maintenances.Add(maintenance);

                currentDate = currentDate.AddDays(frequencyDays);

                if (frequency.Equals("Quarterly", StringComparison.OrdinalIgnoreCase))
                {
                    quarterCount++;
                    if (quarterCount > 4)
                    {
                        quarterCount = 1;
                        year++;
                    }
                }
                else if (frequency.Equals("Monthly", StringComparison.OrdinalIgnoreCase))
                {
                    if (currentDate.Year > year)
                        year = currentDate.Year;
                }
            }

            return maintenances;
        }

        private string GeneratePeriodString(DateTime date, string frequency, int quarterCount, int year)
        {
            return frequency.ToLower() switch
            {
                "monthly" => $"{date:MMMM yyyy}",
                "quarterly" => $"Q{quarterCount} {year}",
                "semiannual" => date.Month <= 6 ? $"H1 {year}" : $"H2 {year}",
                "annual" => $"{year}",
                _ => $"Q{quarterCount} {year}"
            };
        }

        private async Task<(int frequencyDays, string frequency)> GetEquipmentMaintenanceFrequency(Guid contractId, Guid equipmentId)
        {
            try
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();

                await _connectionDb.OpenAsync();

                var query = @"
                SELECT ce.maintenancefrequencydays, ce.maintenancefrequency,
                       em.maintenancefrequencydays AS modelfrequencydays, em.maintenancefrequency AS modelfrequency
                FROM contractequipments ce
                JOIN equipment e ON ce.equipmentid = e.id
                JOIN equipmentmodels em ON e.equipmentmodelid = em.id
                WHERE ce.contractid = @contractid AND ce.equipmentid = @equipmentid;";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@contractid", contractId);
                cmd.Parameters.AddWithValue("@equipmentid", equipmentId);

                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    var frequencyDays = reader.IsDBNull("maintenancefrequencydays")
                        ? reader.GetInt32("modelfrequencydays")
                        : reader.GetInt32("maintenancefrequencydays");

                    var frequency = reader.IsDBNull("maintenancefrequency")
                        ? reader.GetString("modelfrequency")
                        : reader.GetString("maintenancefrequency");

                    return (frequencyDays, frequency);
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return (90, "Quarterly");
        }

        private Maintenance MapReaderToMaintenance(NpgsqlDataReader reader)
        {
            var maintenance = new Maintenance
            {
                Id = reader.GetGuid("id"),
                ContractId = reader.GetGuid("contractid"),
                EquipmentId = reader.GetGuid("equipmentid"),
                ScheduledDate = reader.GetDateTime("scheduleddate"),
                CompletedDate = reader.IsDBNull("completeddate") ? null : reader.GetDateTime("completeddate"),
                AssignedEngineerId = reader.IsDBNull("assignedengineerid") ? null : reader.GetGuid("assignedengineerid"),
                Status = reader.IsDBNull("status") ? "Scheduled" : reader.GetString("status"),
                MaintenanceType = reader.IsDBNull("maintenancetype") ? "Preventive" : reader.GetString("maintenancetype"),
                Period = reader.IsDBNull("period") ? null : reader.GetString("period"),
                Remarks = reader.IsDBNull("remarks") ? null : reader.GetString("remarks"),
                CompletionNotes = reader.IsDBNull("completionnotes") ? null : reader.GetString("completionnotes"),
                CreatedAt = reader.GetDateTime("createdat"),
                UpdatedAt = reader.GetDateTime("updatedat")
            };

            // Set navigation properties if data is available
            if (!reader.IsDBNull("contractnumber"))
            {
                maintenance.Contract = new Contract
                {
                    Id = reader.GetGuid("contractid"),
                    ContractNumber = reader.GetString("contractnumber"),
                    SiteId = reader.GetGuid("siteid")
                };

                if (!reader.IsDBNull("sitename"))
                {
                    maintenance.Contract.Site = new Site
                    {
                        Id = reader.GetGuid("siteid"),
                        SiteName = reader.GetString("sitename"),
                        ClientName = reader.IsDBNull("clientname") ? string.Empty : reader.GetString("clientname")
                    };
                }
            }

            if (!reader.IsDBNull("serialnumber"))
            {
                maintenance.Equipment = new Equipment
                {
                    Id = reader.GetGuid("equipmentid"),
                    SerialNumber = reader.GetString("serialnumber"),
                    Location = reader.IsDBNull("equipmentlocation") ? string.Empty : reader.GetString("equipmentlocation")
                };

                if (!reader.IsDBNull("modelname"))
                {
                    maintenance.Equipment.EquipmentModel = new EquipmentModel
                    {
                        ModelName = reader.GetString("modelname"),
                        Category = reader.IsDBNull("category") ? string.Empty : reader.GetString("category")
                    };
                }
            }

            if (!reader.IsDBNull("engineername"))
            {
                maintenance.AssignedEngineer = new Engineer
                {
                    Id = reader.GetGuid("assignedengineerid"),
                    Name = reader.GetString("engineername")
                };
            }

            return maintenance;
        }

        private void AddMaintenanceParameters(NpgsqlCommand cmd, Maintenance maintenance)
        {
            cmd.Parameters.AddWithValue("@id", maintenance.Id);
            cmd.Parameters.AddWithValue("@contractid", maintenance.ContractId);
            cmd.Parameters.AddWithValue("@equipmentid", maintenance.EquipmentId);
            cmd.Parameters.AddWithValue("@scheduleddate", maintenance.ScheduledDate);
            cmd.Parameters.AddWithValue("@completeddate", (object?)maintenance.CompletedDate ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@assignedengineerid", (object?)maintenance.AssignedEngineerId ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@status", maintenance.Status);
            cmd.Parameters.AddWithValue("@maintenancetype", maintenance.MaintenanceType);
            cmd.Parameters.AddWithValue("@period", (object?)maintenance.Period ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@remarks", (object?)maintenance.Remarks ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@completionnotes", (object?)maintenance.CompletionNotes ?? DBNull.Value);
            cmd.Parameters.AddWithValue("@createdat", maintenance.CreatedAt);
            cmd.Parameters.AddWithValue("@updatedat", maintenance.UpdatedAt);
        }
        public async Task<bool> AssignEngineersToMaintenanceAsync(Guid maintenanceId, List<EngineerAssignment> engineers)
        {
            if (engineers.Count < 2)
            {
                throw new ArgumentException("Minimum 2 engineers must be assigned to maintenance");
            }

            try
            {
                await _connectionDb.OpenAsync();
                using var transaction = await _connectionDb.BeginTransactionAsync();

                // First, deactivate existing assignments
                var deactivateQuery = @"UPDATE maintenanceengineers 
                                      SET isactive = false 
                                      WHERE maintenanceid = @maintenanceid";

                using var deactivateCmd = new NpgsqlCommand(deactivateQuery, _connectionDb, transaction);
                deactivateCmd.Parameters.AddWithValue("@maintenanceid", maintenanceId);
                await deactivateCmd.ExecuteNonQueryAsync();

                // Add new assignments
                var insertQuery = @"INSERT INTO maintenanceengineers 
                                  (id, maintenanceid, engineerid, role, assignedat, notes, isactive) 
                                  VALUES (@id, @maintenanceid, @engineerid, @role, @assignedat, @notes, @isactive)";

                foreach (var engineer in engineers)
                {
                    using var insertCmd = new NpgsqlCommand(insertQuery, _connectionDb, transaction);
                    insertCmd.Parameters.AddWithValue("@id", Guid.NewGuid());
                    insertCmd.Parameters.AddWithValue("@maintenanceid", maintenanceId);
                    insertCmd.Parameters.AddWithValue("@engineerid", engineer.EngineerId);
                    insertCmd.Parameters.AddWithValue("@role", engineer.Role);
                    insertCmd.Parameters.AddWithValue("@assignedat", DateTime.UtcNow);
                    insertCmd.Parameters.AddWithValue("@notes", (object?)engineer.Notes ?? DBNull.Value);
                    insertCmd.Parameters.AddWithValue("@isactive", true);

                    await insertCmd.ExecuteNonQueryAsync();
                }

                // Update the primary engineer (first one with "Primary" role or first engineer)
                var primaryEngineer = engineers.FirstOrDefault(e => e.Role == "Primary") ?? engineers.First();
                var updateMaintenanceQuery = @"UPDATE maintenances 
                                             SET assignedengineerid = @engineerid, updatedat = @updatedat 
                                             WHERE id = @id";

                using var updateCmd = new NpgsqlCommand(updateMaintenanceQuery, _connectionDb, transaction);
                updateCmd.Parameters.AddWithValue("@engineerid", primaryEngineer.EngineerId);
                updateCmd.Parameters.AddWithValue("@updatedat", DateTime.UtcNow);
                updateCmd.Parameters.AddWithValue("@id", maintenanceId);
                await updateCmd.ExecuteNonQueryAsync();

                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error assigning engineers to maintenance: {ex.Message}");
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> RemoveEngineerFromMaintenanceAsync(Guid maintenanceId, Guid engineerId)
        {
            try
            {
                await _connectionDb.OpenAsync();

                // Check remaining engineers count first
                var countQuery = @"SELECT COUNT(*) FROM maintenanceengineers 
                                 WHERE maintenanceid = @maintenanceid AND isactive = true AND engineerid != @engineerid";

                using var countCmd = new NpgsqlCommand(countQuery, _connectionDb);
                countCmd.Parameters.AddWithValue("@maintenanceid", maintenanceId);
                countCmd.Parameters.AddWithValue("@engineerid", engineerId);

                var remainingCount = (long)await countCmd.ExecuteScalarAsync();

                if (remainingCount < 1) // Will have less than 2 after removal
                {
                    throw new InvalidOperationException("Cannot remove engineer. Minimum 2 engineers required for maintenance.");
                }

                // Remove the engineer
                var removeQuery = @"UPDATE maintenanceengineers 
                                  SET isactive = false 
                                  WHERE maintenanceid = @maintenanceid AND engineerid = @engineerid";

                using var removeCmd = new NpgsqlCommand(removeQuery, _connectionDb);
                removeCmd.Parameters.AddWithValue("@maintenanceid", maintenanceId);
                removeCmd.Parameters.AddWithValue("@engineerid", engineerId);

                var rowsAffected = await removeCmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Engineer>> GetAvailableEngineersAsync(DateTime maintenanceDate)
        {
            var engineers = new List<Engineer>();
            try
            {
                await _connectionDb.OpenAsync();

                var query = @"
                SELECT e.id, e.name, e.code, e.email, e.phone, e.isactive, e.isavailable, 
                       e.specializations, e.createdat, e.updatedat,
                       COUNT(me.id) as current_assignments
                FROM engineers e
                LEFT JOIN maintenanceengineers me ON e.id = me.engineerid 
                    AND me.isactive = true
                    AND EXISTS (
                        SELECT 1 FROM maintenances m 
                        WHERE m.id = me.maintenanceid 
                        AND DATE(m.scheduleddate) = DATE(@maintenancedate)
                        AND m.status IN ('Scheduled', 'InProgress')
                    )
                WHERE e.isactive = true AND e.isavailable = true
                GROUP BY e.id, e.name, e.code, e.email, e.phone, e.isactive, e.isavailable, 
                         e.specializations, e.createdat, e.updatedat
                ORDER BY current_assignments ASC, e.name ASC";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@maintenancedate", maintenanceDate.Date);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    engineers.Add(new Engineer
                    {
                        Id = reader.GetGuid("id"),
                        Name = reader.GetString("name"),
                        Code = reader.GetString("code"),
                        Email = reader.IsDBNull("email") ? null : reader.GetString("email"),
                        Phone = reader.IsDBNull("phone") ? null : reader.GetString("phone"),
                        IsActive = reader.GetBoolean("isactive"),
                        IsAvailable = reader.GetBoolean("isavailable"),
                        Specializations = reader.IsDBNull("specializations") ? null : reader.GetString("specializations"),
                        CreatedAt = reader.GetDateTime("createdat"),
                        UpdatedAt = reader.GetDateTime("updatedat")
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

        public async Task<List<Engineer>> GetAssignedEngineersAsync(Guid maintenanceId)
        {
            var engineers = new List<Engineer>();
            try
            {
                await _connectionDb.OpenAsync();

                var query = @"
                SELECT e.id, e.name, e.code, e.email, e.phone, e.isactive, e.isavailable, 
                       e.specializations, e.createdat, e.updatedat,
                       me.role, me.assignedat, me.completedat, me.notes
                FROM engineers e
                INNER JOIN maintenanceengineers me ON e.id = me.engineerid
                WHERE me.maintenanceid = @maintenanceid AND me.isactive = true
                ORDER BY 
                    CASE me.role 
                        WHEN 'Primary' THEN 1 
                        WHEN 'Secondary' THEN 2 
                        WHEN 'Supervisor' THEN 3 
                        ELSE 4 
                    END, e.name";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@maintenanceid", maintenanceId);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    engineers.Add(new Engineer
                    {
                        Id = reader.GetGuid("id"),
                        Name = reader.GetString("name"),
                        Code = reader.GetString("code"),
                        Email = reader.IsDBNull("email") ? null : reader.GetString("email"),
                        Phone = reader.IsDBNull("phone") ? null : reader.GetString("phone"),
                        IsActive = reader.GetBoolean("isactive"),
                        IsAvailable = reader.GetBoolean("isavailable"),
                        Specializations = reader.IsDBNull("specializations") ? null : reader.GetString("specializations"),
                        CreatedAt = reader.GetDateTime("createdat"),
                        UpdatedAt = reader.GetDateTime("updatedat")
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

        public async Task<MaintenanceValidationResult> ValidateMaintenanceEngineersAsync(Guid maintenanceId)
        {
            var result = new MaintenanceValidationResult();

            try
            {
                await _connectionDb.OpenAsync();

                // Get maintenance details and engineer count
                var query = @"
                SELECT m.minimumengineersrequired,
                       COUNT(me.id) as assigned_engineers
                FROM maintenances m
                LEFT JOIN maintenanceengineers me ON m.id = me.maintenanceid AND me.isactive = true
                WHERE m.id = @maintenanceid
                GROUP BY m.minimumengineersrequired";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@maintenanceid", maintenanceId);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    result.RequiredEngineers = reader.GetInt32("minimumengineersrequired");
                    result.AssignedEngineers = Convert.ToInt32(reader.GetInt64("assigned_engineers"));

                    result.IsValid = result.AssignedEngineers >= result.RequiredEngineers;

                    if (!result.IsValid)
                    {
                        var missing = result.RequiredEngineers - result.AssignedEngineers;
                        result.ValidationErrors.Add($"Need {missing} more engineer(s). Current: {result.AssignedEngineers}, Required: {result.RequiredEngineers}");
                    }
                }
                else
                {
                    result.ValidationErrors.Add("Maintenance not found");
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return result;
        }

        public async Task<List<Maintenance>> GetMaintenancesNeedingEngineersAsync()
        {
            var maintenances = new List<Maintenance>();
            try
            {
                await _connectionDb.OpenAsync();

                var query = @"
                SELECT m.id, m.contractid, m.equipmentid, m.scheduleddate, m.completeddate, 
                       m.assignedengineerid, m.status, m.maintenancetype, m.period, 
                       m.remarks, m.completionnotes, m.minimumengineersrequired,
                       m.createdat, m.updatedat,
                       COUNT(me.id) as assigned_engineers
                FROM maintenances m
                LEFT JOIN maintenanceengineers me ON m.id = me.maintenanceid AND me.isactive = true
                WHERE m.status IN ('Scheduled', 'InProgress')
                GROUP BY m.id, m.contractid, m.equipmentid, m.scheduleddate, m.completeddate, 
                         m.assignedengineerid, m.status, m.maintenancetype, m.period, 
                         m.remarks, m.completionnotes, m.minimumengineersrequired,
                         m.createdat, m.updatedat
                HAVING COUNT(me.id) < m.minimumengineersrequired
                ORDER BY m.scheduleddate ASC";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    maintenances.Add(MapReaderToMaintenanceBasic(reader));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return maintenances;
        }

        public async Task<Dictionary<Guid, int>> GetEngineerWorkloadAsync(DateTime startDate, DateTime endDate)
        {
            var workload = new Dictionary<Guid, int>();
            try
            {
                await _connectionDb.OpenAsync();

                var query = @"
                SELECT me.engineerid, COUNT(*) as maintenance_count
                FROM maintenanceengineers me
                INNER JOIN maintenances m ON me.maintenanceid = m.id
                WHERE me.isactive = true 
                AND m.scheduleddate >= @startdate 
                AND m.scheduleddate <= @enddate
                AND m.status IN ('Scheduled', 'InProgress')
                GROUP BY me.engineerid";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@startdate", startDate);
                cmd.Parameters.AddWithValue("@enddate", endDate);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    workload[reader.GetGuid("engineerid")] = Convert.ToInt32(reader.GetInt64("maintenance_count"));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }

            return workload;
        }

        public async Task<bool> UpdateEngineerAssignmentAsync(Guid maintenanceId, Guid engineerId, string role, string? notes = null)
        {
            try
            {
                await _connectionDb.OpenAsync();

                var query = @"UPDATE maintenanceengineers 
                            SET role = @role, notes = @notes 
                            WHERE maintenanceid = @maintenanceid AND engineerid = @engineerid AND isactive = true";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@role", role);
                cmd.Parameters.AddWithValue("@notes", (object?)notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@maintenanceid", maintenanceId);
                cmd.Parameters.AddWithValue("@engineerid", engineerId);

                var rowsAffected = await cmd.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        // Helper method for basic maintenance mapping
        private Maintenance MapReaderToMaintenanceBasic(NpgsqlDataReader reader)
        {
            return new Maintenance
            {
                Id = reader.GetGuid("id"),
                ContractId = reader.GetGuid("contractid"),
                EquipmentId = reader.GetGuid("equipmentid"),
                ScheduledDate = reader.GetDateTime("scheduleddate"),
                CompletedDate = reader.IsDBNull("completeddate") ? null : reader.GetDateTime("completeddate"),
                AssignedEngineerId = reader.IsDBNull("assignedengineerid") ? null : reader.GetGuid("assignedengineerid"),
                Status = reader.IsDBNull("status") ? "Scheduled" : reader.GetString("status"),
                MaintenanceType = reader.IsDBNull("maintenancetype") ? "Preventive" : reader.GetString("maintenancetype"),
                Period = reader.IsDBNull("period") ? null : reader.GetString("period"),
                Remarks = reader.IsDBNull("remarks") ? null : reader.GetString("remarks"),
                CompletionNotes = reader.IsDBNull("completionnotes") ? null : reader.GetString("completionnotes"),
                MinimumEngineersRequired = reader.IsDBNull("minimumengineersrequired") ? 2 : reader.GetInt32("minimumengineersrequired"),
                CreatedAt = reader.GetDateTime("createdat"),
                UpdatedAt = reader.GetDateTime("updatedat")
            };
        }
    }
}