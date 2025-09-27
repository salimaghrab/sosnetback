using SOS_main.Models.IDAO;
using SOS_main.Models.Domaine;
using BCrypt.Net;
using MimeKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.EntityFrameworkCore;

namespace SOS_main.Models.Business
{
    public class GereUser
    {
        private readonly IUserDAO _userDAO;
        private readonly IEmployeeDAO _employeeDAO;
        private readonly IEngineerDAO _engineerDAO;
        private readonly IClientDAO _clientDAO;
        private readonly IDepartmentDAO _departmentDAO;
        public GereUser(IUserDAO userDAO, IEmployeeDAO employeeDAO, IEngineerDAO engineerDAO, IClientDAO clientDAO, IDepartmentDAO departmentDAO)
        {
            _userDAO = userDAO;
            _employeeDAO = employeeDAO;
            _engineerDAO = engineerDAO;
            _clientDAO = clientDAO;
            _departmentDAO = departmentDAO;
        }

        // Core user operations
        public Task<User?> GetUserByEmailAsync(string email)
        {
            return _userDAO.GetUserByEmailAsync(email);
        }

        public Task<User?> GetUserByIdAsync(Guid userId)
        {
            return _userDAO.GetUserByIdAsync(userId);
        }

        public Task<List<User>> GetAllUsersAsync()
        {
            return _userDAO.GetAllUsersAsync();
        }

        public Task<bool> DeleteUserAsync(Guid userId)
        {
            return _userDAO.DeleteUserAsync(userId);
        }

        public Task<bool> UpdateUserAsync(User user)
        {
            return _userDAO.UpdateUserAsync(user);
        }

        // User retrieval by entity type
        public Task<User?> GetUserByEmployeeIdAsync(Guid employeeId)
        {
            return _userDAO.GetUserByEmployeeIdAsync(employeeId);
        }

        public Task<User?> GetUserByEngineerIdAsync(Guid engineerId)
        {
            return _userDAO.GetUserByEngineerIdAsync(engineerId);
        }

        public Task<User?> GetUserByClientIdAsync(Guid clientId)
        {
            return _userDAO.GetUserByClientIdAsync(clientId);
        }

        // Enhanced AddUserAsync method with entity type support
        public async Task AddUserAsync(string email, string password, string role, Guid entityId, string entityType)
        {
            // Validate entity exists
            switch (entityType.ToLower())
            {
                case "employee":
                    var employee = await _employeeDAO.GetEmployeeByIdAsync(entityId);
                    if (employee == null)
                        throw new ArgumentException("Employee not found.");
                    break;
                case "engineer":
                    var engineer = await _engineerDAO.GetEngineerByIdAsync(entityId);
                    if (engineer == null)
                        throw new ArgumentException("Engineer not found.");
                    break;
                case "client":
                    var client = await _clientDAO.GetClientByIdAsync(entityId); // Fixed: was clientId instead of entityId
                    if (client == null)
                        throw new ArgumentException("Client not found.");
                    break;
                default:
                    throw new ArgumentException("Invalid entity type. Must be 'employee', 'engineer', or 'client'.");
            }

            // Create user with hashed password
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role,
                Approved = false, // Requires admin approval
                UserType = char.ToUpper(entityType[0]) + entityType.Substring(1).ToLower() // Proper case: Employee, Engineer, Client
            };

            // Set appropriate entity ID
            switch (entityType.ToLower())
            {
                case "employee":
                    user.EmployeeId = entityId;
                    break;
                case "engineer":
                    user.EngineerId = entityId;
                    break;
                case "client":
                    user.ClientId = entityId;
                    break;
            }

            await _userDAO.AddUserAsync(user);

            // Send welcome email with credentials
            await SendEmailAsync(email, password, user.UserType);
        }
        // Legacy method for backward compatibility
        public async Task AddUserAsync(User user, Guid employeeId)
        {
            var plainPassword = user.PasswordHash;
            user.SetPassword(user.PasswordHash);
            await _userDAO.AddUserAsync(user);
            await _userDAO.AssignEmployeeToUserAsync(user, employeeId);
            await SendEmailAsync(user.Email, plainPassword, "Employee");
        }

        // Entity assignment methods
        public async Task AssignEmployeeToUserAsync(User user, Guid employeeId)
        {
            var employee = await _employeeDAO.GetEmployeeByIdAsync(employeeId);
            if (employee == null)
                throw new ArgumentException("Employee not found.");

            await _userDAO.AssignEmployeeToUserAsync(user, employeeId);
        }

        public async Task AssignEngineerToUserAsync(User user, Guid engineerId)
        {
            var engineer = await _engineerDAO.GetEngineerByIdAsync(engineerId);
            if (engineer == null)
                throw new ArgumentException("Engineer not found.");

            await _userDAO.AssignEngineerToUserAsync(user, engineerId);
        }

        public async Task AssignClientToUserAsync(User user, Guid clientId)
        {
            var client = await _clientDAO.GetClientByIdAsync(clientId);
            if (client == null)
                throw new ArgumentException("Client not found.");

            await _userDAO.AssignClientToUserAsync(user, clientId);
        }

        // Get entities without accounts
        public async Task<List<Employee>> GetEmployeesSansCompteAsync()
        {
            return await _userDAO.GetEmployeesSansCompteAsync();
        }

        public async Task<List<Engineer>> GetEngineersSansCompteAsync()
        {
            return await _userDAO.GetEngineersSansCompteAsync();
        }

        public async Task<List<Client>> GetClientsSansCompteAsync()
        {
            return await _userDAO.GetClientsSansCompteAsync();
        }

        // Get all entities without accounts
        public async Task<object> GetAllEntitiesSansCompteAsync()
        {
            var employees = await GetEmployeesSansCompteAsync();
            var engineers = await GetEngineersSansCompteAsync();
            var clients = await GetClientsSansCompteAsync();

            return new
            {
                employees,
                engineers,
                clients
            };
        }

        // User approval management
        public async Task ToggleUserApprovalAsync(Guid userId)
        {
            await _userDAO.ToggleUserApprovalAsync(userId);
        }

        // Authentication
        public async Task<bool> AuthenticateAsync(string email, string password)
        {
            var user = await _userDAO.GetUserByEmailAsync(email);
            if (user == null || !BCrypt.Net.BCrypt.Verify(password, user.PasswordHash) || !user.Approved)
            {
                return false;
            }
            return true;
        }

        // Email service
        private async Task SendEmailAsync(string toEmail, string password, string entityType)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("SOS Dashboard", "salimaghrab661@gmail.com"));
            message.To.Add(new MailboxAddress("", toEmail));
            message.Subject = "Welcome to SOS Dashboard - Account Created";

            message.Body = new TextPart("plain")
            {
                Text = $"Welcome to SOS Dashboard!\n\n" +
                       $"Your account has been created successfully as a {entityType}.\n" +
                       $"Your login credentials are:\n" +
                       $"Email: {toEmail}\n" +
                       $"Temporary Password: {password}\n\n" +
                       $"Please note that your account requires administrator approval before you can log in.\n" +
                       $"You will be notified once your account is approved.\n\n" +
                       $"For security reasons, please change your password after your first login.\n\n" +
                       $"Thank you for joining SOS Dashboard!"
            };

            using var client = new SmtpClient();
            client.ServerCertificateValidationCallback = (s, c, h, e) => true;
            await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync("salimaghrab661@gmail.com", "yadv zosg rfaa cqoj");
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }

        // Helper method for password validation
        public bool ValidatePassword(string password)
        {
            // Add password validation rules here
            return !string.IsNullOrEmpty(password) && password.Length >= 6;
        }

        // Helper method for email validation
        public bool ValidateEmail(string email)
        {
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

        public async Task<Guid> RegisterUserWithEntityAsync(string email, string password, string role,
                                                                string entityType, EntityRegistrationData entityData)
        {
            // Validate email doesn't exist
            var existingUser = await _userDAO.GetUserByEmailAsync(email);
            if (existingUser != null)
                throw new InvalidOperationException("User with this email already exists.");

            Guid entityId;

            // Create the appropriate entity based on type
            switch (entityType.ToLower())
            {
                case "employee":
                    entityId = await CreateEmployeeAsync(entityData);
                    break;
                case "engineer":
                    entityId = await CreateEngineerAsync(entityData);
                    break;
                case "client":
                    entityId = await CreateClientAsync(entityData);
                    break;
                default:
                    throw new ArgumentException("Invalid entity type. Must be 'employee', 'engineer', or 'client'.");
            }

            // Create user with entity association
            var user = new User
            {
                Id = Guid.NewGuid(),
                Email = email,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(password),
                Role = role,
                Approved = false, // Requires admin approval
                UserType = char.ToUpper(entityType[0]) + entityType.Substring(1).ToLower()
            };

            // Set appropriate entity ID
            switch (entityType.ToLower())
            {
                case "employee":
                    user.EmployeeId = entityId;
                    break;
                case "engineer":
                    user.EngineerId = entityId;
                    break;
                case "client":
                    user.ClientId = entityId;
                    break;
            }

            await _userDAO.AddUserAsync(user);

            // Send welcome email
            await SendWelcomeEmailAsync(email, password, user.UserType, entityData.Name);

            return user.Id;
        }
        private async Task<Guid> CreateEmployeeAsync(EntityRegistrationData data)
        {
            // Validate department exists
            var department = await _departmentDAO.GetDepartmentByIdAsync(Guid.Parse(data.DepartmentId));
            if (department == null)
                throw new ArgumentException("Department not found.");

            var employee = new Employee
            {
                Id = Guid.NewGuid(),
                Name = data.Name,
                Nationality = data.Nationality,
                DepartmentId = Guid.Parse(data.DepartmentId)
            };

            await _employeeDAO.AddEmployeeAsync(employee);
            return employee.Id;
        }

        // Create Engineer entity
        private async Task<Guid> CreateEngineerAsync(EntityRegistrationData data)
        {
            // Check if code already exists
            var existingEngineer = await _engineerDAO.GetEngineerByCodeAsync(data.Code);
            if (existingEngineer != null)
                throw new InvalidOperationException("Engineer with this code already exists.");

            var engineer = new Engineer
            {
                Id = Guid.NewGuid(),
                Name = data.Name,
                Code = data.Code,
                Email = data.Email,
                Phone = data.Phone,
                Specializations = data.Specializations,
                IsAvailable = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _engineerDAO.AddEngineerAsync(engineer);
            return engineer.Id;
        }
        public async Task<List<Department>> GetDepartmentsAsync()
        {
            return await _departmentDAO.GetAllDepartmentsAsync();
        }
        // Create Client entity
        private async Task<Guid> CreateClientAsync(EntityRegistrationData data)
        {
            // Check if code already exists
            var existingClient = await _clientDAO.GetClientByCodeAsync(data.Code);
            if (existingClient != null)
                throw new InvalidOperationException("Client with this code already exists.");

            var client = new Client
            {
                Id = Guid.NewGuid(),
                Name = data.Name,
                Code = data.Code,
                Email = data.Email,
                Phone = data.Phone,
                Address = data.Address,
                CompanyName = data.CompanyName,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            await _clientDAO.AddClientAsync(client);
            return client.Id;
        }
        private async Task SendWelcomeEmailAsync(string toEmail, string password, string entityType, string name)
        {
            var message = new MimeMessage();
            message.From.Add(new MailboxAddress("SOS Dashboard", "salimaghrab661@gmail.com"));
            message.To.Add(new MailboxAddress(name, toEmail));
            message.Subject = "Bienvenue sur SOS Dashboard - Compte créé";

            var htmlBody = $@"
                <html>
                <body style='font-family: Arial, sans-serif; line-height: 1.6; color: #333;'>
                    <div style='max-width: 600px; margin: 0 auto; padding: 20px;'>
                        <h2 style='color: #2563eb; border-bottom: 2px solid #2563eb; padding-bottom: 10px;'>
                            Bienvenue sur SOS Dashboard !
                        </h2>
                        
                        <p>Bonjour <strong>{name}</strong>,</p>
                        
                        <p>Votre compte a été créé avec succès en tant que <strong>{entityType}</strong>.</p>
                        
                        <div style='background-color: #f8fafc; padding: 15px; border-left: 4px solid #2563eb; margin: 20px 0;'>
                            <h3 style='margin-top: 0; color: #1e40af;'>Vos informations de connexion :</h3>
                            <p><strong>Email :</strong> {toEmail}</p>
                            <p><strong>Mot de passe temporaire :</strong> {password}</p>
                        </div>
                        
                        <div style='background-color: #fef3c7; padding: 15px; border-left: 4px solid #f59e0b; margin: 20px 0;'>
                            <p style='margin: 0;'><strong>Important :</strong> Votre compte nécessite une approbation d'administrateur avant que vous puissiez vous connecter. Vous serez notifié une fois votre compte approuvé.</p>
                        </div>
                        
                        <p>Pour des raisons de sécurité, veuillez changer votre mot de passe lors de votre première connexion.</p>
                        
                        <p>Merci de rejoindre SOS Dashboard !</p>
                        
                        <div style='margin-top: 30px; padding-top: 20px; border-top: 1px solid #e5e7eb; font-size: 12px; color: #6b7280;'>
                            <p>Cet email a été envoyé automatiquement, merci de ne pas y répondre.</p>
                        </div>
                    </div>
                </body>
                </html>";

            message.Body = new TextPart("html") { Text = htmlBody };

            using var client = new SmtpClient();
            client.ServerCertificateValidationCallback = (s, c, h, e) => true;
            await client.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
            await client.AuthenticateAsync("salimaghrab661@gmail.com", "yadv zosg rfaa cqoj");
            await client.SendAsync(message);
            await client.DisconnectAsync(true);
        }
        public class EntityRegistrationData
        {
            public string Name { get; set; } = string.Empty;
            public string Code { get; set; } = string.Empty;
            public string Email { get; set; } = string.Empty;
            public string Phone { get; set; } = string.Empty;

            // Employee specific
            public string Nationality { get; set; } = string.Empty;
            public string DepartmentId { get; set; } = string.Empty;

            // Engineer specific
            public string Specializations { get; set; } = string.Empty;

            // Client specific
            public string Address { get; set; } = string.Empty;
            public string CompanyName { get; set; } = string.Empty;
        }
    }
}