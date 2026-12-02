using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using ApiEcommerce.DTOs;

namespace ApiEcommerce.Tests.Integration
{
    [Collection(ApiCollection.Nome)]
    public class AuthIntegrationTests
    {
        private readonly ApiFactory _factory;

        public AuthIntegrationTests(ApiFactory factory) => _factory = factory;

        private record TokenResponse(string Token);

        private static string NovoEmail() => $"usuario-{Guid.NewGuid():N}@teste.com";

        private async Task<UsuarioResponseDTO> Cadastrar(HttpClient client, string email, string senha = "Senha123!")
        {
            var response = await client.PostAsJsonAsync("/api/Usuario", new { nome = "Usuário Teste", email, senha });
            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            return (await response.Content.ReadFromJsonAsync<UsuarioResponseDTO>())!;
        }

        private async Task<HttpClient> ClienteAutenticado(string email, string senha)
        {
            var client = _factory.CreateClient();
            var response = await client.PostAsJsonAsync("/api/Auth/login", new { email, senha });
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);

            var body = await response.Content.ReadFromJsonAsync<TokenResponse>();
            client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", body!.Token);
            return client;
        }

        [Fact]
        public async Task Cadastro_SempreCriaUsuarioComRoleUser()
        {
            var usuario = await Cadastrar(_factory.CreateClient(), NovoEmail());

            Assert.Equal("User", usuario.Role);
        }

        [Fact]
        public async Task Login_ComSenhaErrada_Retorna401()
        {
            var client = _factory.CreateClient();
            var email = NovoEmail();
            await Cadastrar(client, email);

            var response = await client.PostAsJsonAsync("/api/Auth/login", new { email, senha = "senha-errada" });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Login_ComEmailInexistente_Retorna401()
        {
            var response = await _factory.CreateClient()
                .PostAsJsonAsync("/api/Auth/login", new { email = NovoEmail(), senha = "Senha123!" });

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task RotaProtegida_SemToken_Retorna401()
        {
            var response = await _factory.CreateClient().GetAsync($"/api/Usuario/{Guid.NewGuid()}");

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task UsuarioLogado_AcessaOProprioCadastro()
        {
            var email = NovoEmail();
            var usuario = await Cadastrar(_factory.CreateClient(), email);
            var client = await ClienteAutenticado(email, "Senha123!");

            var response = await client.GetAsync($"/api/Usuario/{usuario.Id}");

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UsuarioComum_NaoAcessaCadastroDeOutroUsuario_Retorna403()
        {
            var anonimo = _factory.CreateClient();
            var email = NovoEmail();
            await Cadastrar(anonimo, email);
            var outro = await Cadastrar(anonimo, NovoEmail());
            var client = await ClienteAutenticado(email, "Senha123!");

            var response = await client.GetAsync($"/api/Usuario/{outro.Id}");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task UsuarioComum_NaoListaUsuarios_Retorna403()
        {
            var email = NovoEmail();
            await Cadastrar(_factory.CreateClient(), email);
            var client = await ClienteAutenticado(email, "Senha123!");

            var response = await client.GetAsync("/api/Usuario");

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task UsuarioComum_NaoCriaProduto_Retorna403()
        {
            var email = NovoEmail();
            await Cadastrar(_factory.CreateClient(), email);
            var client = await ClienteAutenticado(email, "Senha123!");

            var response = await client.PostAsJsonAsync("/api/Produto", new { nome = "Teclado", preco = 150.00m, estoque = 10 });

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Admin_ListaUsuariosECriaProduto()
        {
            var client = await ClienteAutenticado(ApiFactory.AdminEmail, ApiFactory.AdminSenha);

            var listagem = await client.GetAsync("/api/Usuario");
            var criacao = await client.PostAsJsonAsync("/api/Produto", new { nome = "Teclado", preco = 150.00m, estoque = 10 });

            Assert.Equal(HttpStatusCode.OK, listagem.StatusCode);
            Assert.Equal(HttpStatusCode.Created, criacao.StatusCode);
        }
    }
}
