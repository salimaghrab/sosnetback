using SOS_main.Models.IDAO;
using SOS_main.Models.Domaine;

namespace SOS_main.Models.Business
{
    public class GereContract
    {
        private readonly IContractDAO _contractDAO;
        private readonly ISiteDAO _siteDAO;
        private readonly IEngineerDAO _engineerDAO;
        private readonly IMaintenanceDAO _maintenanceDAO;
        public GereContract(IContractDAO contractDAO, ISiteDAO siteDAO, IEngineerDAO engineerDAO, IMaintenanceDAO maintenanceDAO)
        {
            _contractDAO = contractDAO;
            _siteDAO = siteDAO;
            _engineerDAO = engineerDAO;
            _maintenanceDAO = maintenanceDAO;
        }

        // Basic contract operations
        public async Task<List<Contract>> GetAllContractsAsync()
        {
            return await _contractDAO.GetAllContractsAsync();
        }

        public async Task<Contract?> GetContractByIdAsync(Guid contractId)
        {
            return await _contractDAO.GetContractByIdAsync(contractId);
        }

        public async Task<ContractCreationResult> CreateContractAsync(Contract contract, bool generateMaintenance = true)
        {
            Console.WriteLine($"=== GereContract.CreateContractAsync DEBUG START ===");
            Console.WriteLine($"Input contract - SiteId: {contract.SiteId}, EngineerID: {contract.ResponsibleEngineerId}");
            Console.WriteLine($"Generate Maintenance: {generateMaintenance}");

            try
            {
                // Validate contract data (for existing site)
                Console.WriteLine("Starting contract validation for EXISTING site...");
                ValidateContract(contract, isNewSite: false);
                Console.WriteLine("Contract validation passed");

                // Validate that site exists
                Console.WriteLine($"Checking if site exists: {contract.SiteId}");
                var siteExists = await _contractDAO.SiteExistsAsync(contract.SiteId);
                Console.WriteLine($"Site exists result: {siteExists}");

                if (!siteExists)
                {
                    var errorMsg = $"Site with ID {contract.SiteId} does not exist.";
                    Console.WriteLine($"ERROR: {errorMsg}");
                    throw new ArgumentException(errorMsg);
                }

                // Validate engineer if provided
                if (contract.ResponsibleEngineerId.HasValue)
                {
                    Console.WriteLine($"Checking if engineer exists: {contract.ResponsibleEngineerId}");
                    var engineer = await _engineerDAO.GetEngineerByIdAsync(contract.ResponsibleEngineerId.Value);
                    Console.WriteLine($"Engineer query result: {(engineer != null ? $"Found - {engineer.Name}" : "Not found")}");

                    if (engineer == null)
                    {
                        var errorMsg = $"Engineer with ID {contract.ResponsibleEngineerId} does not exist.";
                        Console.WriteLine($"ERROR: {errorMsg}");
                        throw new ArgumentException(errorMsg);
                    }

                    if (!engineer.IsActive)
                    {
                        var errorMsg = $"Engineer {engineer.Name} is not active.";
                        Console.WriteLine($"ERROR: {errorMsg}");
                        throw new ArgumentException(errorMsg);
                    }

                    Console.WriteLine($"Engineer validation passed - {engineer.Name} is active");
                }
                else
                {
                    Console.WriteLine("No engineer assigned - skipping engineer validation");
                }

                // Generate contract number if not provided
                if (string.IsNullOrEmpty(contract.ContractNumber))
                {
                    Console.WriteLine("Generating contract number...");
                    contract.ContractNumber = await _contractDAO.GenerateContractNumberAsync();
                    Console.WriteLine($"Generated contract number: {contract.ContractNumber}");
                }

                Console.WriteLine("About to call DAO AddContractAsync...");
                var createdContract = await _contractDAO.AddContractAsync(contract);
                Console.WriteLine($"DAO call completed - Contract ID: {createdContract.Id}");

                var result = new ContractCreationResult
                {
                    Contract = createdContract,
                    MaintenanceGenerated = false,
                    MaintenanceCount = 0
                };

                // Generate maintenance schedule if requested
                if (generateMaintenance)
                {
                    Console.WriteLine("Attempting to generate maintenance...");
                    try
                    {
                        var maintenanceGenerated = await _maintenanceDAO.GenerateAndSaveMaintenanceScheduleAsync(createdContract.Id);
                        Console.WriteLine($"Maintenance generation result: {maintenanceGenerated}");
                        result.MaintenanceGenerated = maintenanceGenerated;

                        if (maintenanceGenerated)
                        {
                            // Get count of generated maintenance records
                            var maintenanceRecords = await _maintenanceDAO.GetMaintenancesByContractAsync(createdContract.Id);
                            result.MaintenanceCount = maintenanceRecords.Count;
                            Console.WriteLine($"Generated {result.MaintenanceCount} maintenance records");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Maintenance generation error: {ex.Message}");
                        // Log the error but don't fail the contract creation
                        result.MaintenanceGenerationError = ex.Message;
                    }
                }
                else
                {
                    Console.WriteLine("Maintenance generation skipped");
                }

                Console.WriteLine($"=== GereContract.CreateContractAsync DEBUG END - SUCCESS ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== GereContract.CreateContractAsync ERROR ===");
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw; // Re-throw to maintain original behavior
            }
        }

        public async Task<ContractCreationResult> CreateContractWithSiteAsync(Contract contract, Site site, bool generateMaintenance = true)
        {
            Console.WriteLine($"=== GereContract.CreateContractWithSiteAsync DEBUG START ===");
            Console.WriteLine($"Input contract - SiteId: {contract.SiteId}, EngineerID: {contract.ResponsibleEngineerId}");
            Console.WriteLine($"Input site - Name: {site.SiteName}, Client: {site.ClientName}, Location: {site.Location}");
            Console.WriteLine($"Generate Maintenance: {generateMaintenance}");

            try
            {
                // Validate contract data (for new site - skip SiteId validation)
                Console.WriteLine("Starting contract validation for NEW site...");
                ValidateContract(contract, isNewSite: true);
                Console.WriteLine("Contract validation passed");

                // Validate site data
                Console.WriteLine("Starting site validation...");
                ValidateSite(site);
                Console.WriteLine("Site validation passed");

                // Validate engineer if provided
                if (contract.ResponsibleEngineerId.HasValue)
                {
                    Console.WriteLine($"Checking if engineer exists: {contract.ResponsibleEngineerId}");
                    var engineer = await _engineerDAO.GetEngineerByIdAsync(contract.ResponsibleEngineerId.Value);
                    Console.WriteLine($"Engineer query result: {(engineer != null ? $"Found - {engineer.Name}" : "Not found")}");

                    if (engineer == null)
                    {
                        var errorMsg = $"Engineer with ID {contract.ResponsibleEngineerId} does not exist.";
                        Console.WriteLine($"ERROR: {errorMsg}");
                        throw new ArgumentException(errorMsg);
                    }

                    if (!engineer.IsActive)
                    {
                        var errorMsg = $"Engineer {engineer.Name} is not active.";
                        Console.WriteLine($"ERROR: {errorMsg}");
                        throw new ArgumentException(errorMsg);
                    }

                    Console.WriteLine($"Engineer validation passed - {engineer.Name} is active");
                }
                else
                {
                    Console.WriteLine("No engineer assigned - skipping engineer validation");
                }

                // Generate contract number if not provided
                if (string.IsNullOrEmpty(contract.ContractNumber))
                {
                    Console.WriteLine("Generating contract number...");
                    contract.ContractNumber = await _contractDAO.GenerateContractNumberAsync();
                    Console.WriteLine($"Generated contract number: {contract.ContractNumber}");
                }

                Console.WriteLine("About to call DAO AddContractWithSiteAsync...");
                var createdContract = await _contractDAO.AddContractWithSiteAsync(contract, site);
                Console.WriteLine($"DAO call completed - Contract ID: {createdContract.Id}");

                var result = new ContractCreationResult
                {
                    Contract = createdContract,
                    MaintenanceGenerated = false,
                    MaintenanceCount = 0
                };

                // Generate maintenance schedule if requested
                if (generateMaintenance)
                {
                    Console.WriteLine("Attempting to generate maintenance...");
                    try
                    {
                        var maintenanceGenerated = await _maintenanceDAO.GenerateAndSaveMaintenanceScheduleAsync(createdContract.Id);
                        Console.WriteLine($"Maintenance generation result: {maintenanceGenerated}");
                        result.MaintenanceGenerated = maintenanceGenerated;

                        if (maintenanceGenerated)
                        {
                            // Get count of generated maintenance records
                            var maintenanceRecords = await _maintenanceDAO.GetMaintenancesByContractAsync(createdContract.Id);
                            result.MaintenanceCount = maintenanceRecords.Count;
                            Console.WriteLine($"Generated {result.MaintenanceCount} maintenance records");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Maintenance generation error: {ex.Message}");
                        // Log the error but don't fail the contract creation
                        result.MaintenanceGenerationError = ex.Message;
                    }
                }
                else
                {
                    Console.WriteLine("Maintenance generation skipped");
                }

                Console.WriteLine($"=== GereContract.CreateContractWithSiteAsync DEBUG END - SUCCESS ===");
                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"=== GereContract.CreateContractWithSiteAsync ERROR ===");
                Console.WriteLine($"Exception Type: {ex.GetType().Name}");
                Console.WriteLine($"Message: {ex.Message}");
                Console.WriteLine($"Stack Trace: {ex.StackTrace}");
                throw; // Re-throw to maintain original behavior
            }
        }

        // New method to add equipment to contract and generate maintenance
        public async Task<EquipmentAdditionResult> AddEquipmentToContractWithMaintenanceAsync(
            Guid contractId,
            Guid equipmentId,
            string? notes = null,
            bool generateMaintenance = true)
        {
            // Add equipment to contract
            var equipmentAdded = await AddEquipmentToContractAsync(contractId, equipmentId, notes);

            var result = new EquipmentAdditionResult
            {
                EquipmentAdded = equipmentAdded,
                MaintenanceGenerated = false,
                MaintenanceCount = 0
            };

            if (equipmentAdded && generateMaintenance)
            {
                try
                {
                    // Regenerate maintenance schedule for the entire contract to include new equipment
                    var maintenanceGenerated = await _maintenanceDAO.RegenerateMaintenanceScheduleAsync(contractId);
                    result.MaintenanceGenerated = maintenanceGenerated;

                    if (maintenanceGenerated)
                    {
                        // Get count of maintenance records
                        var maintenanceRecords = await _maintenanceDAO.GetMaintenancesByContractAsync(contractId);
                        result.MaintenanceCount = maintenanceRecords.Count;
                    }
                }
                catch (Exception ex)
                {
                    result.MaintenanceGenerationError = ex.Message;
                }
            }

            return result;
        }

        // Utility methods for maintenance management
        public async Task<bool> GenerateMaintenanceForContractAsync(Guid contractId)
        {
            return await _maintenanceDAO.GenerateAndSaveMaintenanceScheduleAsync(contractId);
        }

        public async Task<bool> RegenerateMaintenanceForContractAsync(Guid contractId)
        {
            return await _maintenanceDAO.RegenerateMaintenanceScheduleAsync(contractId);
        }

        public async Task<List<Maintenance>> GetContractMaintenanceScheduleAsync(Guid contractId)
        {
            return await _maintenanceDAO.GetMaintenancesByContractAsync(contractId);
        }
        public async Task<Contract> UpdateContractAsync(Contract contract)
        {
            ValidateContract(contract);

            // Check if contract exists
            var existingContract = await _contractDAO.GetContractByIdAsync(contract.Id);
            if (existingContract == null)
            {
                throw new ArgumentException($"Contract with ID {contract.Id} does not exist.");
            }

            // Validate site exists
            if (!await _contractDAO.SiteExistsAsync(contract.SiteId))
            {
                throw new ArgumentException($"Site with ID {contract.SiteId} does not exist.");
            }

            // Validate engineer if provided
            if (contract.ResponsibleEngineerId.HasValue)
            {
                var engineer = await _engineerDAO.GetEngineerByIdAsync(contract.ResponsibleEngineerId.Value);
                if (engineer == null)
                {
                    throw new ArgumentException($"Engineer with ID {contract.ResponsibleEngineerId} does not exist.");
                }
            }

            return await _contractDAO.UpdateContractAsync(contract);
        }

        public async Task<bool> DeleteContractAsync(Guid contractId)
        {
            var contract = await _contractDAO.GetContractByIdAsync(contractId);
            if (contract == null)
            {
                throw new ArgumentException($"Contract with ID {contractId} does not exist.");
            }

            return await _contractDAO.DeleteContractAsync(contractId);
        }

        // Query methods
        public async Task<List<Contract>> GetContractsBySiteAsync(Guid siteId)
        {
            return await _contractDAO.GetContractsBySiteAsync(siteId);
        }

        public async Task<List<Contract>> GetContractsByEngineerAsync(Guid engineerId)
        {
            return await _contractDAO.GetContractsByEngineerAsync(engineerId);
        }

        public async Task<List<Contract>> GetActiveContractsAsync()
        {
            return await _contractDAO.GetActiveContractsAsync();
        }

        public async Task<List<Contract>> GetExpiredContractsAsync()
        {
            return await _contractDAO.GetExpiredContractsAsync();
        }

        public async Task<List<Contract>> GetContractsNearingExpiryAsync(int days = 30)
        {
            return await _contractDAO.GetContractsNearingExpiryAsync(days);
        }

        public async Task<List<Contract>> GetContractsByStatusAsync(string status)
        {
            ValidateStatus(status);
            return await _contractDAO.GetContractsByStatusAsync(status);
        }

        public async Task<List<Contract>> GetContractsByDateRangeAsync(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
            {
                throw new ArgumentException("Start date cannot be greater than end date.");
            }

            return await _contractDAO.GetContractsByDateRangeAsync(startDate, endDate);
        }

        // Contract equipment methods
        public async Task<bool> AddEquipmentToContractAsync(Guid contractId, Guid equipmentId, string? notes = null)
        {
            // Validate contract exists
            if (!await _contractDAO.ContractExistsAsync(contractId))
            {
                throw new ArgumentException($"Contract with ID {contractId} does not exist.");
            }

            return await _contractDAO.AddEquipmentToContractAsync(contractId, equipmentId, notes);
        }

        public async Task<bool> RemoveEquipmentFromContractAsync(Guid contractId, Guid equipmentId)
        {
            // Validate contract exists
            if (!await _contractDAO.ContractExistsAsync(contractId))
            {
                throw new ArgumentException($"Contract with ID {contractId} does not exist.");
            }

            return await _contractDAO.RemoveEquipmentFromContractAsync(contractId, equipmentId);
        }

        public async Task<List<Equipment>> GetContractEquipmentsAsync(Guid contractId)
        {
            // Validate contract exists
            if (!await _contractDAO.ContractExistsAsync(contractId))
            {
                throw new ArgumentException($"Contract with ID {contractId} does not exist.");
            }

            return await _contractDAO.GetContractEquipmentsAsync(contractId);
        }

        public async Task<bool> UpdateContractEquipmentFrequencyAsync(Guid contractId, Guid equipmentId, string frequency, int frequencyDays)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(frequency))
            {
                throw new ArgumentException("Maintenance frequency is required.");
            }

            if (frequencyDays <= 0)
            {
                throw new ArgumentException("Frequency days must be greater than 0.");
            }

            // Validate contract exists
            if (!await _contractDAO.ContractExistsAsync(contractId))
            {
                throw new ArgumentException($"Contract with ID {contractId} does not exist.");
            }

            return await _contractDAO.UpdateContractEquipmentFrequencyAsync(contractId, equipmentId, frequency, frequencyDays);
        }

        public async Task<string> GenerateContractNumberAsync()
        {
            return await _contractDAO.GenerateContractNumberAsync();
        }

        // Contract analysis methods
        public async Task<ContractAnalytics> GetContractAnalyticsAsync()
        {
            var allContracts = await _contractDAO.GetAllContractsAsync();
            var activeContracts = allContracts.Where(c => c.Status == "Active").ToList();
            var expiredContracts = allContracts.Where(c => c.IsExpired).ToList();
            var nearingExpiry = allContracts.Where(c => c.IsNearingExpiry && !c.IsExpired).ToList();

            return new ContractAnalytics
            {
                TotalContracts = allContracts.Count,
                ActiveContracts = activeContracts.Count,
                ExpiredContracts = expiredContracts.Count,
                ContractsNearingExpiry = nearingExpiry.Count,
                TotalContractValue = activeContracts.Sum(c => c.ContractValue ?? 0),
                AverageContractDuration = allContracts.Any() ? allContracts.Average(c => c.DurationYears) : 0
            };
        }

        // Validation methods
        private void ValidateContract(Contract contract, bool isNewSite = false)
        {
            Console.WriteLine($"=== Contract Validation Start (isNewSite: {isNewSite}) ===");

            if (contract == null)
            {
                Console.WriteLine("ERROR: Contract is null");
                throw new ArgumentNullException(nameof(contract), "Contract cannot be null.");
            }

            Console.WriteLine($"Validating contract: SiteId={contract.SiteId}, IsNewSite={isNewSite}");

            // Only validate SiteId if this is NOT a new site creation
            if (!isNewSite && contract.SiteId == Guid.Empty)
            {
                Console.WriteLine("ERROR: SiteId is empty for existing site");
                throw new ArgumentException("Site ID is required for existing site.");
            }

            if (contract.StartDate >= contract.EndDate)
            {
                Console.WriteLine($"ERROR: Invalid dates - Start: {contract.StartDate}, End: {contract.EndDate}");
                throw new ArgumentException("End date must be after start date.");
            }

            if (contract.DurationYears <= 0)
            {
                Console.WriteLine($"ERROR: Invalid duration - {contract.DurationYears}");
                throw new ArgumentException("Duration years must be greater than 0.");
            }

            if (string.IsNullOrWhiteSpace(contract.Status))
            {
                Console.WriteLine("Setting default status to 'Active'");
                contract.Status = "Active";
            }

            if (string.IsNullOrWhiteSpace(contract.Currency))
            {
                Console.WriteLine("Setting default currency to 'QAR'");
                contract.Currency = "QAR";
            }

            if (contract.ContractValue < 0)
            {
                Console.WriteLine($"ERROR: Negative contract value - {contract.ContractValue}");
                throw new ArgumentException("Contract value cannot be negative.");
            }

            Console.WriteLine("=== Contract Validation Passed ===");
        }

        private void ValidateSite(Site site)
        {
            if (site == null)
            {
                throw new ArgumentNullException(nameof(site), "Site cannot be null.");
            }

            if (string.IsNullOrWhiteSpace(site.SiteName))
            {
                throw new ArgumentException("Site name is required.");
            }

            if (string.IsNullOrWhiteSpace(site.ClientName))
            {
                throw new ArgumentException("Client name is required.");
            }

            if (string.IsNullOrWhiteSpace(site.Location))
            {
                throw new ArgumentException("Site location is required.");
            }
        }
        private void ValidateStatus(string status)
        {
            var validStatuses = new[] { "Active", "Inactive", "Expired", "Suspended", "Pending" };
            if (!validStatuses.Contains(status))
            {
                throw new ArgumentException($"Invalid status. Valid statuses are: {string.Join(", ", validStatuses)}");
            }
        }
    }
    public class ContractCreationResult
    {
        public Contract Contract { get; set; } = null!;
        public bool MaintenanceGenerated { get; set; }
        public int MaintenanceCount { get; set; }
        public string? MaintenanceGenerationError { get; set; }
    }

    public class EquipmentAdditionResult
    {
        public bool EquipmentAdded { get; set; }
        public bool MaintenanceGenerated { get; set; }
        public int MaintenanceCount { get; set; }
        public string? MaintenanceGenerationError { get; set; }
    }
    // Analytics model
    public class ContractAnalytics
    {
        public int TotalContracts { get; set; }
        public int ActiveContracts { get; set; }
        public int ExpiredContracts { get; set; }
        public int ContractsNearingExpiry { get; set; }
        public decimal TotalContractValue { get; set; }
        public double AverageContractDuration { get; set; }
    }
}