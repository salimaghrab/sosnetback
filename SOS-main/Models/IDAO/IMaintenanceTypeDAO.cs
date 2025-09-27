using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface IMaintenanceTypeDAO
    {
        Task<MaintenanceType> AddMaintenanceTypeAsync(MaintenanceType maintenanceType);
        Task<bool> DeleteMaintenanceTypeAsync(Guid maintenanceTypeId);
        Task<List<MaintenanceType>> GetAllMaintenanceTypesAsync();
        Task<MaintenanceType?> GetMaintenanceTypeByIdAsync(Guid maintenanceTypeId);
        Task<MaintenanceType?> GetMaintenanceTypeByCodeAsync(string code);
        Task<MaintenanceType> UpdateMaintenanceTypeAsync(MaintenanceType maintenanceType);
        Task<bool> MaintenanceTypeExistsAsync(Guid maintenanceTypeId);
        Task<bool> MaintenanceTypeCodeExistsAsync(string code);
    }
}
