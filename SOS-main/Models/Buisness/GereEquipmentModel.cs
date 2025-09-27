using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;

namespace SOS_main.Models.Buisness
{
    public class GereEquipmentModel
    {
        private readonly IEquipmentModelDAO _equipmentModelDAO;

        public GereEquipmentModel(IEquipmentModelDAO equipmentModelDAO)
        {
            _equipmentModelDAO = equipmentModelDAO;
        }

        public Task<EquipmentModel> GetEquipmentModelByIdAsync(Guid modelId)
        {
            return _equipmentModelDAO.GetEquipmentModelByIdAsync(modelId);
        }

        public Task<List<EquipmentModel>> GetAllEquipmentModelsAsync()
        {
            return _equipmentModelDAO.GetAllEquipmentModelsAsync();
        }

        public async Task AddEquipmentModelAsync(EquipmentModel model)
        {
            model.Id = Guid.NewGuid();
            await _equipmentModelDAO.AddEquipmentModelAsync(model);
        }
        public Task<bool> DeleteEquipmentModelAsync(Guid modelId)
        {
            return _equipmentModelDAO.DeleteEquipmentModelAsync(modelId);
        }
    }
}
