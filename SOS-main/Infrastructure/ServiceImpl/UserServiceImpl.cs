using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using SOS_main.Infrastructure;
using Npgsql;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class UserServiceImpl : IUserDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public UserServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task AddUserAsync(User user)
        {
            try
            {
                await _connectionDb.OpenAsync();

                // Updated query to include UserType and all entity IDs
                var query = @"INSERT INTO users (Id, Email, PasswordHash, Role, Approved, UserType, EmployeeId, EngineerId, ClientId) 
                      VALUES (@Id, @Email, @PasswordHash, @Role, @Approved, @UserType, @EmployeeId, @EngineerId, @ClientId);";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Id", user.Id);
                command.Parameters.AddWithValue("@Email", user.Email);
                command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                command.Parameters.AddWithValue("@Role", user.Role ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Approved", user.Approved);
                command.Parameters.AddWithValue("@UserType", user.UserType ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@EmployeeId", user.EmployeeId ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@EngineerId", user.EngineerId ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@ClientId", user.ClientId ?? (object)DBNull.Value);

                await command.ExecuteNonQueryAsync();
            }
            finally
            {
                await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteUserAsync(Guid userId)
        {
            await using var connection = ConnectionDb.GetInstance().GetConnection();
            await connection.OpenAsync();

            try
            {
                var query = "DELETE FROM users WHERE Id = @UserId";
                await using var command = new NpgsqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserId", userId);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting user: {ex.Message}");
                return false;
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
                    SELECT u.Id, u.Email, u.PasswordHash, u.Role, u.Approved, 
                           u.UserType, u.EmployeeId, u.EngineerId, u.ClientId,
                           e.Name as EmployeeName, e.Nationality, e.DepartmentId,
                           d.TypeDepartment,
                           eng.Name as EngineerName, eng.Code as EngineerCode, 
                           eng.Email as EngineerEmail, eng.Phone as EngineerPhone,
                           eng.Specializations, eng.IsAvailable,
                           c.Name as ClientName, c.Code as ClientCode,
                           c.Email as ClientEmail, c.Phone as ClientPhone,
                           c.Address as ClientAddress, c.CompanyName
                    FROM users u
                    LEFT JOIN employees e ON u.EmployeeId = e.Id
                    LEFT JOIN departments d ON e.DepartmentId = d.Id
                    LEFT JOIN engineers eng ON u.EngineerId = eng.Id
                    LEFT JOIN clients c ON u.ClientId = c.Id
                    WHERE u.Email = @Email;";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Email", email);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapUserFromReader(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<User?> GetUserByIdAsync(Guid userId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
                    SELECT u.Id, u.Email, u.PasswordHash, u.Role, u.Approved, 
                           u.UserType, u.EmployeeId, u.EngineerId, u.ClientId,
                           e.Name as EmployeeName, e.Nationality, e.DepartmentId,
                           d.TypeDepartment,
                           eng.Name as EngineerName, eng.Code as EngineerCode, 
                           eng.Email as EngineerEmail, eng.Phone as EngineerPhone,
                           eng.Specializations, eng.IsAvailable,
                           c.Name as ClientName, c.Code as ClientCode,
                           c.Email as ClientEmail, c.Phone as ClientPhone,
                           c.Address as ClientAddress, c.CompanyName
                    FROM users u
                    LEFT JOIN employees e ON u.EmployeeId = e.Id
                    LEFT JOIN departments d ON e.DepartmentId = d.Id
                    LEFT JOIN engineers eng ON u.EngineerId = eng.Id
                    LEFT JOIN clients c ON u.ClientId = c.Id
                    WHERE u.Id = @UserId;";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@UserId", userId);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapUserFromReader(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<User?> GetUserByEmployeeIdAsync(Guid employeeId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
                    SELECT u.Id, u.Email, u.PasswordHash, u.Role, u.Approved, 
                           u.UserType, u.EmployeeId, u.EngineerId, u.ClientId,
                           e.Name as EmployeeName, e.Nationality, e.DepartmentId,
                           d.TypeDepartment
                    FROM users u
                    INNER JOIN employees e ON u.EmployeeId = e.Id
                    LEFT JOIN departments d ON e.DepartmentId = d.Id
                    WHERE e.Id = @EmployeeId;";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@EmployeeId", employeeId);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapUserFromReader(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<User?> GetUserByEngineerIdAsync(Guid engineerId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
                    SELECT u.Id, u.Email, u.PasswordHash, u.Role, u.Approved, 
                           u.UserType, u.EmployeeId, u.EngineerId, u.ClientId,
                           eng.Name as EngineerName, eng.Code as EngineerCode, 
                           eng.Email as EngineerEmail, eng.Phone as EngineerPhone,
                           eng.Specializations, eng.IsAvailable
                    FROM users u
                    INNER JOIN engineers eng ON u.EngineerId = eng.Id
                    WHERE eng.Id = @EngineerId;";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@EngineerId", engineerId);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapUserFromReader(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<User?> GetUserByClientIdAsync(Guid clientId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
                    SELECT u.Id, u.Email, u.PasswordHash, u.Role, u.Approved, 
                           u.UserType, u.EmployeeId, u.EngineerId, u.ClientId,
                           c.Name as ClientName, c.Code as ClientCode,
                           c.Email as ClientEmail, c.Phone as ClientPhone,
                           c.Address as ClientAddress, c.CompanyName
                    FROM users u
                    INNER JOIN clients c ON u.ClientId = c.Id
                    WHERE c.Id = @ClientId;";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@ClientId", clientId);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return MapUserFromReader(reader);
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            var users = new List<User>();

            try
            {
                await _connectionDb.OpenAsync();

                var query = @"
                    SELECT u.Id, u.Email, u.Role, u.Approved, 
       u.UserType, u.EmployeeId, u.EngineerId, u.ClientId,
       e.Name as EmployeeName, e.Nationality, e.DepartmentId,
       d.TypeDepartment,
       eng.Name as EngineerName, eng.Code as EngineerCode,
       eng.Email as EngineerEmail, eng.Phone as EngineerPhone,
       eng.Specializations, eng.IsAvailable,
       c.Name as ClientName, c.Code as ClientCode,
       c.Email as ClientEmail, c.Phone as ClientPhone,
       c.Address as ClientAddress, c.CompanyName
                    FROM users u
                    LEFT JOIN employees e ON u.EmployeeId = e.Id
                    LEFT JOIN departments d ON e.DepartmentId = d.Id
                    LEFT JOIN engineers eng ON u.EngineerId = eng.Id
                    LEFT JOIN clients c ON u.ClientId = c.Id";

                using var command = new NpgsqlCommand(query, _connectionDb);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    users.Add(MapUserFromReader(reader, includePassword: false));
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }

            return users;
        }

        public async Task AssignEmployeeToUserAsync(User user, Guid employeeId)
        {
            try
            {
                await _connectionDb.OpenAsync();

                // First add the user if it's a new user
                if (user.Id == Guid.Empty)
                {
                    user.Id = Guid.NewGuid();
                }

                // Check if user exists
                var checkQuery = "SELECT COUNT(*) FROM users WHERE Id = @UserId";
                using var checkCommand = new NpgsqlCommand(checkQuery, _connectionDb);
                checkCommand.Parameters.AddWithValue("@UserId", user.Id);
                var exists = (long)await checkCommand.ExecuteScalarAsync() > 0;

                if (!exists)
                {
                    // Insert new user with employee assignment
                    user.EmployeeId = employeeId;
                    user.UserType = "Employee";
                    await AddUserAsync(user);
                }
                else
                {
                    // Update existing user
                    var query = @"UPDATE users 
                                  SET EmployeeId = @EmployeeId, 
                                      UserType = 'Employee',
                                      EngineerId = NULL,
                                      ClientId = NULL
                                  WHERE Id = @UserId;";

                    using var command = new NpgsqlCommand(query, _connectionDb);
                    command.Parameters.AddWithValue("@UserId", user.Id);
                    command.Parameters.AddWithValue("@EmployeeId", employeeId);

                    var rowsAffected = await command.ExecuteNonQueryAsync();
                    if (rowsAffected == 0)
                    {
                        throw new Exception("User not found or no rows updated.");
                    }
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task AssignEngineerToUserAsync(User user, Guid engineerId)
        {
            try
            {
                await _connectionDb.OpenAsync();

                // First add the user if it's a new user
                if (user.Id == Guid.Empty)
                {
                    user.Id = Guid.NewGuid();
                }

                // Check if user exists
                var checkQuery = "SELECT COUNT(*) FROM users WHERE Id = @UserId";
                using var checkCommand = new NpgsqlCommand(checkQuery, _connectionDb);
                checkCommand.Parameters.AddWithValue("@UserId", user.Id);
                var exists = (long)await checkCommand.ExecuteScalarAsync() > 0;

                if (!exists)
                {
                    // Insert new user with engineer assignment
                    user.EngineerId = engineerId;
                    user.UserType = "Engineer";
                    await AddUserAsync(user);
                }
                else
                {
                    // Update existing user
                    var query = @"UPDATE users 
                                  SET EngineerId = @EngineerId, 
                                      UserType = 'Engineer',
                                      EmployeeId = NULL,
                                      ClientId = NULL
                                  WHERE Id = @UserId;";

                    using var command = new NpgsqlCommand(query, _connectionDb);
                    command.Parameters.AddWithValue("@UserId", user.Id);
                    command.Parameters.AddWithValue("@EngineerId", engineerId);

                    var rowsAffected = await command.ExecuteNonQueryAsync();
                    if (rowsAffected == 0)
                    {
                        throw new Exception("User not found or no rows updated.");
                    }
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task AssignClientToUserAsync(User user, Guid clientId)
        {
            try
            {
                await _connectionDb.OpenAsync();

                // First add the user if it's a new user
                if (user.Id == Guid.Empty)
                {
                    user.Id = Guid.NewGuid();
                }

                // Check if user exists
                var checkQuery = "SELECT COUNT(*) FROM users WHERE Id = @UserId";
                using var checkCommand = new NpgsqlCommand(checkQuery, _connectionDb);
                checkCommand.Parameters.AddWithValue("@UserId", user.Id);
                var exists = (long)await checkCommand.ExecuteScalarAsync() > 0;

                if (!exists)
                {
                    // Insert new user with client assignment
                    user.ClientId = clientId;
                    user.UserType = "Client";
                    await AddUserAsync(user);
                }
                else
                {
                    // Update existing user
                    var query = @"UPDATE users 
                                  SET ClientId = @ClientId, 
                                      UserType = 'Client',
                                      EmployeeId = NULL,
                                      EngineerId = NULL
                                  WHERE Id = @UserId;";

                    using var command = new NpgsqlCommand(query, _connectionDb);
                    command.Parameters.AddWithValue("@UserId", user.Id);
                    command.Parameters.AddWithValue("@ClientId", clientId);

                    var rowsAffected = await command.ExecuteNonQueryAsync();
                    if (rowsAffected == 0)
                    {
                        throw new Exception("User not found or no rows updated.");
                    }
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        public async Task<List<Employee>> GetEmployeesSansCompteAsync()
        {
            var employees = new List<Employee>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
                    SELECT e.Id, e.Name, e.Nationality, e.DepartmentId,
                           d.TypeDepartment
                    FROM employees e
                    LEFT JOIN departments d ON e.DepartmentId = d.Id
                    WHERE e.Id NOT IN (SELECT EmployeeId FROM users WHERE EmployeeId IS NOT NULL);";

                using var command = new NpgsqlCommand(query, _connectionDb);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var employee = new Employee
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader.GetString(reader.GetOrdinal("Name")),
                        Nationality = reader.IsDBNull(reader.GetOrdinal("Nationality")) ? null : reader.GetString(reader.GetOrdinal("Nationality")),
                        DepartmentId = reader.GetGuid(reader.GetOrdinal("DepartmentId"))
                    };

                    if (!reader.IsDBNull(reader.GetOrdinal("TypeDepartment")))
                    {
                        employee.Department = new Department
                        {
                            Id = employee.DepartmentId,
                            TypeDepartment = reader.GetString(reader.GetOrdinal("TypeDepartment"))
                        };
                    }

                    employees.Add(employee);
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
            return employees;
        }

        public async Task<List<Engineer>> GetEngineersSansCompteAsync()
        {
            var engineers = new List<Engineer>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
                    SELECT e.Id, e.Name, e.Code, e.Email, e.Phone, 
                           e.Specializations, e.IsAvailable, e.IsActive
                    FROM engineers e
                    WHERE e.Id NOT IN (SELECT EngineerId FROM users WHERE EngineerId IS NOT NULL);";

                using var command = new NpgsqlCommand(query, _connectionDb);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    engineers.Add(new Engineer
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                        Specializations = reader.IsDBNull(reader.GetOrdinal("Specializations")) ? null : reader.GetString(reader.GetOrdinal("Specializations")),
                        IsAvailable = reader.GetBoolean(reader.GetOrdinal("IsAvailable")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    });
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
            return engineers;
        }

        public async Task<List<Client>> GetClientsSansCompteAsync()
        {
            var clients = new List<Client>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
                    SELECT c.Id, c.Name, c.Code, c.Email, c.Phone, 
                           c.Address, c.CompanyName, c.IsActive
                    FROM clients c
                    WHERE c.Id NOT IN (SELECT ClientId FROM users WHERE ClientId IS NOT NULL);";

                using var command = new NpgsqlCommand(query, _connectionDb);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    clients.Add(new Client
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Code = reader.GetString(reader.GetOrdinal("Code")),
                        Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null : reader.GetString(reader.GetOrdinal("Email")),
                        Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null : reader.GetString(reader.GetOrdinal("Phone")),
                        Address = reader.IsDBNull(reader.GetOrdinal("Address")) ? null : reader.GetString(reader.GetOrdinal("Address")),
                        CompanyName = reader.IsDBNull(reader.GetOrdinal("CompanyName")) ? null : reader.GetString(reader.GetOrdinal("CompanyName")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
                    });
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
            return clients;
        }

        public async Task ToggleUserApprovalAsync(Guid userId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"UPDATE users SET Approved = NOT Approved WHERE Id = @UserId;";
                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@UserId", userId);
                await command.ExecuteNonQueryAsync();
            }
            finally
            {
                await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> UpdateUserAsync(User user)
        {
            try
            {
                await _connectionDb.OpenAsync();
                using var transaction = await _connectionDb.BeginTransactionAsync();

                var updateUserQuery = @"
                    UPDATE users 
                    SET Email = @Email, 
                        Role = @Role, 
                        Approved = @Approved, 
                        UserType = @UserType,
                        EmployeeId = @EmployeeId,
                        EngineerId = @EngineerId,
                        ClientId = @ClientId
                    WHERE Id = @UserId";

                using var updateUserCommand = new NpgsqlCommand(updateUserQuery, _connectionDb, transaction);
                updateUserCommand.Parameters.AddWithValue("@Email", user.Email);
                updateUserCommand.Parameters.AddWithValue("@Role", user.Role ?? (object)DBNull.Value);
                updateUserCommand.Parameters.AddWithValue("@Approved", user.Approved);
                updateUserCommand.Parameters.AddWithValue("@UserType", user.UserType ?? (object)DBNull.Value);
                updateUserCommand.Parameters.AddWithValue("@EmployeeId", user.EmployeeId ?? (object)DBNull.Value);
                updateUserCommand.Parameters.AddWithValue("@EngineerId", user.EngineerId ?? (object)DBNull.Value);
                updateUserCommand.Parameters.AddWithValue("@ClientId", user.ClientId ?? (object)DBNull.Value);
                updateUserCommand.Parameters.AddWithValue("@UserId", user.Id);

                await updateUserCommand.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating user: " + ex.Message);
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                {
                    await _connectionDb.CloseAsync();
                }
            }
        }

        // Helper method to map user from database reader
        private User MapUserFromReader(NpgsqlDataReader reader, bool includePassword = true)
        {
            var user = new User
            {
                Id = reader.GetGuid(reader.GetOrdinal("Id")),
                Email = reader.GetString(reader.GetOrdinal("Email")),
                Role = reader.IsDBNull(reader.GetOrdinal("Role")) ? null : reader.GetString(reader.GetOrdinal("Role")),
                Approved = reader.GetBoolean(reader.GetOrdinal("Approved")),
                UserType = reader.IsDBNull(reader.GetOrdinal("UserType")) ? null : reader.GetString(reader.GetOrdinal("UserType")),
                EmployeeId = reader.IsDBNull(reader.GetOrdinal("EmployeeId")) ? null : reader.GetGuid(reader.GetOrdinal("EmployeeId")),
                EngineerId = reader.IsDBNull(reader.GetOrdinal("EngineerId")) ? null : reader.GetGuid(reader.GetOrdinal("EngineerId")),
                ClientId = reader.IsDBNull(reader.GetOrdinal("ClientId")) ? null : reader.GetGuid(reader.GetOrdinal("ClientId"))
            };

            if (includePassword && !reader.IsDBNull(reader.GetOrdinal("PasswordHash")))
            {
                user.PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash"));
            }

            // Map Employee if exists
            if (user.EmployeeId.HasValue && HasColumn(reader, "EmployeeName") && !reader.IsDBNull(reader.GetOrdinal("EmployeeName")))
            {
                user.Employee = new Employee
                {
                    Id = user.EmployeeId.Value,
                    Name = reader.GetString(reader.GetOrdinal("EmployeeName")),
                    Nationality = reader.IsDBNull(reader.GetOrdinal("Nationality")) ? null : reader.GetString(reader.GetOrdinal("Nationality")),
                    DepartmentId = reader.IsDBNull(reader.GetOrdinal("DepartmentId")) ? Guid.Empty : reader.GetGuid(reader.GetOrdinal("DepartmentId"))
                };

                if (HasColumn(reader, "TypeDepartment") && !reader.IsDBNull(reader.GetOrdinal("DepartmentId")))
                {
                    user.Employee.Department = new Department
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("DepartmentId")),
                        TypeDepartment = reader.GetString(reader.GetOrdinal("TypeDepartment"))
                    };
                }
            }

            // Map Engineer if exists
            if (user.EngineerId.HasValue && HasColumn(reader, "EngineerName") && !reader.IsDBNull(reader.GetOrdinal("EngineerName")))
            {
                user.Engineer = new Engineer
                {
                    Id = user.EngineerId.Value,
                    Name = reader.GetString(reader.GetOrdinal("EngineerName")),
                    Code = reader.IsDBNull(reader.GetOrdinal("EngineerCode")) ? null : reader.GetString(reader.GetOrdinal("EngineerCode")),
                    Email = reader.IsDBNull(reader.GetOrdinal("EngineerEmail")) ? null : reader.GetString(reader.GetOrdinal("EngineerEmail")),
                    Phone = reader.IsDBNull(reader.GetOrdinal("EngineerPhone")) ? null : reader.GetString(reader.GetOrdinal("EngineerPhone"))
                };

                if (HasColumn(reader, "Specializations"))
                {
                    user.Engineer.Specializations = reader.IsDBNull(reader.GetOrdinal("Specializations"))
                        ? null : reader.GetString(reader.GetOrdinal("Specializations"));
                }

                if (HasColumn(reader, "IsAvailable"))
                {
                    user.Engineer.IsAvailable = reader.GetBoolean(reader.GetOrdinal("IsAvailable"));
                }
            }

            // Map Client if exists
            if (user.ClientId.HasValue && HasColumn(reader, "ClientName") && !reader.IsDBNull(reader.GetOrdinal("ClientName")))
            {
                user.Client = new Client
                {
                    Id = user.ClientId.Value,
                    Name = reader.GetString(reader.GetOrdinal("ClientName")),
                    Code = reader.IsDBNull(reader.GetOrdinal("ClientCode")) ? null : reader.GetString(reader.GetOrdinal("ClientCode")),
                    CompanyName = reader.IsDBNull(reader.GetOrdinal("CompanyName")) ? null : reader.GetString(reader.GetOrdinal("CompanyName"))
                };

                if (HasColumn(reader, "ClientEmail"))
                {
                    user.Client.Email = reader.IsDBNull(reader.GetOrdinal("ClientEmail"))
                        ? null : reader.GetString(reader.GetOrdinal("ClientEmail"));
                }

                if (HasColumn(reader, "ClientPhone"))
                {
                    user.Client.Phone = reader.IsDBNull(reader.GetOrdinal("ClientPhone"))
                        ? null : reader.GetString(reader.GetOrdinal("ClientPhone"));
                }

                if (HasColumn(reader, "ClientAddress"))
                {
                    user.Client.Address = reader.IsDBNull(reader.GetOrdinal("ClientAddress"))
                        ? null : reader.GetString(reader.GetOrdinal("ClientAddress"));
                }
            }

            return user;
        }

        private bool HasColumn(NpgsqlDataReader reader, string columnName)
        {
            try
            {
                reader.GetOrdinal(columnName);
                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}