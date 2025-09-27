namespace SOS_main.Models.Domaine
{
    public interface IServiceTypeDAO
    {
        Task<ServiceType> AddServiceTypeAsync(ServiceType serviceType);
        Task<bool> DeleteServiceTypeAsync(Guid serviceTypeId);
        Task<List<ServiceType>> GetAllServiceTypesAsync();
        Task<ServiceType?> GetServiceTypeByIdAsync(Guid serviceTypeId);
        Task<ServiceType?> GetServiceTypeByCodeAsync(string code);
        Task<ServiceType> UpdateServiceTypeAsync(ServiceType serviceType);
        Task<bool> ServiceTypeExistsAsync(Guid serviceTypeId);
        Task<bool> ServiceTypeCodeExistsAsync(string code);
        Task<List<ServiceType>> GetServiceTypesByCategoryAsync(string category);
    }
}
