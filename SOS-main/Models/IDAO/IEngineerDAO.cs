using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface IEngineerDAO
    {
        Task<Engineer> AddEngineerAsync(Engineer engineer);
        Task<bool> DeleteEngineerAsync(Guid engineerId);
        Task<List<Engineer>> GetAllEngineersAsync();
        Task<Engineer?> GetEngineerByIdAsync(Guid engineerId);
        Task<Engineer?> GetEngineerByCodeAsync(string code);
        Task<Engineer> UpdateEngineerAsync(Engineer engineer);
        Task<bool> EngineerExistsAsync(Guid engineerId);
        Task<bool> EngineerCodeExistsAsync(string code);
        Task<List<Engineer>> GetActiveEngineersAsync();
        Task<List<Contract>> GetEngineerContractsAsync(Guid engineerId);
    }
}
