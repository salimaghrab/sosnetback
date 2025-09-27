using Npgsql;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System.Data;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class EmployeeServiceImpl : IEmployeeDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public EmployeeServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task<Employee> GetEmployeeByIdAsync(Guid employeeId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
                    SELECT e.Id, e.Name, e.Nationality, e.DepartmentId,
                           d.TypeDepartment
                    FROM employees e
                    LEFT JOIN departments d ON e.DepartmentId = d.Id
                    WHERE e.Id = @EmployeeId;";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@EmployeeId", employeeId);

                using var reader = await command.ExecuteReaderAsync();
                if (await reader.ReadAsync())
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

                    return employee;
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Employee>> GetAllEmployeesAsync()
        {
            var employees = new List<Employee>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"
                    SELECT
                      e.id              AS ""Id"",
                      e.name            AS ""Name"",
                      e.nationality     AS ""Nationality"",
                      e.departmentid    AS ""DepartmentId"",
                      d.typedepartment  AS ""TypeDepartment""
                    FROM employees e
                    LEFT JOIN departments d ON e.departmentid = d.id
                    ORDER BY e.name;";

                using var command = new NpgsqlCommand(query, _connectionDb);
                using var reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    var employee = new Employee
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.IsDBNull(reader.GetOrdinal("Name")) ? null : reader.GetString(reader.GetOrdinal("Name")),
                        Nationality = reader.IsDBNull(reader.GetOrdinal("Nationality")) ? null : reader.GetString(reader.GetOrdinal("Nationality")),
                        DepartmentId = reader.IsDBNull(reader.GetOrdinal("DepartmentId")) ? Guid.Empty : reader.GetGuid(reader.GetOrdinal("DepartmentId"))
                    };

                    // Add department information if available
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
                    await _connectionDb.CloseAsync();
            }
            return employees;
        }

        public async Task<List<Employee>> GetEmployeesByDepartmentAsync(Guid departmentId)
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
                    WHERE e.DepartmentId = @DepartmentId
                    ORDER BY e.Name;";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@DepartmentId", departmentId);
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
                    await _connectionDb.CloseAsync();
            }
            return employees;
        }

        public async Task AddEmployeeAsync(Employee employee)
        {
            try
            {
                await _connectionDb.OpenAsync();
                // Remove UserId from the insert statement
                var query = @"INSERT INTO employees (Id, Name, Nationality, DepartmentId) 
                              VALUES (@Id, @Name, @Nationality, @DepartmentId);";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Id", employee.Id);
                command.Parameters.AddWithValue("@Name", employee.Name ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Nationality", employee.Nationality ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);

                await command.ExecuteNonQueryAsync();
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> UpdateEmployeeAsync(Employee employee)
        {
            try
            {
                await _connectionDb.OpenAsync();
                // Remove UserId from the update statement
                var query = @"UPDATE employees 
                              SET Name = @Name, Nationality = @Nationality, DepartmentId = @DepartmentId 
                              WHERE Id = @Id;";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@Id", employee.Id);
                command.Parameters.AddWithValue("@Name", employee.Name ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@Nationality", employee.Nationality ?? (object)DBNull.Value);
                command.Parameters.AddWithValue("@DepartmentId", employee.DepartmentId);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error updating employee: {ex.Message}");
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteEmployeeAsync(Guid employeeId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"DELETE FROM employees WHERE Id = @EmployeeId;";

                using var command = new NpgsqlCommand(query, _connectionDb);
                command.Parameters.AddWithValue("@EmployeeId", employeeId);

                var rowsAffected = await command.ExecuteNonQueryAsync();
                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error deleting employee: {ex.Message}");
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        // Add method to get employees without user accounts
        public async Task<List<Employee>> GetEmployeesWithoutAccountAsync()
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
                    WHERE e.Id NOT IN (SELECT EmployeeId FROM users WHERE EmployeeId IS NOT NULL)
                    ORDER BY e.Name;";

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
                    await _connectionDb.CloseAsync();
            }
            return employees;
        }
    }
}