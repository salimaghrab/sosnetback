using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface IContractServiceDAO
    {
        Task<ContractService> AddContractServiceAsync(ContractService contractService);
        Task<bool> DeleteContractServiceAsync(Guid contractServiceId);
        Task<List<ContractService>> GetAllContractServicesAsync();
        Task<ContractService?> GetContractServiceByIdAsync(Guid contractServiceId);
        Task<ContractService> UpdateContractServiceAsync(ContractService contractService);
        Task<List<ContractService>> GetServicesByContractAsync(Guid contractId);
        Task<List<ContractService>> GetContractsByServiceTypeAsync(Guid serviceTypeId);
        Task<bool> ContractServiceExistsAsync(Guid contractId, Guid serviceTypeId);
        Task<bool> DeleteContractServicesAsync(Guid contractId);
    }
}
