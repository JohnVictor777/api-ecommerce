using ApiEcommerce.Features.Api.Pagamentos.DTOs.Create;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Response;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Update;
using ApiEcommerce.Features.Api.Pagamentos.Repositories;
using ApiEcommerce.Features.Api.Pagamentos.Services;
using ApiEcommerce.Features.Api.Pedidos.DTOs.Update;
using ApiEcommerce.Features.Api.Pedidos.Repositories;
using ApiEcommerce.Features.Api.Pedidos.Services;
using ApiEcommerce.Models;
using ApiEcommerce.Shared.Exceptions;
using Moq;
using static ApiEcommerce.Models.Enum;

namespace ApiEcommerce.Tests.Features.Test.Pagamentos
{
    public class PagamentoServiceTests
    {
        private readonly Mock<IPagamentoRepository> _repoMock;
        private readonly Mock<IPedidoRepository> _pedidoRepoMock;
        private readonly Mock<IPedidoService> _pedidoServiceMock;
        private readonly IPagamentoService _service;

        public PagamentoServiceTests()
        {
            _repoMock = new Mock<IPagamentoRepository>();
            _pedidoRepoMock = new Mock<IPedidoRepository>();
            _pedidoServiceMock = new Mock<IPedidoService>();
            _service = new PagamentoService(_repoMock.Object, _pedidoRepoMock.Object, _pedidoServiceMock.Object);
        }

        [Fact]
        public async Task Create_DeveCriarPagamentoComValorDoPedido()
        {
            // Arrange
            var usuarioId = Guid.NewGuid();
            var pedido = new Pedido
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                Total = 250.50m,
                Status = StatusPedido.Pendente
            };

            _pedidoRepoMock.Setup(x => x.GetById(pedido.Id)).ReturnsAsync(pedido);

            var dto = new PagamentoCreateDTO { PedidoId = pedido.Id };

            // Act
            var resultado = await _service.Create(usuarioId, isAdmin: false, dto);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(StatusPagamento.Pendente, resultado.Status);
            Assert.Equal(pedido.Id, resultado.PedidoId);
            Assert.Equal(250.50m, resultado.Valor);

            _repoMock.Verify(x => x.Add(It.Is<Pagamento>(p => p.Valor == 250.50m)), Times.Once);
        }

        [Fact]
        public async Task Create_PedidoDeOutroUsuario_DeveLancarForbiddenException()
        {
            // Arrange
            var pedido = new Pedido
            {
                Id = Guid.NewGuid(),
                UsuarioId = Guid.NewGuid(),
                Total = 100m,
                Status = StatusPedido.Pendente
            };
            _pedidoRepoMock.Setup(x => x.GetById(pedido.Id)).ReturnsAsync(pedido);

            // Act + Assert
            await Assert.ThrowsAsync<ForbiddenException>(
                () => _service.Create(Guid.NewGuid(), isAdmin: false, new PagamentoCreateDTO { PedidoId = pedido.Id }));
        }

        [Fact]
        public async Task Create_PedidoJaPago_DeveLancarValidationException()
        {
            // Arrange
            var usuarioId = Guid.NewGuid();
            var pedido = new Pedido
            {
                Id = Guid.NewGuid(),
                UsuarioId = usuarioId,
                Total = 100m,
                Status = StatusPedido.Pendente,
                Pagamento = new Pagamento { Id = Guid.NewGuid() }
            };
            _pedidoRepoMock.Setup(x => x.GetById(pedido.Id)).ReturnsAsync(pedido);

            // Act + Assert
            await Assert.ThrowsAsync<ValidationException>(
                () => _service.Create(usuarioId, isAdmin: false, new PagamentoCreateDTO { PedidoId = pedido.Id }));
        }

        [Fact]
        public async Task GetById_DeveRetornarPagamento()
        {
            // Arrange
            var id = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();

            var pagamento = new Pagamento
            {
                Id = id,
                PedidoId = Guid.NewGuid(),
                Valor = 150m,
                Status = StatusPagamento.Aprovado,
                Pedido = new Pedido { UsuarioId = usuarioId }
            };

            _repoMock.Setup(x => x.GetEntityById(id)).ReturnsAsync(pagamento);

            // Act
            var resultado = await _service.GetById(id, usuarioId, isAdmin: false);

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(150m, resultado!.Valor);
        }

        [Fact]
        public async Task GetById_OutroUsuario_DeveLancarForbiddenException()
        {
            // Arrange
            var id = Guid.NewGuid();
            _repoMock.Setup(x => x.GetEntityById(id)).ReturnsAsync(new Pagamento
            {
                Id = id,
                Pedido = new Pedido { UsuarioId = Guid.NewGuid() }
            });

            // Act + Assert
            await Assert.ThrowsAsync<ForbiddenException>(
                () => _service.GetById(id, Guid.NewGuid(), isAdmin: false));
        }

        [Fact]
        public async Task Update_DeveRetornarFalse_QuandoPagamentoNaoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            _repoMock.Setup(x => x.GetEntityById(id)).ReturnsAsync((Pagamento?)null);

            var dto = new PagamentoUpdateDTO { Status = StatusPagamento.Aprovado };

            // Act
            var resultado = await _service.Update(id, dto);

            // Assert
            Assert.False(resultado);
        }

        [Fact]
        public async Task Update_Aprovado_DeveAtualizarPagamentoEIniciarProcessamentoDoPedido()
        {
            // Arrange
            var id = Guid.NewGuid();
            var pedidoId = Guid.NewGuid();
            var pagamento = new Pagamento
            {
                Id = id,
                PedidoId = pedidoId,
                Valor = 100m,
                Status = StatusPagamento.Pendente,
                CriadoEm = DateTime.UtcNow,
                Pedido = new Pedido { Id = pedidoId, Status = StatusPedido.Pendente }
            };

            _repoMock.Setup(x => x.GetEntityById(id)).ReturnsAsync(pagamento);

            var dto = new PagamentoUpdateDTO { Status = StatusPagamento.Aprovado };

            // Act
            var resultado = await _service.Update(id, dto);

            // Assert
            Assert.True(resultado);
            Assert.Equal(StatusPagamento.Aprovado, pagamento.Status);
            _repoMock.Verify(x => x.Update(pagamento), Times.Once);
            _pedidoServiceMock.Verify(
                x => x.Update(pedidoId, It.Is<PedidoUpdateDTO>(u => u.Status == StatusPedido.Processando)),
                Times.Once);
        }

        [Fact]
        public async Task Delete_DeveRetornarFalse_QuandoNaoExiste()
        {
            // Arrange
            var id = Guid.NewGuid();
            _repoMock.Setup(x => x.GetById(id)).ReturnsAsync((PagamentoResponseDTO?)null);

            // Act
            var resultado = await _service.Delete(id);

            // Assert
            Assert.False(resultado);
        }

        [Fact]
        public async Task Delete_DeveExcluirPagamento()
        {
            // Arrange
            var id = Guid.NewGuid();
            _repoMock.Setup(x => x.GetById(id)).ReturnsAsync(new PagamentoResponseDTO { Id = id });

            // Act
            var resultado = await _service.Delete(id);

            // Assert
            Assert.True(resultado);
            _repoMock.Verify(x => x.Delete(id), Times.Once);
        }
    }
}
