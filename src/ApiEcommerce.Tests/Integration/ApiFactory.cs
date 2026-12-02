using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Testcontainers.MsSql;

namespace ApiEcommerce.Tests.Integration
{
    // Sobe a API completa (pipeline HTTP, JWT, EF Core e migrations) contra um SQL Server real em contêiner.
    public class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
    {
        public const string AdminEmail = "admin@integracao.com";
        public const string AdminSenha = "SenhaAdmin123!";

        private readonly MsSqlContainer _db = new MsSqlBuilder()
            .WithImage("mcr.microsoft.com/mssql/server:2022-latest")
            .Build();

        public async Task InitializeAsync()
        {
            await _db.StartAsync();

            var connectionString = new SqlConnectionStringBuilder(_db.GetConnectionString())
            {
                InitialCatalog = "ApiEcommerceIntegracao"
            }.ConnectionString;

            // O Program.cs lê a configuração antes do Build, então ela precisa vir de variáveis de ambiente.
            Environment.SetEnvironmentVariable("ConnectionStrings__DefaultConnection", connectionString);
            Environment.SetEnvironmentVariable("Jwt__Key", "chave-secreta-dos-testes-de-integracao-123!");
            Environment.SetEnvironmentVariable("Jwt__Issuer", "ApiEcommerce");
            Environment.SetEnvironmentVariable("Jwt__Audience", "ApiEcommerce");
            Environment.SetEnvironmentVariable("Jwt__ExpireMinutes", "60");
            Environment.SetEnvironmentVariable("Admin__Email", AdminEmail);
            Environment.SetEnvironmentVariable("Admin__Senha", AdminSenha);
        }

        async Task IAsyncLifetime.DisposeAsync()
        {
            await base.DisposeAsync();
            await _db.DisposeAsync();
        }
    }

    [CollectionDefinition(Nome)]
    public class ApiCollection : ICollectionFixture<ApiFactory>
    {
        public const string Nome = "Api";
    }
}
