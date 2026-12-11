using ApiEcommerce.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ApiEcommerce.Shared.HealthChecks
{
    /// <summary>
    /// Verifica a conectividade ativa com o banco de dados PostgreSQL.
    /// </summary>
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly ConnectionFactory _context;

        public DatabaseHealthCheck(ConnectionFactory context)
        {
            _context = context;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(
            HealthCheckContext context,
            CancellationToken cancellationToken = default)
        {
            try
            {
                var canConnect = await _context.Database.CanConnectAsync(cancellationToken);
                return canConnect
                    ? HealthCheckResult.Healthy("Conexão com PostgreSQL operacional.")
                    : HealthCheckResult.Unhealthy("Não foi possível conectar ao PostgreSQL.");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy("Falha ao verificar conexão com PostgreSQL.", ex);
            }
        }
    }
}
