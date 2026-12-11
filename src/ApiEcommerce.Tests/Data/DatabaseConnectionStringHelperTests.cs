using ApiEcommerce.Data;
using Microsoft.Extensions.Configuration;
using Npgsql;

namespace ApiEcommerce.Tests.Data
{
    public class DatabaseConnectionStringHelperTests
    {
        [Fact]
        public void Normalize_QuandoRecebeConnectionStringNpgsql_DeveRetornarInalterada()
        {
            const string conn = "Host=localhost;Port=5432;Database=api_ecommerce;Username=postgres;Password=123";

            var resultado = DatabaseConnectionStringHelper.Normalize(conn);

            Assert.Equal(conn, resultado);
        }

        [Fact]
        public void Normalize_QuandoRecebeUriPostgresPaaS_DeveConverterParaFormatoNpgsql()
        {
            const string uri = "postgresql://user_db:senha%402026!@dpg-123.oregon-postgres.render.com:5433/api_ecommerce?sslmode=require";

            var resultado = DatabaseConnectionStringHelper.Normalize(uri);
            var builder = new NpgsqlConnectionStringBuilder(resultado);

            Assert.Equal("dpg-123.oregon-postgres.render.com", builder.Host);
            Assert.Equal(5433, builder.Port);
            Assert.Equal("api_ecommerce", builder.Database);
            Assert.Equal("user_db", builder.Username);
            Assert.Equal("senha@2026!", builder.Password);
            Assert.Equal(SslMode.Require, builder.SslMode);
        }

        [Fact]
        public void Normalize_QuandoUriSemPorta_DeveUsarPorta5432()
        {
            const string uri = "postgres://postgres:secret@db.internal/appdb";

            var resultado = DatabaseConnectionStringHelper.Normalize(uri);
            var builder = new NpgsqlConnectionStringBuilder(resultado);

            Assert.Equal("db.internal", builder.Host);
            Assert.Equal(5432, builder.Port);
            Assert.Equal("appdb", builder.Database);
        }

        [Fact]
        public void ResolveConnectionString_QuandoDefaultConnectionVaziaUsaDatabaseUrl()
        {
            var config = new ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["ConnectionStrings:DefaultConnection"] = "",
                    ["DATABASE_URL"] = "postgres://u:p@host.internal:5432/mydb"
                })
                .Build();

            var resultado = DatabaseConnectionStringHelper.ResolveConnectionString(config);
            var builder = new NpgsqlConnectionStringBuilder(resultado);

            Assert.Equal("host.internal", builder.Host);
            Assert.Equal("mydb", builder.Database);
        }

        [Fact]
        public void ResolveConnectionString_QuandoNenhumaDefinida_DeveLancarInvalidOperationException()
        {
            var prev = Environment.GetEnvironmentVariable("DATABASE_URL");
            try
            {
                Environment.SetEnvironmentVariable("DATABASE_URL", null);
                var config = new ConfigurationBuilder().Build();

                Assert.Throws<InvalidOperationException>(() =>
                    DatabaseConnectionStringHelper.ResolveConnectionString(config));
            }
            finally
            {
                Environment.SetEnvironmentVariable("DATABASE_URL", prev);
            }
        }
    }
}
