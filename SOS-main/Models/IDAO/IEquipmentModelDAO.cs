using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface IEquipmentModelDAO
    {
        Task<EquipmentModel> AddEquipmentModelAsync(EquipmentModel equipmentModel);
        Task<bool> DeleteEquipmentModelAsync(Guid equipmentModelId);
        Task<List<EquipmentModel>> GetAllEquipmentModelsAsync();
        Task<EquipmentModel?> GetEquipmentModelByIdAsync(Guid equipmentModelId);
        Task<EquipmentModel> UpdateEquipmentModelAsync(EquipmentModel equipmentModel);
        Task<bool> EquipmentModelExistsAsync(Guid equipmentModelId);
        Task<List<EquipmentModel>> GetEquipmentModelsByBrandAsync(Guid brandId);
        Task<List<EquipmentModel>> GetEquipmentModelsBySystemTypeAsync(string systemType);
        Task<List<EquipmentModel>> GetEquipmentModelsByCategoryAsync(string category);

        // Additional methods for maintenance frequency management
        Task<List<EquipmentModel>> GetEquipmentModelsByMaintenanceFrequencyAsync(string frequency);
        Task<bool> UpdateMaintenanceFrequencyAsync(Guid equipmentModelId, string frequency, int frequencyDays);
    }
}
