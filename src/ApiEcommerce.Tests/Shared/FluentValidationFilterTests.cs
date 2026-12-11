using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Auth.DTOs;
using ApiEcommerce.Features.Api.Auth.Validators;
using ApiEcommerce.Features.Api.Produtos.Validators;
using ApiEcommerce.Shared.Filters;
using FluentValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.DependencyInjection;
using Xunit;
using ValidationException = ApiEcommerce.Shared.Exceptions.ValidationException;

namespace ApiEcommerce.Tests.Shared
{
    public class FluentValidationFilterTests
    {
        [Fact]
        public async Task OnActionExecutionAsync_QuandoDtoInvalido_DeveLancarValidationExceptionComErros()
        {
            var services = new ServiceCollection();
            services.AddTransient<IValidator<LoginDTO>, LoginDTOValidator>();
            var provider = services.BuildServiceProvider();

            var filter = new FluentValidationFilter(provider);
            var httpContext = new DefaultHttpContext();
            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());

            var context = new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?> { ["dto"] = new LoginDTO { Email = "invalido", Senha = "" } },
                controller: null!);

            var nextCalled = false;
            Task<ActionExecutedContext> Next()
            {
                nextCalled = true;
                return Task.FromResult(new ActionExecutedContext(actionContext, new List<IFilterMetadata>(), controller: null!));
            }

            var ex = await Assert.ThrowsAsync<ValidationException>(() => filter.OnActionExecutionAsync(context, Next));

            Assert.False(nextCalled);
            Assert.Contains("Email", ex.Message);
            Assert.Contains("Senha", ex.Message);
        }

        [Fact]
        public async Task OnActionExecutionAsync_QuandoDtoValido_DeveExecutarAction()
        {
            var services = new ServiceCollection();
            services.AddTransient<IValidator<ProdutoCreateDTO>, ProdutoCreateDTOValidator>();
            var provider = services.BuildServiceProvider();

            var filter = new FluentValidationFilter(provider);
            var httpContext = new DefaultHttpContext();
            var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor());

            var context = new ActionExecutingContext(
                actionContext,
                new List<IFilterMetadata>(),
                new Dictionary<string, object?>
                {
                    ["dto"] = new ProdutoCreateDTO { Nome = "Notebook Gamer", Preco = 4500m, Estoque = 5 }
                },
                controller: null!);

            var nextCalled = false;
            Task<ActionExecutedContext> Next()
            {
                nextCalled = true;
                return Task.FromResult(new ActionExecutedContext(actionContext, new List<IFilterMetadata>(), controller: null!));
            }

            await filter.OnActionExecutionAsync(context, Next);

            Assert.True(nextCalled);
        }
    }
}
