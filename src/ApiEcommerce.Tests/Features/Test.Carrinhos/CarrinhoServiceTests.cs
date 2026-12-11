using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Carrinhos.Repositories;
using ApiEcommerce.Features.Api.Produtos.Repositories;
using ApiEcommerce.Features.Api.Usuarios.Repositories;
using ApiEcommerce.Models;
using ApiEcommerce.Services;
using ApiEcommerce.Shared.Exceptions;
using Moq;

namespace ApiEcommerce.Tests.Features.Test.Carrinhos
{
    public class CarrinhoServiceTests
    {
        private readonly Mock<ICarrinhoRepository> _carrinhoRepository;
        private readonly Mock<IProdutoRepository> _produtoRepository;
        private readonly Mock<IUsuarioRepository> _usuarioRepository;
        private readonly CarrinhoService _service;

        public CarrinhoServiceTests()
        {
            _carrinhoRepository = new Mock<ICarrinhoRepository>();
            _produtoRepository = new Mock<IProdutoRepository>();
            _usuarioRepository = new Mock<IUsuarioRepository>();

            _service = new CarrinhoService(
                _carrinhoRepository.Object,
                _produtoRepository.Object,
                _usuarioRepository.Object);
        }

        [Fact]
        public async Task Create_DeveCriarCarrinho()
        {
            // Arrange
            var usuarioId = Guid.NewGuid();
            var produtoId = Guid.NewGuid();

            _usuarioRepository
                .Setup(x => x.GetById(usuarioId))
                .ReturnsAsync(new Usuario { Id = usuarioId });

            _produtoRepository
                .Setup(x => x.GetById(produtoId))
                .ReturnsAsync(new Produto
                {
                    Id = produtoId,
                    Nome = "Teclado",
                    Preco = 50m,
                    Estoque = 10
                });

            var dto = new CarrinhoCreateDTO
            {
                Itens =
                [
                    new ItemCarrinhoCreateDTO
                    {
                        ProdutoId = produtoId,
                        Quantidade = 2
                    }
                ]
            };

            // Act
            var resultado = await _service.Create(usuarioId, dto);

            // Assert
            Assert.Equal(usuarioId, resultado.UsuarioId);
            Assert.Equal(100m, resultado.Total);
            _carrinhoRepository.Verify(x => x.Add(It.IsAny<Carrinho>()), Times.Once);
        }

        [Fact]
        public async Task Create_DeveLancarErro_ProdutoNaoExiste()
        {
            // Arrange
            var usuarioId = Guid.NewGuid();
            _usuarioRepository
                .Setup(x => x.GetById(usuarioId))
                .ReturnsAsync(new Usuario { Id = usuarioId });

            var dto = new CarrinhoCreateDTO
            {
                Itens =
                [
                    new ItemCarrinhoCreateDTO
                    {
                        ProdutoId = Guid.NewGuid(),
                        Quantidade = 1
                    }
                ]
            };

            // Act + Assert
            await Assert.ThrowsAsync<NotFoundException>(() => _service.Create(usuarioId, dto));
        }

        [Fact]
        public async Task Create_DeveLancarErro_EstoqueInsuficiente()
        {
            // Arrange
            var usuarioId = Guid.NewGuid();
            var produtoId = Guid.NewGuid();

            _usuarioRepository
                .Setup(x => x.GetById(usuarioId))
                .ReturnsAsync(new Usuario { Id = usuarioId });

            _produtoRepository
                .Setup(x => x.GetById(produtoId))
                .ReturnsAsync(new Produto { Id = produtoId, Nome = "Mouse", Preco = 100m, Estoque = 1 });

            var dto = new CarrinhoCreateDTO
            {
                Itens = [new ItemCarrinhoCreateDTO { ProdutoId = produtoId, Quantidade = 3 }]
            };

            // Act + Assert
            await Assert.ThrowsAsync<ValidationException>(() => _service.Create(usuarioId, dto));
        }

        [Fact]
        public async Task Create_DeveLancarErro_UsuarioJaPossuiCarrinho()
        {
            // Arrange
            var usuarioId = Guid.NewGuid();
            _usuarioRepository
                .Setup(x => x.GetById(usuarioId))
                .ReturnsAsync(new Usuario { Id = usuarioId });
            _carrinhoRepository
                .Setup(x => x.GetByUsuarioId(usuarioId, true))
                .ReturnsAsync(new Carrinho { Id = Guid.NewGuid(), UsuarioId = usuarioId });

            var dto = new CarrinhoCreateDTO
            {
                Itens = [new ItemCarrinhoCreateDTO { ProdutoId = Guid.NewGuid(), Quantidade = 1 }]
            };

            // Act + Assert
            await Assert.ThrowsAsync<ValidationException>(() => _service.Create(usuarioId, dto));
        }

        [Fact]
        public async Task GetById_DeveRetornarCarrinho()
        {
            // Arrange
            var id = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();

            _carrinhoRepository
                .Setup(x => x.GetById(id, true))
                .ReturnsAsync(new Carrinho
                {
                    Id = id,
                    UsuarioId = usuarioId,
                    Itens =
                    [
                        new ItemCarrinho
                        {
                            Quantidade = 2,
                            PrecoUnitario = 100m
                        }
                    ]
                });

            // Act
            var resultado = await _service.GetById(id, usuarioId, isAdmin: false);

            // Assert
            Assert.Equal(200m, resultado.Total);
        }

        [Fact]
        public async Task GetById_OutroUsuario_DeveLancarForbiddenException()
        {
            // Arrange
            var id = Guid.NewGuid();
            _carrinhoRepository
                .Setup(x => x.GetById(id, true))
                .ReturnsAsync(new Carrinho { Id = id, UsuarioId = Guid.NewGuid() });

            // Act + Assert
            await Assert.ThrowsAsync<ForbiddenException>(
                () => _service.GetById(id, Guid.NewGuid(), isAdmin: false));
        }

        [Fact]
        public async Task Delete_DeveExcluirCarrinho()
        {
            // Arrange
            var id = Guid.NewGuid();
            var usuarioId = Guid.NewGuid();

            _carrinhoRepository
                .Setup(x => x.GetById(id, true))
                .ReturnsAsync(new Carrinho { Id = id, UsuarioId = usuarioId });

            // Act
            await _service.Delete(id, usuarioId, isAdmin: false);

            // Assert
            _carrinhoRepository.Verify(x => x.Delete(id), Times.Once);
        }

        [Fact]
        public async Task Delete_DeveLancarErro()
        {
            // Arrange
            var id = Guid.NewGuid();
            _carrinhoRepository
                .Setup(x => x.GetById(id, true))
                .ReturnsAsync((Carrinho?)null);

            // Act + Assert
            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.Delete(id, Guid.NewGuid(), isAdmin: false));
        }
    }
}
