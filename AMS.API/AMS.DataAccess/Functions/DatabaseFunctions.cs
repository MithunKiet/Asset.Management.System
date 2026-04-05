using Dapper;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity.Core.Common;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AMS.DataAccess.Functions
{
    public static class DatabaseFunctions
    {
        // Static configuration (thread-safe)
        private static string _connectionString = string.Empty;
        private static int _commandTimeoutSeconds = 30;
        private static volatile bool _isConfigured;

        /// <summary>
        /// Configure once on app startup.
        /// </summary>
        public static void Configure(string connectionString, int commandTimeoutSeconds = 30)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                throw new ArgumentException("Connection string must not be empty.", nameof(connectionString));

            // atomic publish of configuration
            Interlocked.Exchange(ref _connectionString, connectionString);
            Interlocked.Exchange(ref _commandTimeoutSeconds, Math.Max(1, commandTimeoutSeconds));
            _isConfigured = true;
        }

        // ---- Public API (examples) ---------------------------------------------

        /// <summary>
        /// Inline TVF: SELECT RoleName FROM udf.ufn_GetUserPrimaryRole(@UserId)
        /// </summary>
        public static async Task<string> GetUserPrimaryRoleAsync(int userId, CancellationToken ct = default)
        {
            EnsureConfigured();

            const string sql = @"SELECT dbo.UFN_GetUserPrimaryRole(@UserId) AS PrimaryRole;";

            using var conn = await CreateOpenConnectionAsync(ct);
            return await conn.ExecuteScalarAsync<string>(
                new CommandDefinition(sql, new { UserId = userId }, commandTimeout: _commandTimeoutSeconds, cancellationToken: ct));
        }
        public static string GetUserPrimaryRole(int userId, CancellationToken ct = default)
        {
            EnsureConfigured();

            const string sql = @"SELECT dbo.UFN_GetUserPrimaryRole(@UserId) AS PrimaryRole;";

            using var conn = CreateOpenConnection(); // ✅ now exists
            return conn.ExecuteScalar<string>(
                new CommandDefinition(sql, new { UserId = userId }, commandTimeout: _commandTimeoutSeconds, cancellationToken: ct));
        }




        /// <summary>
        /// Scalar UDF: SELECT dbo.UFN_GetUserRoleFlags(@UserId)
        /// </summary>
        public static async Task<string?> GetUserRoleFlagsAsync(int userId, CancellationToken ct = default)
        {
            EnsureConfigured();

            const string sql = "SELECT dbo.UFN_GetUserRoleFlags(@UserId);";

            using var conn = await CreateOpenConnectionAsync(ct);
            return await conn.ExecuteScalarAsync<string?>(
                new CommandDefinition(sql, new { UserId = userId },
                    commandTimeout: _commandTimeoutSeconds, cancellationToken: ct));
        }

        /// <summary>
        /// Scalar UDF: SELECT dbo.UFN_IsTestMailEnabled(@OrganizationId)
        /// </summary>
        public static async Task<bool> IsTestMailEnabledAsync(int organizationId, CancellationToken ct = default)
        {
            EnsureConfigured();

            const string sql = "SELECT dbo.UFN_IsTestMailEnabled(@OrganizationId);";

            using var conn = await CreateOpenConnectionAsync(ct);
            var result = await conn.ExecuteScalarAsync<bool>(
                new CommandDefinition(sql, new { OrganizationId = organizationId },
                    commandTimeout: _commandTimeoutSeconds, cancellationToken: ct));

            return result;
        }

        // ---- Helpers ------------------------------------------------------------

        private static void EnsureConfigured()
        {
            if (!_isConfigured)
                throw new InvalidOperationException("DatabaseFunctions.Configure(...) must be called during startup.");
        }

        private static async Task<IDbConnection> CreateOpenConnectionAsync(CancellationToken ct)
        {
            var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct); // honors CancellationToken
            return conn;
        }
        private static IDbConnection CreateOpenConnection()
        {
            var conn = new SqlConnection(_connectionString); // assumes _connectionString is already set
            conn.Open();
            return conn;
        }

    }
}
