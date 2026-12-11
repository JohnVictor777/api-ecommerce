using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Carrinhos.Repositories;
using ApiEcommerce.Features.Api.Pedidos.DTOs.Update;
using ApiEcommerce.Features.Api.Pedidos.Repositories;
using ApiEcommerce.Features.Api.Pedidos.Services;
using ApiEcommerce.Features.Api.Produtos.Repositories;
using ApiEcommerce.Features.Api.Usuarios.Repositories;
using ApiEcommerce.Models;
using ApiEcommerce.Services;
using ApiEcommerce.Shared.Exceptions;
using Moq;
using static ApiEcommerce.Models.Enum;

namespace ApiEcommerce.Tests.Features.Pedidos
{
    public class PedidoServiceTests
    {
        private readonly Mock<IPedidoRepository> _pedidoRepoMock;
        private readonly Mock<IProdutoRepository> _produtoRepoMock;
        private readonly Mock<IUsuarioRepository> _usuarioRepoMock;
        private readonly Mock<ICarrinhoRepository> _carrinhoRepoMock;
        private readonly IPedidoService _service;

        public PedidoServiceTests()
        {
            _pedidoRepoMock = new Mock<IPedidoRepository>();
            _produtoRepoMock = new Mock<IProdutoRepository>();
            _usuarioRepoMock = new Mock<IUsuarioRepository>();
            _carrinhoRepoMock = new Mock<ICarrinhoRepository>();

            _service = new PedidoService(
                _pedidoRepoMock.Object,
                _produtoRepoMock.Object,
                _usuarioRepoMock.Object,
                _carrinhoRepoMock.Object);
        }

        [Fact]
        public async Task Create_DeveCalcularTotalEDecrementarEstoque()
        {
            // Arrange
            Pedido? pedidoCriado = null;
            var usuarioId = Guid.NewGuid();

            _usuarioRepoMock
                .Setup(r => r.GetById(usuarioId))
                .ReturnsAsync(new Usuario { Id = usuarioId });

            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = "Notebook",
                Preco = 3000m,
                Estoque = 5
            };

            _produtoRepoMock
                .Setup(r => r.GetById(produto.Id))
                .ReturnsAsync(produto);

            _pedidoRepoMock
                .Setup(r => r.Add(It.IsAny<Pedido>()))
                .Callback<Pedido>(p => pedidoCriado = p)
                .Returns(Task.CompletedTask);

            var dto = new PedidoCreateDTO
            {
                Itens =
                [
                    new ItemPedidoCreateDTO { ProdutoId = produto.Id, Quantidade = 2 }
                ]
            };

            // Act
            var resposta = await _service.Create(usuarioId, dto);

            // Assert
            Assert.NotNull(pedidoCriado);
            Assert.Equal(usuarioId, pedidoCriado.UsuarioId);
            Assert.Equal(6000m, pedidoCriado.Total);
            Assert.Equal(6000m, resposta.Total);
            Assert.Single(pedidoCriado.Itens);
            Assert.Equal(StatusPedido.Pendente, pedidoCriado.Status);
            Assert.Equal(3, produto.Estoque);

            _produtoRepoMock.Verify(r => r.Update(produto), Times.Once);
            _pedidoRepoMock.Verify(r => r.Add(It.IsAny<Pedido>()), Times.Once);
        }

        [Fact]
        public async Task Create_ProdutoInexistente_DeveLancarNotFoundException()
        {
            // Arrange
            var usuarioId = Guid.NewGuid();
            _usuarioRepoMock
                .Setup(r => r.GetById(usuarioId))
                .ReturnsAsync(new Usuario { Id = usuarioId });

            _produtoRepoMock
                .Setup(r => r.GetById(It.IsAny<Guid>()))
                .ReturnsAsync((Produto?)null);

            var dto = new PedidoCreateDTO
            {
                Itens = [new ItemPedidoCreateDTO { ProdutoId = Guid.NewGuid(), Quantidade = 1 }]
            };

            // Act + Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _service.Create(usuarioId, dto));
        }

        [Fact]
        public async Task Create_EstoqueInsuficiente_DeveLancarValidationExceptionSemAlterarEstoque()
        {
            // Arrange
            var usuarioId = Guid.NewGuid();
            _usuarioRepoMock
                .Setup(r => r.GetById(usuarioId))
                .ReturnsAsync(new Usuario { Id = usuarioId });

            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = "Monitor",
                Preco = 1200m,
                Estoque = 1
            };

            _produtoRepoMock.Setup(r => r.GetById(produto.Id)).ReturnsAsync(produto);

            var dto = new PedidoCreateDTO
            {
                Itens = [new ItemPedidoCreateDTO { ProdutoId = produto.Id, Quantidade = 3 }]
            };

            // Act + Assert
            await Assert.ThrowsAsync<ValidationException>(() => _service.Create(usuarioId, dto));
            Assert.Equal(1, produto.Estoque);
            _pedidoRepoMock.Verify(r => r.Add(It.IsAny<Pedido>()), Times.Never);
        }

        [Fact]
        public async Task CheckoutFromCarrinho_DeveCriarPedidoELimparCarrinho()
        {
            // Arrange
            var usuarioId = Guid.NewGuid();
            var carrinhoId = Guid.NewGuid();
            var produto = new Produto { Id = Guid.NewGuid(), Nome = "Mouse", Preco = 100m, Estoque = 10 };

            _usuarioRepoMock.Setup(r => r.GetById(usuarioId)).ReturnsAsync(new Usuario { Id = usuarioId });
            _produtoRepoMock.Setup(r => r.GetById(produto.Id)).ReturnsAsync(produto);
            _carrinhoRepoMock.Setup(r => r.GetByUsuarioId(usuarioId, true)).ReturnsAsync(new Carrinho
            {
                Id = carrinhoId,
                UsuarioId = usuarioId,
                Itens = [new ItemCarrinho { ProdutoId = produto.Id, Quantidade = 2, PrecoUnitario = 100m }]
            });

            // Act
            var pedido = await _service.CheckoutFromCarrinho(usuarioId);

            // Assert
            Assert.Equal(200m, pedido.Total);
            Assert.Equal(8, produto.Estoque);
            _pedidoRepoMock.Verify(r => r.Add(It.IsAny<Pedido>()), Times.Once);
            _carrinhoRepoMock.Verify(r => r.Delete(carrinhoId), Times.Once);
        }

        [Fact]
        public async Task GetById_OutroUsuario_DeveLancarForbiddenException()
        {
            // Arrange
            var pedidoId = Guid.NewGuid();
            _pedidoRepoMock.Setup(r => r.GetById(pedidoId)).ReturnsAsync(new Pedido
            {
                Id = pedidoId,
                UsuarioId = Guid.NewGuid()
            });

            // Act + Assert
            await Assert.ThrowsAsync<ForbiddenException>(
                () => _service.GetById(pedidoId, Guid.NewGuid(), isAdmin: false));
        }

        [Fact]
        public async Task Update_StatusInvalido_DeveLancarValidationException()
        {
            // Arrange
            var pedido = new Pedido
            {
                Id = Guid.NewGuid(),
                Status = StatusPedido.Pendente
            };

            _pedidoRepoMock.Setup(r => r.GetById(pedido.Id)).ReturnsAsync(pedido);

            var dto = new PedidoUpdateDTO { Status = (StatusPedido)999 };

            // Act + Assert
            await Assert.ThrowsAsync<ValidationException>(() => _service.Update(pedido.Id, dto));
        }

        [Fact]
        public async Task Update_PedidoInexistente_DeveLancarNotFoundException()
        {
            // Arrange
            _pedidoRepoMock.Setup(r => r.GetById(It.IsAny<Guid>())).ReturnsAsync((Pedido?)null);

            var dto = new PedidoUpdateDTO { Status = StatusPedido.Entregue };

            // Act + Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _service.Update(Guid.NewGuid(), dto));
        }

        [Fact]
        public async Task Update_CancelarPedido_DeveRestaurarEstoque()
        {
            // Arrange
            var produto = new Produto { Id = Guid.NewGuid(), Nome = "Teclado", Estoque = 5 };
            var pedido = new Pedido
            {
                Id = Guid.NewGuid(),
                Status = StatusPedido.Pendente,
                Itens = [new ItemPedido { ProdutoId = produto.Id, Quantidade = 2 }]
            };

            _pedidoRepoMock.Setup(r => r.GetById(pedido.Id)).ReturnsAsync(pedido);
            _produtoRepoMock.Setup(r => r.GetById(produto.Id)).ReturnsAsync(produto);

            // Act
            await _service.Update(pedido.Id, new PedidoUpdateDTO { Status = StatusPedido.Cancelado });

            // Assert
            Assert.Equal(StatusPedido.Cancelado, pedido.Status);
            Assert.Equal(7, produto.Estoque);
            _produtoRepoMock.Verify(r => r.Update(produto), Times.Once);
        }
    }
}
