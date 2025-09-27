using SOS_main.Models.Domaine;
namespace SOS_main.Models.IDAO
{
    public interface IUserDAO
    {
        // Core user operations
        Task<User> GetUserByEmailAsync(string email);
        Task<User> GetUserByIdAsync(Guid userId);
        Task AddUserAsync(User user);
        Task<bool> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(Guid userId);

        // User retrieval by entity type
        Task<User> GetUserByEmployeeIdAsync(Guid employeeId);
        Task<User> GetUserByEngineerIdAsync(Guid engineerId);
        Task<User> GetUserByClientIdAsync(Guid clientId);

        // Get all users
        Task<List<User>> GetAllUsersAsync();

        // Entity assignment - separate methods for each type
        Task AssignEmployeeToUserAsync(User user, Guid employeeId);
        Task AssignEngineerToUserAsync(User user, Guid engineerId);
        Task AssignClientToUserAsync(User user, Guid clientId);

        // Get entities without accounts
        Task<List<Employee>> GetEmployeesSansCompteAsync();
        Task<List<Engineer>> GetEngineersSansCompteAsync();
        Task<List<Client>> GetClientsSansCompteAsync();

        // User approval management
        Task ToggleUserApprovalAsync(Guid userId);

    }
}