using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Usuarios.DTOs.Update;
using ApiEcommerce.Features.Api.Usuarios.Repositories;
using ApiEcommerce.Features.Api.Usuarios.Services;
using ApiEcommerce.Models;
using ApiEcommerce.Services;
using ApiEcommerce.Shared;
using ApiEcommerce.Shared.Exceptions;
using Moq;

namespace ApiEcommerce.Tests.Features.Usuarios
{
    public class UsuarioServiceTests
    {
        private readonly Mock<IUsuarioRepository> _repoMock;
        private readonly IUsuarioService _service;

        public UsuarioServiceTests()
        {
            _repoMock = new Mock<IUsuarioRepository>();
            _service = new UsuarioService(_repoMock.Object);
        }

        [Fact]
        public async Task GetAll_DeveRetornarListaPaginadaDeUsuarios()
        {
            // Arrange
            var usuarios = new List<Usuario>
            {
                new() { Id = Guid.NewGuid(), Nome = "John Doe", Email = "john.doe@example.com" },
                new() { Id = Guid.NewGuid(), Nome = "Jane Smith", Email = "jane.smith@example.com" }
            };

            _repoMock.Setup(r => r.GetAll(1, 20)).ReturnsAsync((usuarios, usuarios.Count));

            // Act
            var resultado = await _service.GetAll();

            // Assert
            Assert.NotNull(resultado);
            Assert.Equal(2, resultado.Items.Count);
            Assert.Equal(2, resultado.TotalCount);
            Assert.Contains(resultado.Items, p => p.Nome == "John Doe");
        }

        [Fact]
        public async Task Create_DeveGerarNovoIdENormalizarEmail()
        {
            // Arrange
            Usuario? usuarioCriado = null;

            _repoMock.Setup(r => r.Add(It.IsAny<Usuario>()))
                     .Callback<Usuario>(u => usuarioCriado = u)
                     .Returns(Task.CompletedTask);

            var dto = new UsuarioCreateDTO
            {
                Nome = "John Doe",
                Email = "  John.Doe@Example.COM ",
                Senha = "segredo123"
            };

            // Act
            await _service.Create(dto);

            // Assert
            Assert.NotNull(usuarioCriado);
            Assert.NotEqual(Guid.Empty, usuarioCriado.Id);
            Assert.Equal("john.doe@example.com", usuarioCriado.Email);
        }

        [Fact]
        public async Task Update_UsuarioExistente_DeveAtualizarNomeEEmail()
        {
            // Arrange
            var id = Guid.NewGuid();
            var usuario = new Usuario { Id = id, Nome = "John Doe", Email = "john.doe@example.com" };

            _repoMock.Setup(r => r.GetById(id)).ReturnsAsync(usuario);
            _repoMock.Setup(r => r.Update(It.IsAny<Usuario>())).Returns(Task.CompletedTask);

            var dto = new UsuarioUpdateDTO { Nome = "  Novo Nome  ", Email = "New.Email@Example.com" };

            // Act
            await _service.Update(id, dto);

            // Assert
            Assert.Equal("Novo Nome", usuario.Nome);
            Assert.Equal("new.email@example.com", usuario.Email);

            _repoMock.Verify(r => r.Update(usuario), Times.Once);
        }

        [Fact]
        public async Task Delete_UsuarioInexistente_DeveLancarNotFoundException()
        {
            // Arrange
            _repoMock.Setup(r => r.GetById(It.IsAny<Guid>()))
                     .ReturnsAsync((Usuario?)null);

            // Act + Assert
            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.Delete(Guid.NewGuid())
            );
        }

        [Fact]
        public async Task Create_DeveArmazenarSenhaComHashEPerfilUser()
        {
            // Arrange
            Usuario? usuarioCriado = null;

            _repoMock.Setup(r => r.Add(It.IsAny<Usuario>()))
                     .Callback<Usuario>(u => usuarioCriado = u)
                     .Returns(Task.CompletedTask);

            var dto = new UsuarioCreateDTO { Nome = "John Doe", Email = "john.doe@example.com", Senha = "segredo123" };

            // Act
            await _service.Create(dto);

            // Assert
            Assert.NotNull(usuarioCriado);
            Assert.NotEqual("segredo123", usuarioCriado.Senha);
            Assert.True(BCrypt.Net.BCrypt.Verify("segredo123", usuarioCriado.Senha));
            Assert.Equal(Roles.User, usuarioCriado.Role);
        }

        [Fact]
        public async Task Create_EmailJaCadastrado_DeveLancarValidationException()
        {
            // Arrange
            _repoMock.Setup(r => r.GetByEmail("john.doe@example.com"))
                     .ReturnsAsync(new Usuario { Id = Guid.NewGuid(), Email = "john.doe@example.com" });

            var dto = new UsuarioCreateDTO { Nome = "John Doe", Email = "john.doe@example.com", Senha = "segredo123" };

            // Act + Assert
            await Assert.ThrowsAsync<ValidationException>(() => _service.Create(dto));
            _repoMock.Verify(r => r.Add(It.IsAny<Usuario>()), Times.Never);
        }

        [Fact]
        public async Task Update_EmailDeOutroUsuario_DeveLancarValidationException()
        {
            // Arrange
            var id = Guid.NewGuid();
            _repoMock.Setup(r => r.GetById(id))
                     .ReturnsAsync(new Usuario { Id = id, Nome = "John Doe", Email = "john.doe@example.com" });
            _repoMock.Setup(r => r.GetByEmail("jane.smith@example.com"))
                     .ReturnsAsync(new Usuario { Id = Guid.NewGuid(), Email = "jane.smith@example.com" });

            var dto = new UsuarioUpdateDTO { Nome = "John Doe", Email = "jane.smith@example.com" };

            // Act + Assert
            await Assert.ThrowsAsync<ValidationException>(() => _service.Update(id, dto));
        }

        [Fact]
        public async Task Update_ComNovaSenha_DeveArmazenarHash()
        {
            // Arrange
            var id = Guid.NewGuid();
            var usuario = new Usuario { Id = id, Nome = "John Doe", Email = "john.doe@example.com", Senha = "hash-antigo" };
            _repoMock.Setup(r => r.GetById(id)).ReturnsAsync(usuario);

            var dto = new UsuarioUpdateDTO { Nome = "John Doe", Email = "john.doe@example.com", Senha = "novaSenha123" };

            // Act
            await _service.Update(id, dto);

            // Assert
            Assert.True(BCrypt.Net.BCrypt.Verify("novaSenha123", usuario.Senha));
        }
    }
}
