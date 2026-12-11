using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ApiEcommerce.Data
{
    public class ConnectionFactoryDesignTimeFactory : IDesignTimeDbContextFactory<ConnectionFactory>
    {
        public ConnectionFactory CreateDbContext(string[] args)
        {
            var rawConnectionString =
                Environment.GetEnvironmentVariable("ConnectionStrings__DefaultConnection")
                ?? Environment.GetEnvironmentVariable("DATABASE_URL")
                ?? "Host=localhost;Port=5432;Database=api_ecommerce;Username=postgres;Password=postgres;";

            var optionsBuilder = new DbContextOptionsBuilder<ConnectionFactory>();
            optionsBuilder.UseNpgsql(DatabaseConnectionStringHelper.Normalize(rawConnectionString));

            return new ConnectionFactory(optionsBuilder.Options);
        }
    }
}
