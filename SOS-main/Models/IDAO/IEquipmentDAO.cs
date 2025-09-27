using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface IEquipmentDAO
    {
        Task AddEquipmentAsync(Equipment equipment);
        Task<bool> DeleteEquipmentAsync(Guid equipmentId);
        Task<List<Equipment>> GetAllEquipmentsAsync();
        Task<Equipment> GetEquipmentByIdAsync(Guid equipmentId);
        Task<bool> UpdateEquipmentAsync(Equipment equipment);
        Task<bool> EquipmentExistsAsync(Guid equipmentId);
        Task<List<Equipment>> FindBySiteIdAsync(Guid siteId);
        Task<List<Equipment>> FindByEquipmentModelIdAsync(Guid equipmentModelId);
        Task<List<Equipment>> FindByCategoryAsync(string category);
        Task<List<Equipment>> FindByStatusAsync(string status);
        Task<List<Equipment>> FindBySystemTypeAsync(string systemType);
    }
}
