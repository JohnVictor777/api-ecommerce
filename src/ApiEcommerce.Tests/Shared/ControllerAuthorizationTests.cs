using System.Reflection;
using System.Security.Claims;
using ApiEcommerce.Controllers;
using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Carrinhos.Services;
using ApiEcommerce.Features.Api.Pagamentos.Services;
using ApiEcommerce.Features.Api.Pedidos.Services;
using ApiEcommerce.Features.Api.Produtos.Services;
using ApiEcommerce.Features.Api.Usuarios.Services;
using ApiEcommerce.Shared;
using ApiEcommerce.Shared.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ApiEcommerce.Tests.Shared
{
    public class ControllerAuthorizationTests
    {
        private static ClaimsPrincipal CriarUsuarioPrincipal(Guid userId, string role = Roles.User)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, userId.ToString()),
                new Claim(ClaimTypes.Role, role)
            };
            return new ClaimsPrincipal(new ClaimsIdentity(claims, "TestAuth"));
        }

        [Fact]
        public async Task ProdutoController_Create_DeveRetornarCreatedAtActionComId()
        {
            var produtoService = new Mock<IProdutoService>();
            var criado = new ProdutoResponseDTO { Id = Guid.NewGuid(), Nome = "Mouse", Preco = 120m, Estoque = 10 };
            produtoService.Setup(s => s.Create(It.IsAny<ProdutoCreateDTO>())).ReturnsAsync(criado);

            var controller = new ProdutoController(produtoService.Object);

            var result = await controller.Create(new ProdutoCreateDTO { Nome = "Mouse", Preco = 120m, Estoque = 10 });

            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.Equal(nameof(ProdutoController.GetById), createdResult.ActionName);
            Assert.Equal(criado.Id, ((ProdutoResponseDTO)createdResult.Value!).Id);
        }

        [Fact]
        public async Task UsuarioController_GetById_OutroUsuario_DeveRetornarForbid()
        {
            var usuarioService = new Mock<IUsuarioService>();
            var controller = new UsuarioController(usuarioService.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = CriarUsuarioPrincipal(Guid.NewGuid(), Roles.User) }
                }
            };

            var result = await controller.GetById(Guid.NewGuid());

            Assert.IsType<ForbidResult>(result);
        }

        [Fact]
        public async Task CarrinhoController_Get_UsuarioComum_DeveFiltrarPeloProprioUsuarioId()
        {
            var userId = Guid.NewGuid();
            var carrinhoService = new Mock<ICarrinhoService>();
            carrinhoService
                .Setup(s => s.GetAll(userId, 1, 20))
                .ReturnsAsync(new PagedResult<CarrinhoResponseDTO>());

            var controller = new CarrinhoController(carrinhoService.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = CriarUsuarioPrincipal(userId, Roles.User) }
                }
            };

            await controller.Get();

            carrinhoService.Verify(s => s.GetAll(userId, 1, 20), Times.Once);
        }

        [Fact]
        public async Task PedidoController_Get_Admin_DeveListarSemFiltroDeUsuario()
        {
            var pedidoService = new Mock<IPedidoService>();
            pedidoService
                .Setup(s => s.GetAll(null, 1, 20))
                .ReturnsAsync(new PagedResult<PedidoResponseDTO>());

            var controller = new PedidoController(pedidoService.Object)
            {
                ControllerContext = new ControllerContext
                {
                    HttpContext = new DefaultHttpContext { User = CriarUsuarioPrincipal(Guid.NewGuid(), Roles.Admin) }
                }
            };

            await controller.Get();

            pedidoService.Verify(s => s.GetAll(null, 1, 20), Times.Once);
        }

        [Theory]
        [InlineData(typeof(PedidoController), nameof(PedidoController.Update))]
        [InlineData(typeof(PedidoController), nameof(PedidoController.Delete))]
        [InlineData(typeof(PagamentoController), nameof(PagamentoController.Update))]
        [InlineData(typeof(PagamentoController), nameof(PagamentoController.Delete))]
        [InlineData(typeof(ProdutoController), nameof(ProdutoController.Create))]
        [InlineData(typeof(ProdutoController), nameof(ProdutoController.Update))]
        [InlineData(typeof(ProdutoController), nameof(ProdutoController.Delete))]
        [InlineData(typeof(UsuarioController), nameof(UsuarioController.Get))]
        public void EndpointsAdministrativos_DevemExigirRoleAdmin(Type controllerType, string methodName)
        {
            var method = controllerType.GetMethod(methodName);
            Assert.NotNull(method);

            var authorizeAttr = method!.GetCustomAttribute<AuthorizeAttribute>();
            Assert.NotNull(authorizeAttr);
            Assert.Equal(Roles.Admin, authorizeAttr!.Roles);
        }
    }
}
