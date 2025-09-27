using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface IContractDAO
    {
        // Basic CRUD operations
        Task<Contract> AddContractAsync(Contract contract);
        Task<Contract> AddContractWithSiteAsync(Contract contract, Site site); // New method for contract + site creation
        Task<bool> DeleteContractAsync(Guid contractId);
        Task<List<Contract>> GetAllContractsAsync();
        Task<Contract?> GetContractByIdAsync(Guid contractId);
        Task<Contract> UpdateContractAsync(Contract contract);
        Task<bool> ContractExistsAsync(Guid contractId);

        // Query methods
        Task<List<Contract>> GetContractsBySiteAsync(Guid siteId);
        Task<List<Contract>> GetContractsByEngineerAsync(Guid engineerId);
        Task<List<Contract>> GetActiveContractsAsync();
        Task<List<Contract>> GetExpiredContractsAsync();
        Task<List<Contract>> GetContractsNearingExpiryAsync(int days = 30);
        Task<List<Contract>> GetContractsByStatusAsync(string status);
        Task<List<Contract>> GetContractsByDateRangeAsync(DateTime startDate, DateTime endDate);

        // Contract number generation
        Task<string> GenerateContractNumberAsync();

        // Contract Equipment methods
        Task<bool> AddEquipmentToContractAsync(Guid contractId, Guid equipmentId, string? notes = null);
        Task<bool> RemoveEquipmentFromContractAsync(Guid contractId, Guid equipmentId);
        Task<List<Equipment>> GetContractEquipmentsAsync(Guid contractId);
        Task<bool> UpdateContractEquipmentFrequencyAsync(Guid contractId, Guid equipmentId, string frequency, int frequencyDays);

        // Site validation method
        Task<bool> SiteExistsAsync(Guid siteId);
    }
}

