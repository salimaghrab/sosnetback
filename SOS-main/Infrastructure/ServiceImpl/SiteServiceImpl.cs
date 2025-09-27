using Npgsql;
using SOS_main.Models.Domaine;
using SOS_main.Models.IDAO;
using System.Data;

namespace SOS_main.Infrastructure.ServiceImpl
{
    public class SiteServiceImpl : ISiteDAO
    {
        private readonly NpgsqlConnection _connectionDb;

        public SiteServiceImpl()
        {
            _connectionDb = ConnectionDb.GetInstance().GetConnection();
        }

        public async Task<Site> AddSiteAsync(Site site)
        {
            try
            {
                await _connectionDb.OpenAsync();
                site.Id = Guid.NewGuid(); // Generate new ID if not set
                site.CreatedAt = DateTime.UtcNow;
                site.UpdatedAt = DateTime.UtcNow;

                var query = @"INSERT INTO Sites (Id, SiteName, ClientName, Location, CreatedAt, UpdatedAt) 
                             VALUES (@Id, @SiteName, @ClientName, @Location, @CreatedAt, @UpdatedAt);";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", site.Id);
                cmd.Parameters.AddWithValue("@SiteName", site.SiteName);
                cmd.Parameters.AddWithValue("@ClientName", site.ClientName);
                cmd.Parameters.AddWithValue("@Location", site.Location);
                cmd.Parameters.AddWithValue("@CreatedAt", site.CreatedAt);
                cmd.Parameters.AddWithValue("@UpdatedAt", site.UpdatedAt);

                await cmd.ExecuteNonQueryAsync();
                return site;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> DeleteSiteAsync(Guid siteId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "DELETE FROM Sites WHERE Id = @SiteId";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@SiteId", siteId);
                var rows = await cmd.ExecuteNonQueryAsync();
                return rows > 0;
            }
            catch (PostgresException pgEx)
            {
                Console.WriteLine("Postgres error deleting site: " + pgEx.Message);
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error deleting site: " + ex.Message);
                return false;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Site>> GetAllSitesAsync()
        {
            var sites = new List<Site>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, SiteName, ClientName, Location, CreatedAt, UpdatedAt FROM Sites ORDER BY SiteName";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    sites.Add(new Site
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        SiteName = reader.GetString(reader.GetOrdinal("SiteName")),
                        ClientName = reader.GetString(reader.GetOrdinal("ClientName")),
                        Location = reader.GetString(reader.GetOrdinal("Location")),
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
            return sites;
        }

        public async Task<Site?> GetSiteByIdAsync(Guid siteId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, SiteName, ClientName, Location, CreatedAt, UpdatedAt FROM Sites WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", siteId);
                using var reader = await cmd.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return new Site
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        SiteName = reader.GetString(reader.GetOrdinal("SiteName")),
                        ClientName = reader.GetString(reader.GetOrdinal("ClientName")),
                        Location = reader.GetString(reader.GetOrdinal("Location")),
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

        public async Task<Site> UpdateSiteAsync(Site site)
        {
            try
            {
                await _connectionDb.OpenAsync();
                site.UpdatedAt = DateTime.UtcNow;

                var query = @"UPDATE Sites SET SiteName = @SiteName, ClientName = @ClientName, 
                             Location = @Location, UpdatedAt = @UpdatedAt WHERE Id = @Id";

                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@SiteName", site.SiteName);
                cmd.Parameters.AddWithValue("@ClientName", site.ClientName);
                cmd.Parameters.AddWithValue("@Location", site.Location);
                cmd.Parameters.AddWithValue("@UpdatedAt", site.UpdatedAt);
                cmd.Parameters.AddWithValue("@Id", site.Id);

                await cmd.ExecuteNonQueryAsync();
                return site;
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error updating site: " + ex.Message);
                throw;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<bool> SiteExistsAsync(Guid siteId)
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT 1 FROM Sites WHERE Id = @Id";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Id", siteId);
                var result = await cmd.ExecuteScalarAsync();
                return result != null;
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }

        public async Task<List<Site>> FindByClientNameAsync(string clientName)
        {
            var sites = new List<Site>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, SiteName, ClientName, Location, CreatedAt, UpdatedAt FROM Sites WHERE ClientName ILIKE @ClientName ORDER BY SiteName";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@ClientName", $"%{clientName}%");
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    sites.Add(new Site
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        SiteName = reader.GetString(reader.GetOrdinal("SiteName")),
                        ClientName = reader.GetString(reader.GetOrdinal("ClientName")),
                        Location = reader.GetString(reader.GetOrdinal("Location")),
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
            return sites;
        }

        public async Task<List<Site>> FindByLocationAsync(string location)
        {
            var sites = new List<Site>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, SiteName, ClientName, Location, CreatedAt, UpdatedAt FROM Sites WHERE Location ILIKE @Location ORDER BY SiteName";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@Location", $"%{location}%");
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    sites.Add(new Site
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        SiteName = reader.GetString(reader.GetOrdinal("SiteName")),
                        ClientName = reader.GetString(reader.GetOrdinal("ClientName")),
                        Location = reader.GetString(reader.GetOrdinal("Location")),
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
            return sites;
        }

        public async Task<List<Site>> FindBySiteNameAsync(string siteName)
        {
            var sites = new List<Site>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT Id, SiteName, ClientName, Location, CreatedAt, UpdatedAt FROM Sites WHERE SiteName ILIKE @SiteName ORDER BY SiteName";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                cmd.Parameters.AddWithValue("@SiteName", $"%{siteName}%");
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    sites.Add(new Site
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        SiteName = reader.GetString(reader.GetOrdinal("SiteName")),
                        ClientName = reader.GetString(reader.GetOrdinal("ClientName")),
                        Location = reader.GetString(reader.GetOrdinal("Location")),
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
            return sites;
        }

        public async Task<List<Site>> GetSitesWithActiveContractsAsync()
        {
            var sites = new List<Site>();
            try
            {
                await _connectionDb.OpenAsync();
                var query = @"SELECT DISTINCT s.Id, s.SiteName, s.ClientName, s.Location, s.CreatedAt, s.UpdatedAt 
                             FROM Sites s 
                             INNER JOIN Contracts c ON s.Id = c.SiteId 
                             WHERE c.Status = 'Active' 
                             ORDER BY s.SiteName";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                using var reader = await cmd.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    sites.Add(new Site
                    {
                        Id = reader.GetGuid(reader.GetOrdinal("Id")),
                        SiteName = reader.GetString(reader.GetOrdinal("SiteName")),
                        ClientName = reader.GetString(reader.GetOrdinal("ClientName")),
                        Location = reader.GetString(reader.GetOrdinal("Location")),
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
            return sites;
        }

        public async Task<int> GetTotalSitesCountAsync()
        {
            try
            {
                await _connectionDb.OpenAsync();
                var query = "SELECT COUNT(*) FROM Sites";
                using var cmd = new NpgsqlCommand(query, _connectionDb);
                var result = await cmd.ExecuteScalarAsync();
                return Convert.ToInt32(result);
            }
            finally
            {
                if (_connectionDb.State == ConnectionState.Open)
                    await _connectionDb.CloseAsync();
            }
        }
    }
}
