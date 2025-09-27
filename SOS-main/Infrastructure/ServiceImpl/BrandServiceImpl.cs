using Npgsql;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System.Data;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class BrandServiceImpl : IBrandDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public BrandServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task<Brand> AddBrandAsync(Brand brand)
        {
            try
            {
                await _connectionDb.OpenAsync();
                brand.Id = Guid.NewGuid();
                brand.CreatedAt = DateTime.UtcNow;
                brand.UpdatedAt = DateTime.UtcNow;

                var query = @"INSERT INTO Brands (Id, Name, Category, IsActive, Notes, CreatedAt, UpdatedAt) 
                             VALUES (@Id, @Name, @Category, @IsActive, @Notes, @CreatedAt, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", brand.Id);
                cmd.Parameters.AddWithValue("@Name", brand.Name);
                cmd.Parameters.AddWithValue("@Category", (object?)brand.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", brand.IsActive);
                cmd.Parameters.AddWithValue("@Notes", (object?)brand.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@CreatedAt", brand.CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedAt", brand.UpdatedAt);

                await cmd.ExecuteNonQueryAsync();
                return brand;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteBrandAsync(Guid brandId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "DELETE FROM Brands WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", brandId);
                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting brand: " + ex.Message);
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Brand>> GetAllBrandsAsync()
        {
            var brands = new List<Brand>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Category, IsActive, Notes, CreatedAt, UpdatedAt FROM Brands ORDER BY Name";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    brands.Add(new Brand
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                    });
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return brands;
        }

        public async Task<Brand?> GetBrandByIdAsync(Guid brandId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Category, IsActive, Notes, CreatedAt, UpdatedAt FROM Brands WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", brandId);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new Brand
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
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

        public async Task<Brand?> GetBrandByNameAsync(string name)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Category, IsActive, Notes, CreatedAt, UpdatedAt FROM Brands WHERE Name = @Name";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Name", name);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new Brand
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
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

        public async Task<Brand> UpdateBrandAsync(Brand brand)
        {
            try
            {
                await _connectionDb.OpenAsync();
                brand.UpdatedAt = DateTime.UtcNow;

                var query = @"UPDATE Brands SET Name = @Name, Category = @Category, IsActive = @IsActive, 
                             Notes = @Notes, UpdatedAt = @UpdatedAt WHERE Id = @Id";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Name", brand.Name);
                cmd.Parameters.AddWithValue("@Category", (object?)brand.Category ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", brand.IsActive);
                cmd.Parameters.AddWithValue("@Notes", (object?)brand.Notes ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@UpdatedAt", brand.UpdatedAt);
                cmd.Parameters.AddWithValue("@Id", brand.Id);

                await cmd.ExecuteNonQueryAsync();
                return brand;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> BrandExistsAsync(Guid brandId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT 1 FROM Brands WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", brandId);
                var result = await cmd.ExecuteScalarAsync();
                return result != null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> BrandNameExistsAsync(string name)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT 1 FROM Brands WHERE Name = @Name";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Name", name);
                var result = await cmd.ExecuteScalarAsync();
                return result != null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Brand>> GetActiveBrandsAsync()
        {
            var brands = new List<Brand>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Category, IsActive, Notes, CreatedAt, UpdatedAt FROM Brands WHERE IsActive = true ORDER BY Name";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    brands.Add(new Brand
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                    });
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return brands;
        }

        public async Task<List<Brand>> GetBrandsByCategoryAsync(string category)
        {
            var brands = new List<Brand>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, Name, Category, IsActive, Notes, CreatedAt, UpdatedAt FROM Brands WHERE Category = @Category ORDER BY Name";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Category", category);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    brands.Add(new Brand
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        Name = reader.GetString(reader.GetOrdinal("Name")),
                        Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? null : reader.GetString(reader.GetOrdinal("Category")),
                        IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive")),
                        Notes = reader.IsDBNull(reader.GetOrdinal("Notes")) ? null : reader.GetString(reader.GetOrdinal("Notes")),
                        CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                        UpdatedAt = reader.GetDateTime(reader.GetOrdinal("UpdatedAt"))
                    });
                }
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
            return brands;
        }
    }
}