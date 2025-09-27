using SOS_main.Models.Domaine;

namespace SOS_main.Models.IDAO
{
    public interface IClientDAO
    {
        // Basic CRUD operations
        Task<Client?> GetClientByIdAsync(Guid clientId);
        Task<Client?> GetClientByCodeAsync(string code);
        Task<Client?> GetClientByEmailAsync(string email);
        Task<List<Client>> GetAllClientsAsync();
        Task<List<Client>> GetActiveClientsAsync();
        Task<bool> AddClientAsync(Client client);
        Task<bool> UpdateClientAsync(Client client);
        Task<bool> DeleteClientAsync(Guid clientId);
        Task<bool> SoftDeleteClientAsync(Guid clientId);

        // Search and filter operations
        Task<List<Client>> SearchClientsByNameAsync(string name);
        Task<List<Client>> SearchClientsByCompanyAsync(string companyName);
        Task<List<Client>> GetClientsByStatusAsync(bool isActive);

        // Pagination
        Task<(List<Client> clients, int totalCount)> GetClientsPagedAsync(
            int pageNumber,
            int pageSize,
            string? searchTerm = null,
            bool? isActive = null);

        // Validation operations
        Task<bool> ClientExistsByIdAsync(Guid clientId);
        Task<bool> ClientExistsByCodeAsync(string code);
        Task<bool> ClientExistsByEmailAsync(string email);
        Task<bool> IsClientCodeUniqueAsync(string code, Guid? excludeClientId = null);
        Task<bool> IsClientEmailUniqueAsync(string email, Guid? excludeClientId = null);

        // Statistics and reporting
        Task<int> GetActiveClientsCountAsync();
        Task<int> GetTotalClientsCountAsync();
        Task<List<Client>> GetRecentlyCreatedClientsAsync(int count = 10);
        Task<List<Client>> GetClientsCreatedBetweenAsync(DateTime startDate, DateTime endDate);

        // Bulk operations
        Task<bool> BulkUpdateClientStatusAsync(List<Guid> clientIds, bool isActive);
        Task<bool> BulkDeleteClientsAsync(List<Guid> clientIds);
    }
}