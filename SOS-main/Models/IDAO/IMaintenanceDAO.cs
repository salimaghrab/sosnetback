using SOS_main.Models.Domaine;
using SOS_main.Models.DTOs;

namespace SOS_main.Models.IDAO
{
    public interface IMaintenanceDAO
    {
        // Existing methods
        Task<Maintenance> AddMaintenanceAsync(Maintenance maintenance);
        Task<bool> DeleteMaintenanceAsync(Guid maintenanceId);
        Task<List<Maintenance>> GetAllMaintenancesAsync();
        Task<Maintenance?> GetMaintenanceByIdAsync(Guid maintenanceId);
        Task<Maintenance> UpdateMaintenanceAsync(Maintenance maintenance);
        Task<List<Maintenance>> GetMaintenancesByContractAsync(Guid contractId);
        Task<List<Maintenance>> GetMaintenancesByEquipmentAsync(Guid equipmentId);
        Task<List<Maintenance>> GetMaintenancesByEngineerAsync(Guid engineerId);
        Task<List<Maintenance>> GetScheduledMaintenancesAsync();
        Task<List<Maintenance>> GetOverdueMaintenancesAsync();
        Task<List<Maintenance>> GetMaintenancesByDateRangeAsync(DateTime startDate, DateTime endDate);
        Task<List<Maintenance>> GetMaintenancesByStatusAsync(string status);

        // Maintenance generation methods
        Task<List<Maintenance>> GenerateMaintenanceScheduleAsync(Contract contract, List<Equipment> equipments);
        Task<bool> GenerateAndSaveMaintenanceScheduleAsync(Guid contractId);
        Task<bool> RegenerateMaintenanceScheduleAsync(Guid contractId);
        Task<int> BulkAddMaintenancesAsync(List<Maintenance> maintenances);

        // New engineer assignment methods
        Task<bool> AssignEngineersToMaintenanceAsync(Guid maintenanceId, List<EngineerAssignment> engineers);
        Task<bool> RemoveEngineerFromMaintenanceAsync(Guid maintenanceId, Guid engineerId);
        Task<List<Engineer>> GetAvailableEngineersAsync(DateTime maintenanceDate);
        Task<List<Engineer>> GetAssignedEngineersAsync(Guid maintenanceId);
        Task<MaintenanceValidationResult> ValidateMaintenanceEngineersAsync(Guid maintenanceId);
        Task<bool> UpdateEngineerAssignmentAsync(Guid maintenanceId, Guid engineerId, string role, string? notes = null);
        Task<List<Maintenance>> GetMaintenancesNeedingEngineersAsync();
        Task<Dictionary<Guid, int>> GetEngineerWorkloadAsync(DateTime startDate, DateTime endDate);
    }
}
