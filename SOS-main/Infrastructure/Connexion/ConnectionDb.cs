using Npgsql;
using System.Data;

namespace SOS_main.Infrastructure
{
    public class ConnectionDb
    {
        private static ConnectionDb _instance;
        private readonly string _connectionString;

        private ConnectionDb()
        {
            // Chaîne de connexion Supabase
            _connectionString = "Host=aws-1-eu-north-1.pooler.supabase.com;Port=5432;Database=postgres;Username=postgres.qclqplxuprkbwvlflekj;Password=Safire@2016;SSL Mode=Require;Trust Server Certificate=true;CommandTimeout=60;";
        }

        public static ConnectionDb GetInstance()
        {
            if (_instance == null)
            {
                _instance = new ConnectionDb();
            }
            return _instance;
        }

        /// <summary>
        /// Retourne toujours une nouvelle connexion à Supabase.
        /// </summary>
        public NpgsqlConnection GetConnection()
        {
            return new NpgsqlConnection(_connectionString);
        }

        // Méthode optionnelle pour forcer la création d'une nouvelle connexion
        public NpgsqlConnection CreateNewConnection() => new NpgsqlConnection(_connectionString);
    }
}