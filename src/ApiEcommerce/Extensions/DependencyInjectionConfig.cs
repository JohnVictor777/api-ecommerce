using ApiEcommerce.Data;
using ApiEcommerce.Features.Api.Auth.Services;
using ApiEcommerce.Features.Api.Usuarios.Repositories;
using ApiEcommerce.Features.Api.Usuarios.Services;
using ApiEcommerce.Features.Api.Produtos.Repositories;
using ApiEcommerce.Features.Api.Produtos.Services;
using ApiEcommerce.Features.Api.Carrinhos.Repositories;
using ApiEcommerce.Features.Api.Carrinhos.Services;
using ApiEcommerce.Features.Api.Pedidos.Repositories;
using ApiEcommerce.Features.Api.Pedidos.Services;
using ApiEcommerce.Features.Api.Pagamentos.Repositories;
using ApiEcommerce.Features.Api.Pagamentos.Services;
using ApiEcommerce.Repositories;
using ApiEcommerce.Services;
using FluentValidation;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Extensions
{
    public static class DependencyInjectionConfig
    {
        public static IServiceCollection AddProjectDependencies(this IServiceCollection services)
        {
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<IProdutoRepository, ProdutoRepository>();
            services.AddScoped<ICarrinhoRepository, CarrinhoRepository>();
            services.AddScoped<IPedidoRepository, PedidoRepository>();
            services.AddScoped<IPagamentoRepository, PagamentoRepository>();

            services.AddScoped<IAuthService, AuthService>();
            services.AddScoped<IUsuarioService, UsuarioService>();
            services.AddScoped<IProdutoService, ProdutoService>();
            services.AddScoped<IPedidoService, PedidoService>();
            services.AddScoped<ICarrinhoService, CarrinhoService>();
            services.AddScoped<IPagamentoService, PagamentoService>();

            services.AddValidatorsFromAssemblyContaining<Program>();

            return services;
        }

        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            var connectionString = DatabaseConnectionStringHelper.ResolveConnectionString(configuration);
            services.AddDbContext<ConnectionFactory>(options =>
                options.UseNpgsql(connectionString));

            return services;
        }
    }
}
