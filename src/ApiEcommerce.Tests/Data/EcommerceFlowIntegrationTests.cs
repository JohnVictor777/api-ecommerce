using ApiEcommerce.Data;
using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Create;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Update;
using ApiEcommerce.Features.Api.Pagamentos.Repositories;
using ApiEcommerce.Features.Api.Pagamentos.Services;
using ApiEcommerce.Repositories;
using ApiEcommerce.Services;
using Microsoft.EntityFrameworkCore;
using static ApiEcommerce.Models.Enum;

namespace ApiEcommerce.Tests.Data
{
    public class EcommerceFlowIntegrationTests
    {
        private static ConnectionFactory CriarContextoEmMemoria()
        {
            var options = new DbContextOptionsBuilder<ConnectionFactory>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new ConnectionFactory(options);
        }

        [Fact]
        public async Task FluxoCompleto_CadastroCarrinhoCheckoutPagamentoECancelamento_DevePersistirCorretamente()
        {
            await using var context = CriarContextoEmMemoria();

            var usuarioRepo = new UsuarioRepository(context);
            var produtoRepo = new ProdutoRepository(context);
            var carrinhoRepo = new CarrinhoRepository(context);
            var pedidoRepo = new PedidoRepository(context);
            var pagamentoRepo = new PagamentoRepository(context);

            var usuarioService = new UsuarioService(usuarioRepo);
            var produtoService = new ProdutoService(produtoRepo);
            var carrinhoService = new CarrinhoService(carrinhoRepo, produtoRepo, usuarioRepo);
            var pedidoService = new PedidoService(pedidoRepo, produtoRepo, usuarioRepo, carrinhoRepo);
            var pagamentoService = new PagamentoService(pagamentoRepo, pedidoRepo, pedidoService);

            // 1. Cadastra usuário e produto
            var usuario = await usuarioService.Create(new UsuarioCreateDTO
            {
                Nome = "Maria Silva",
                Email = "Maria@Teste.com",
                Senha = "SenhaSegura123"
            });

            var produto = await produtoService.Create(new ProdutoCreateDTO
            {
                Nome = "Teclado Mecânico",
                Preco = 350m,
                Estoque = 5
            });

            // 2. Cria carrinho para o usuário
            var carrinho = await carrinhoService.Create(usuario.Id, new CarrinhoCreateDTO
            {
                Itens = [new ItemCarrinhoCreateDTO { ProdutoId = produto.Id, Quantidade = 2 }]
            });
            Assert.Equal(700m, carrinho.Total);

            // 3. Checkout: converte carrinho em pedido, baixa estoque e remove carrinho
            var pedido = await pedidoService.CheckoutFromCarrinho(usuario.Id);
            Assert.Equal(700m, pedido.Total);
            Assert.Equal(StatusPedido.Pendente, pedido.Status);

            var produtoAposCheckout = await produtoService.GetById(produto.Id);
            Assert.Equal(3, produtoAposCheckout!.Estoque);
            Assert.Null(await carrinhoRepo.GetByUsuarioId(usuario.Id));

            // 4. Pagamento criado com valor real do pedido e aprovação sincroniza status do pedido
            var pagamento = await pagamentoService.Create(usuario.Id, isAdmin: false, new PagamentoCreateDTO
            {
                PedidoId = pedido.Id
            });
            Assert.Equal(700m, pagamento.Valor);

            var aprovado = await pagamentoService.Update(pagamento.Id, new PagamentoUpdateDTO
            {
                Status = StatusPagamento.Aprovado
            });
            Assert.True(aprovado);

            var pedidoProcessando = await pedidoService.GetById(pedido.Id, usuario.Id, isAdmin: false);
            Assert.Equal(StatusPedido.Processando, pedidoProcessando!.Status);

            // 5. Estorno cancela o pedido e devolve o estoque
            await pagamentoService.Update(pagamento.Id, new PagamentoUpdateDTO
            {
                Status = StatusPagamento.Estornado
            });

            var pedidoCancelado = await pedidoService.GetById(pedido.Id, usuario.Id, isAdmin: false);
            Assert.Equal(StatusPedido.Cancelado, pedidoCancelado!.Status);

            var produtoAposEstorno = await produtoService.GetById(produto.Id);
            Assert.Equal(5, produtoAposEstorno!.Estoque);
        }
    }
}
