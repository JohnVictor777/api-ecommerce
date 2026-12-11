using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Carrinhos.Repositories;
using ApiEcommerce.Features.Api.Pedidos.DTOs.Update;
using ApiEcommerce.Features.Api.Pedidos.Repositories;
using ApiEcommerce.Features.Api.Pedidos.Services;
using ApiEcommerce.Features.Api.Produtos.Repositories;
using ApiEcommerce.Features.Api.Usuarios.Repositories;
using ApiEcommerce.Models;
using ApiEcommerce.Shared.Exceptions;
using ApiEcommerce.Shared.Models;
using static ApiEcommerce.Models.Enum;

namespace ApiEcommerce.Services
{
    public class PedidoService : IPedidoService
    {
        private readonly IPedidoRepository _repository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly ICarrinhoRepository _carrinhoRepository;

        public PedidoService(
            IPedidoRepository repository,
            IProdutoRepository produtoRepository,
            IUsuarioRepository usuarioRepository,
            ICarrinhoRepository carrinhoRepository)
        {
            _repository = repository;
            _produtoRepository = produtoRepository;
            _usuarioRepository = usuarioRepository;
            _carrinhoRepository = carrinhoRepository;
        }

        public async Task<PagedResult<PedidoResponseDTO>> GetAll(Guid? usuarioId = null, int page = 1, int pageSize = 20)
        {
            var (normalizedPage, normalizedSize) = PagedResult<PedidoResponseDTO>.Normalize(page, pageSize);
            var (pedidos, totalCount) = await _repository.GetAll(normalizedPage, normalizedSize, usuarioId);

            return new PagedResult<PedidoResponseDTO>
            {
                Items = pedidos.Select(p => ToDTO(p)).ToList(),
                Page = normalizedPage,
                PageSize = normalizedSize,
                TotalCount = totalCount
            };
        }

        public async Task<PedidoResponseDTO?> GetById(Guid id, Guid currentUserId, bool isAdmin)
        {
            var pedido = await _repository.GetById(id);
            if (pedido == null)
                return null;

            GarantirAcesso(pedido, currentUserId, isAdmin);

            return ToDTO(pedido);
        }

        public async Task<PedidoResponseDTO> Create(Guid usuarioId, PedidoCreateDTO dto)
        {
            return await CriarPedidoInterno(
                usuarioId,
                dto.Itens.Select(i => (i.ProdutoId, i.Quantidade)));
        }

        public async Task<PedidoResponseDTO> CheckoutFromCarrinho(Guid usuarioId)
        {
            var carrinho = await _carrinhoRepository.GetByUsuarioId(usuarioId);
            if (carrinho == null || carrinho.Itens.Count == 0)
                throw new NotFoundException("Carrinho não encontrado ou vazio.");

            var pedido = await CriarPedidoInterno(
                usuarioId,
                carrinho.Itens.Select(i => (i.ProdutoId, i.Quantidade)));

            await _carrinhoRepository.Delete(carrinho.Id);

            return pedido;
        }

        public async Task Update(Guid id, PedidoUpdateDTO dto)
        {
            var pedido = await _repository.GetById(id);
            if (pedido == null)
                throw new NotFoundException("Pedido não encontrado");

            if (!System.Enum.IsDefined(typeof(StatusPedido), dto.Status))
                throw new ValidationException("Status inválido");

            if (pedido.Status == StatusPedido.Cancelado && dto.Status != StatusPedido.Cancelado)
                throw new ValidationException("Não é possível alterar o status de um pedido já cancelado.");

            if (pedido.Status != StatusPedido.Cancelado && dto.Status == StatusPedido.Cancelado)
                await RestaurarEstoque(pedido.Itens);

            pedido.Status = dto.Status;
            await _repository.Update(pedido);
        }

        public async Task Cancelar(Guid id, Guid currentUserId, bool isAdmin)
        {
            var pedido = await _repository.GetById(id);
            if (pedido == null)
                throw new NotFoundException("Pedido não encontrado");

            GarantirAcesso(pedido, currentUserId, isAdmin);

            if (pedido.Status == StatusPedido.Cancelado)
                throw new ValidationException("O pedido já está cancelado.");

            if (pedido.Status == StatusPedido.Entregue)
                throw new ValidationException("Não é possível cancelar um pedido já entregue.");

            if (!isAdmin && pedido.Status != StatusPedido.Pendente)
                throw new ValidationException("Apenas pedidos pendentes podem ser cancelados pelo cliente.");

            await RestaurarEstoque(pedido.Itens);
            pedido.Status = StatusPedido.Cancelado;
            await _repository.Update(pedido);
        }

        public async Task Delete(Guid id)
        {
            var pedido = await _repository.GetById(id);
            if (pedido == null)
                throw new NotFoundException("Pedido não encontrado");

            if (pedido.Status != StatusPedido.Cancelado && pedido.Status != StatusPedido.Entregue)
                await RestaurarEstoque(pedido.Itens);

            await _repository.Delete(id);
        }

        private async Task<PedidoResponseDTO> CriarPedidoInterno(
            Guid usuarioId,
            IEnumerable<(Guid ProdutoId, int Quantidade)> itensEntrada)
        {
            var usuario = await _usuarioRepository.GetById(usuarioId);
            if (usuario == null)
                throw new NotFoundException("Usuário não encontrado");

            var itensAgrupados = itensEntrada
                .GroupBy(i => i.ProdutoId)
                .Select(g => (ProdutoId: g.Key, Quantidade: g.Sum(x => x.Quantidade)))
                .ToList();

            if (itensAgrupados.Count == 0)
                throw new ValidationException("O pedido deve conter pelo menos um item.");

            // Valida todos os produtos e estoques antes de efetuar qualquer baixa
            var produtosValidados = new List<(Produto Produto, int Quantidade)>();
            foreach (var (produtoId, quantidade) in itensAgrupados)
            {
                var produto = await _produtoRepository.GetById(produtoId);
                if (produto == null)
                    throw new NotFoundException("Produto não encontrado");

                if (produto.Estoque < quantidade)
                    throw new ValidationException($"Estoque insuficiente para o produto '{produto.Nome}'. Disponível: {produto.Estoque}.");

                produtosValidados.Add((produto, quantidade));
            }

            var pedidoId = Guid.NewGuid();
            var itens = new List<ItemPedido>();
            var nomesProdutos = new Dictionary<Guid, string>();

            foreach (var (produto, quantidade) in produtosValidados)
            {
                produto.Estoque -= quantidade;
                await _produtoRepository.Update(produto);

                nomesProdutos[produto.Id] = produto.Nome;

                itens.Add(new ItemPedido
                {
                    Id = Guid.NewGuid(),
                    PedidoId = pedidoId,
                    ProdutoId = produto.Id,
                    Quantidade = quantidade,
                    PrecoUnitario = produto.Preco
                });
            }

            var pedido = new Pedido
            {
                Id = pedidoId,
                UsuarioId = usuarioId,
                DataPedido = DateTime.UtcNow,
                Status = StatusPedido.Pendente,
                Itens = itens,
                Total = itens.Sum(i => i.Quantidade * i.PrecoUnitario)
            };

            await _repository.Add(pedido);

            return ToDTO(pedido, nomesProdutos);
        }

        private async Task RestaurarEstoque(IEnumerable<ItemPedido> itens)
        {
            foreach (var item in itens)
            {
                var produto = await _produtoRepository.GetById(item.ProdutoId);
                if (produto == null)
                    continue;

                produto.Estoque += item.Quantidade;
                await _produtoRepository.Update(produto);
            }
        }

        private static void GarantirAcesso(Pedido pedido, Guid currentUserId, bool isAdmin)
        {
            if (!isAdmin && pedido.UsuarioId != currentUserId)
                throw new ForbiddenException("Você não tem permissão para acessar este pedido.");
        }

        private static PedidoResponseDTO ToDTO(Pedido p, IReadOnlyDictionary<Guid, string>? nomesProdutos = null) => new()
        {
            Id = p.Id,
            UsuarioId = p.UsuarioId,
            DataPedido = p.DataPedido,
            Total = p.Total,
            Status = p.Status,
            Itens = p.Itens.Select(i => new ItemPedidoResponseDTO
            {
                ProdutoNome = i.Produto?.Nome
                    ?? (nomesProdutos != null && nomesProdutos.TryGetValue(i.ProdutoId, out var nome) ? nome : "Produto removido"),
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                ValorTotal = i.Quantidade * i.PrecoUnitario
            }).ToList()
        };
    }
}
