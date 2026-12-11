using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace BloodDonateManagement.Data
{
    public static class DbConnectionFactory
    {
        private static string _connectionString = string.Empty;
        private static IConfiguration? _configuration;

        static DbConnectionFactory()
        {
            InitializeConfiguration();
        }

        public static void InitializeConfiguration()
        {
            try
            {
                var basePath = AppDomain.CurrentDomain.BaseDirectory;
                var builder = new ConfigurationBuilder()
                    .SetBasePath(basePath)
                    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true);

                _configuration = builder.Build();

                var connStr = _configuration.GetConnectionString("BloodDonate");
                if (string.IsNullOrWhiteSpace(connStr))
                {
                    connStr = _configuration.GetConnectionString("DefaultConnection");
                }

                _connectionString = connStr ?? "Server=.;Database=BloodDonate;Trusted_Connection=True;TrustServerCertificate=True;";
            }
            catch
            {
                _connectionString = "Server=.;Database=BloodDonate;Trusted_Connection=True;TrustServerCertificate=True;";
            }
        }

        public static string GetConnectionString() => _connectionString;

        public static void SetConnectionString(string connectionString)
        {
            if (!string.IsNullOrWhiteSpace(connectionString))
            {
                _connectionString = connectionString;
            }
        }

        public static IConfiguration? Configuration => _configuration;

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(_connectionString);
        }

        public static async Task<bool> TestConnectionAsync()
        {
            try
            {
                await using var context = new BloodDonateDbContext();
                return await context.Database.CanConnectAsync();
            }
            catch
            {
                return false;
            }
        }
    }
}
