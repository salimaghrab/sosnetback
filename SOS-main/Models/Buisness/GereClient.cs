using SOS_main.Models.IDAO;
using SOS_main.Models.Domaine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace SOS_main.Models.Buisness
{
    public class GereClient
    {
        private readonly IClientDAO _clientDAO;

        public GereClient(IClientDAO clientDAO)
        {
            _clientDAO = clientDAO;
        }

        // Basic CRUD operations
        public Task<Client?> GetClientByIdAsync(Guid clientId)
        {
            return _clientDAO.GetClientByIdAsync(clientId);
        }

        public Task<Client?> GetClientByCodeAsync(string code)
        {
            if (string.IsNullOrWhiteSpace(code))
                throw new ArgumentException("Client code cannot be null or empty.");

            return _clientDAO.GetClientByCodeAsync(code);
        }

        public Task<Client?> GetClientByEmailAsync(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email cannot be null or empty.");

            if (!IsValidEmail(email))
                throw new ArgumentException("Invalid email format.");

            return _clientDAO.GetClientByEmailAsync(email);
        }

        public Task<List<Client>> GetAllClientsAsync()
        {
            return _clientDAO.GetAllClientsAsync();
        }

        public Task<List<Client>> GetActiveClientsAsync()
        {
            return _clientDAO.GetActiveClientsAsync();
        }

        public async Task<bool> AddClientAsync(Client client)
        {
            var validationResult = await ValidateClientAsync(client);
            if (!validationResult.IsValid)
            {
                throw new ArgumentException($"Client validation failed: {string.Join(", ", validationResult.Errors)}");
            }

            // Set ID if not provided
            if (client.Id == Guid.Empty)
            {
                client.Id = Guid.NewGuid();
            }

            // Set created and updated timestamps
            client.CreatedAt = DateTime.UtcNow;
            client.UpdatedAt = DateTime.UtcNow;

            return await _clientDAO.AddClientAsync(client);
        }

        public async Task<bool> UpdateClientAsync(Client client)
        {
            var validationResult = await ValidateClientAsync(client, isUpdate: true);
            if (!validationResult.IsValid)
            {
                throw new ArgumentException($"Client validation failed: {string.Join(", ", validationResult.Errors)}");
            }

            // Update timestamp
            client.UpdatedAt = DateTime.UtcNow;

            return await _clientDAO.UpdateClientAsync(client);
        }

        public Task<bool> DeleteClientAsync(Guid clientId)
        {
            return _clientDAO.DeleteClientAsync(clientId);
        }

        public Task<bool> SoftDeleteClientAsync(Guid clientId)
        {
            return _clientDAO.SoftDeleteClientAsync(clientId);
        }

        // Search and filter operations
        public Task<List<Client>> SearchClientsByNameAsync(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Search name cannot be null or empty.");

            return _clientDAO.SearchClientsByNameAsync(name);
        }

        public Task<List<Client>> SearchClientsByCompanyAsync(string companyName)
        {
            if (string.IsNullOrWhiteSpace(companyName))
                throw new ArgumentException("Company name cannot be null or empty.");

            return _clientDAO.SearchClientsByCompanyAsync(companyName);
        }

        public Task<List<Client>> GetClientsByStatusAsync(bool isActive)
        {
            return _clientDAO.GetClientsByStatusAsync(isActive);
        }

        // Pagination
        public async Task<(List<Client> clients, int totalCount)> GetClientsPagedAsync(
            int pageNumber, int pageSize, string? searchTerm = null, bool? isActive = null)
        {
            if (pageNumber <= 0)
                throw new ArgumentException("Page number must be greater than 0.");

            if (pageSize <= 0 || pageSize > 100)
                throw new ArgumentException("Page size must be between 1 and 100.");

            return await _clientDAO.GetClientsPagedAsync(pageNumber, pageSize, searchTerm, isActive);
        }

        // Validation operations
        public Task<bool> ClientExistsByIdAsync(Guid clientId)
        {
            return _clientDAO.ClientExistsByIdAsync(clientId);
        }

        public Task<bool> ClientExistsByCodeAsync(string code)
        {
            return _clientDAO.ClientExistsByCodeAsync(code);
        }

        public Task<bool> ClientExistsByEmailAsync(string email)
        {
            return _clientDAO.ClientExistsByEmailAsync(email);
        }

        public Task<bool> IsClientCodeUniqueAsync(string code, Guid? excludeClientId = null)
        {
            return _clientDAO.IsClientCodeUniqueAsync(code, excludeClientId);
        }

        public Task<bool> IsClientEmailUniqueAsync(string email, Guid? excludeClientId = null)
        {
            return _clientDAO.IsClientEmailUniqueAsync(email, excludeClientId);
        }

        // Statistics and reporting
        public Task<int> GetActiveClientsCountAsync()
        {
            return _clientDAO.GetActiveClientsCountAsync();
        }

        public Task<int> GetTotalClientsCountAsync()
        {
            return _clientDAO.GetTotalClientsCountAsync();
        }

        public Task<List<Client>> GetRecentlyCreatedClientsAsync(int count = 10)
        {
            if (count <= 0 || count > 50)
                throw new ArgumentException("Count must be between 1 and 50.");

            return _clientDAO.GetRecentlyCreatedClientsAsync(count);
        }

        public Task<List<Client>> GetClientsCreatedBetweenAsync(DateTime startDate, DateTime endDate)
        {
            if (startDate > endDate)
                throw new ArgumentException("Start date must be before end date.");

            if (endDate > DateTime.UtcNow)
                throw new ArgumentException("End date cannot be in the future.");

            return _clientDAO.GetClientsCreatedBetweenAsync(startDate, endDate);
        }

        // Bulk operations
        public async Task<bool> BulkUpdateClientStatusAsync(List<Guid> clientIds, bool isActive)
        {
            if (clientIds == null || !clientIds.Any())
                throw new ArgumentException("Client IDs list cannot be null or empty.");

            if (clientIds.Count > 100)
                throw new ArgumentException("Cannot update more than 100 clients at once.");

            return await _clientDAO.BulkUpdateClientStatusAsync(clientIds, isActive);
        }

        public async Task<bool> BulkDeleteClientsAsync(List<Guid> clientIds)
        {
            if (clientIds == null || !clientIds.Any())
                throw new ArgumentException("Client IDs list cannot be null or empty.");

            if (clientIds.Count > 50)
                throw new ArgumentException("Cannot delete more than 50 clients at once.");

            return await _clientDAO.BulkDeleteClientsAsync(clientIds);
        }

        // Business logic methods
        public async Task<string> GenerateUniqueClientCodeAsync(string baseName)
        {
            if (string.IsNullOrWhiteSpace(baseName))
                throw new ArgumentException("Base name cannot be null or empty.");

            // Generate base code from name (first 3 letters + random number)
            var cleanName = Regex.Replace(baseName.ToUpper(), @"[^A-Z0-9]", "");
            var prefix = cleanName.Length >= 3 ? cleanName.Substring(0, 3) : cleanName.PadRight(3, 'X');

            var random = new Random();
            string code;
            int attempts = 0;

            do
            {
                var suffix = random.Next(1000, 9999);
                code = $"{prefix}{suffix}";
                attempts++;

                if (attempts > 100)
                {
                    // Fallback to GUID-based code if too many attempts
                    code = $"{prefix}{Guid.NewGuid().ToString("N")[..6].ToUpper()}";
                    break;
                }
            }
            while (!await IsClientCodeUniqueAsync(code));

            return code;
        }

        public async Task<ClientValidationResult> ValidateClientAsync(Client client, bool isUpdate = false)
        {
            var result = new ClientValidationResult();

            if (client == null)
            {
                result.Errors.Add("Client cannot be null.");
                return result;
            }

            // Validate required fields
            if (string.IsNullOrWhiteSpace(client.Name))
            {
                result.Errors.Add("Client name is required.");
            }
            else if (client.Name.Length > 100)
            {
                result.Errors.Add("Client name cannot exceed 100 characters.");
            }

            if (string.IsNullOrWhiteSpace(client.Code))
            {
                result.Errors.Add("Client code is required.");
            }
            else if (client.Code.Length > 20)
            {
                result.Errors.Add("Client code cannot exceed 20 characters.");
            }
            else
            {
                // Check code uniqueness
                var excludeId = isUpdate ? client.Id : (Guid?)null;
                var isCodeUnique = await IsClientCodeUniqueAsync(client.Code, excludeId);
                if (!isCodeUnique)
                {
                    result.Errors.Add("Client code already exists.");
                }
            }

            // Validate optional email
            if (!string.IsNullOrWhiteSpace(client.Email))
            {
                if (client.Email.Length > 255)
                {
                    result.Errors.Add("Email cannot exceed 255 characters.");
                }
                else if (!IsValidEmail(client.Email))
                {
                    result.Errors.Add("Invalid email format.");
                }
                else
                {
                    // Check email uniqueness
                    var excludeId = isUpdate ? client.Id : (Guid?)null;
                    var isEmailUnique = await IsClientEmailUniqueAsync(client.Email, excludeId);
                    if (!isEmailUnique)
                    {
                        result.Errors.Add("Email already exists.");
                    }
                }
            }

            // Validate optional phone
            if (!string.IsNullOrWhiteSpace(client.Phone) && client.Phone.Length > 50)
            {
                result.Errors.Add("Phone cannot exceed 50 characters.");
            }

            // Validate optional address
            if (!string.IsNullOrWhiteSpace(client.Address) && client.Address.Length > 200)
            {
                result.Errors.Add("Address cannot exceed 200 characters.");
            }

            // Validate optional company name
            if (!string.IsNullOrWhiteSpace(client.CompanyName) && client.CompanyName.Length > 100)
            {
                result.Errors.Add("Company name cannot exceed 100 characters.");
            }

            result.IsValid = !result.Errors.Any();
            return result;
        }

        // Helper methods
        private bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email))
                return false;

            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }
    }

    // Validation result class
    public class ClientValidationResult
    {
        public bool IsValid { get; set; } = true;
        public List<string> Errors { get; set; } = new List<string>();
    }
}