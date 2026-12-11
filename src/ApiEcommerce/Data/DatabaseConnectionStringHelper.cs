using Npgsql;

namespace ApiEcommerce.Data
{
    /// <summary>
    /// Resolve e normaliza strings de conexão PostgreSQL, incluindo URIs no formato DATABASE_URL (postgres:// / postgresql://) usadas por plataformas PaaS.
    /// </summary>
    public static class DatabaseConnectionStringHelper
    {
        public static string ResolveConnectionString(IConfiguration configuration)
        {
            var defaultConnection = configuration.GetConnectionString("DefaultConnection");
            if (!string.IsNullOrWhiteSpace(defaultConnection))
                return Normalize(defaultConnection);

            var databaseUrl = configuration["DATABASE_URL"]
                ?? Environment.GetEnvironmentVariable("DATABASE_URL");

            if (!string.IsNullOrWhiteSpace(databaseUrl))
                return Normalize(databaseUrl);

            throw new InvalidOperationException(
                "Nenhuma string de conexão configurada. Defina 'ConnectionStrings:DefaultConnection' ou 'DATABASE_URL'.");
        }

        public static string Normalize(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                return connectionString;

            var trimmed = connectionString.Trim();
            if (!trimmed.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase)
                && !trimmed.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
            {
                return trimmed;
            }

            var uri = new Uri(trimmed);
            var userInfo = uri.UserInfo.Split(':', 2);

            var builder = new NpgsqlConnectionStringBuilder
            {
                Host = uri.Host,
                Port = uri.Port > 0 ? uri.Port : 5432,
                Database = uri.AbsolutePath.TrimStart('/'),
                Username = userInfo.Length > 0 ? Uri.UnescapeDataString(userInfo[0]) : string.Empty,
                Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : string.Empty
            };

            if (!string.IsNullOrWhiteSpace(uri.Query))
            {
                var pairs = uri.Query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries);
                foreach (var pair in pairs)
                {
                    var kv = pair.Split('=', 2);
                    var key = Uri.UnescapeDataString(kv[0]).ToLowerInvariant();
                    var value = kv.Length > 1 ? Uri.UnescapeDataString(kv[1]) : string.Empty;

                    if (key == "sslmode" && System.Enum.TryParse<SslMode>(value, ignoreCase: true, out var sslMode))
                    {
                        builder.SslMode = sslMode;
                    }
                }
            }

            return builder.ToString();
        }
    }
}
