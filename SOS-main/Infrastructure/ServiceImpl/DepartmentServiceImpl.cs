using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using Npgsql;
using SOS_main.Infrastructure;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class DepartmentServiceImpl : IDepartmentDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public DepartmentServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task AddDepartmentAsync(Department department)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"INSERT INTO departments (Id, TypeDepartment) VALUES (@Id, @TypeDepartment);";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", department.Id);
                cmd.Parameters.AddWithValue("@TypeDepartment", department.TypeDepartment ?? (object)DBNull.Value);
                await cmd.ExecuteNonQueryAsync();
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteDepartmentAsync(Guid departmentId)
        {
            await using var connection = ConnectionDb.GetInstance().GetConnection();
            await connection.OpenAsync();
            await using var transaction = await connection.BeginTransactionAsync();
            try
            {
                // Optionally, you might want to reassign or delete employees belonging to this department.
                // Here we just delete the department if no FK prevents it (or rely on cascade).
                var query = "DELETE FROM departments WHERE Id = @DepartmentId";
                await using var cmd = new NpgsqlCommand(query, connection, transaction);
                cmd.Parameters.AddWithValue("@DepartmentId", departmentId);
                var rows = await cmd.ExecuteNonQueryAsync();
                await transaction.CommitAsync();
                return rows > 0;
            }
            catch (PostgresException pgEx)
            {
                await transaction.RollbackAsync();
                Console.WriteLine("Postgres error deleting department: " + pgEx.Message);
                return false;
            }
            catch (Exception ex)
            {
                await transaction.RollbackAsync();
                Console.WriteLine("Error deleting department: " + ex.Message);
                return false;
            }
            finally
            {
                await connection.CloseAsync();
            }
        }

        public async Task<List<Department>> GetAllDepartmentsAsync()
        {
            var departments = new List<Department>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, TypeDepartment FROM departments";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();
                while (await reader.ReadAsync())
                {
                    departments.Add(new Department
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        TypeDepartment = reader.IsDBNull(reader.GetOrdinal("TypeDepartment")) ? null : reader.GetString(reader.GetOrdinal("TypeDepartment"))
                    });
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return departments;
        }

        public async Task<Department> GetDepartmentByIdAsync(Guid departmentId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, TypeDepartment FROM departments WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", departmentId);
                using var reader = await cmd.ExecuteReaderAsync();
                if (await reader.ReadAsync())
                {
                    return new Department
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        TypeDepartment = reader.IsDBNull(reader.GetOrdinal("TypeDepartment")) ? null : reader.GetString(reader.GetOrdinal("TypeDepartment"))
                    };
                }
                return null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> UpdateDepartmentAsync(Department department)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "UPDATE departments SET TypeDepartment = @TypeDepartment WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@TypeDepartment", department.TypeDepartment ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Id", department.Id);
                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating department: " + ex.Message);
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DepartmentExistsAsync(Guid departmentId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT 1 FROM departments WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", departmentId);
                var result = await cmd.ExecuteScalarAsync();
                return result != null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }
    }
}
