using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Carrinhos.DTOs.Update;
using ApiEcommerce.Features.Api.Carrinhos.Repositories;
using ApiEcommerce.Features.Api.Carrinhos.Services;
using ApiEcommerce.Features.Api.Produtos.Repositories;
using ApiEcommerce.Features.Api.Usuarios.Repositories;
using ApiEcommerce.Models;
using ApiEcommerce.Shared.Exceptions;
using ApiEcommerce.Shared.Models;

namespace ApiEcommerce.Services
{
    public class CarrinhoService : ICarrinhoService
    {
        private readonly ICarrinhoRepository _repository;
        private readonly IProdutoRepository _produtoRepository;
        private readonly IUsuarioRepository _usuarioRepository;

        public CarrinhoService(
            ICarrinhoRepository repository,
            IProdutoRepository produtoRepository,
            IUsuarioRepository usuarioRepository)
        {
            _repository = repository;
            _produtoRepository = produtoRepository;
            _usuarioRepository = usuarioRepository;
        }

        public async Task<PagedResult<CarrinhoResponseDTO>> GetAll(Guid? usuarioId = null, int page = 1, int pageSize = 20)
        {
            var (normalizedPage, normalizedSize) = PagedResult<CarrinhoResponseDTO>.Normalize(page, pageSize);
            var (carrinhos, totalCount) = await _repository.GetAll(normalizedPage, normalizedSize, usuarioId);

            return new PagedResult<CarrinhoResponseDTO>
            {
                Items = carrinhos.Select(c => ToDTO(c)).ToList(),
                Page = normalizedPage,
                PageSize = normalizedSize,
                TotalCount = totalCount
            };
        }

        public async Task<CarrinhoResponseDTO> GetById(Guid id, Guid currentUserId, bool isAdmin)
        {
            var carrinho = await _repository.GetById(id);
            if (carrinho == null)
                throw new NotFoundException("Carrinho não encontrado");

            GarantirAcesso(carrinho, currentUserId, isAdmin);

            return ToDTO(carrinho);
        }

        public async Task<CarrinhoResponseDTO> Create(Guid usuarioId, CarrinhoCreateDTO dto)
        {
            var usuario = await _usuarioRepository.GetById(usuarioId);
            if (usuario == null)
                throw new NotFoundException("Usuário não encontrado");

            var existente = await _repository.GetByUsuarioId(usuarioId);
            if (existente != null)
                throw new ValidationException("O usuário já possui um carrinho ativo.");

            var carrinhoId = Guid.NewGuid();
            var (itens, nomesProdutos) = await MontarItensValidados(
                carrinhoId,
                dto.Itens.Select(i => (i.ProdutoId, i.Quantidade)));

            var carrinho = new Carrinho
            {
                Id = carrinhoId,
                UsuarioId = usuarioId,
                Itens = itens
            };

            await _repository.Add(carrinho);

            return ToDTO(carrinho, nomesProdutos);
        }

        public async Task Update(Guid id, Guid currentUserId, bool isAdmin, CarrinhoUpdateDTO dto)
        {
            var carrinho = await _repository.GetById(id, asNoTracking: false);
            if (carrinho == null)
                throw new NotFoundException("Carrinho não encontrado");

            GarantirAcesso(carrinho, currentUserId, isAdmin);

            var (itens, _) = await MontarItensValidados(
                carrinho.Id,
                dto.Itens.Select(i => (i.ProdutoId, i.Quantidade)));

            carrinho.Itens = itens;

            await _repository.Update(carrinho);
        }

        public async Task Delete(Guid id, Guid currentUserId, bool isAdmin)
        {
            var carrinho = await _repository.GetById(id, asNoTracking: true);
            if (carrinho == null)
                throw new NotFoundException("Carrinho não encontrado");

            GarantirAcesso(carrinho, currentUserId, isAdmin);

            await _repository.Delete(id);
        }

        private async Task<(List<ItemCarrinho> Itens, Dictionary<Guid, string> NomesProdutos)> MontarItensValidados(
            Guid carrinhoId,
            IEnumerable<(Guid ProdutoId, int Quantidade)> itensEntrada)
        {
            var itensAgrupados = itensEntrada
                .GroupBy(i => i.ProdutoId)
                .Select(g => (ProdutoId: g.Key, Quantidade: g.Sum(x => x.Quantidade)));

            var itens = new List<ItemCarrinho>();
            var nomesProdutos = new Dictionary<Guid, string>();

            foreach (var (produtoId, quantidade) in itensAgrupados)
            {
                var produto = await _produtoRepository.GetById(produtoId);
                if (produto == null)
                    throw new NotFoundException("Produto não encontrado");

                if (produto.Estoque < quantidade)
                    throw new ValidationException($"Estoque insuficiente para o produto '{produto.Nome}'. Disponível: {produto.Estoque}.");

                nomesProdutos[produto.Id] = produto.Nome;

                itens.Add(new ItemCarrinho
                {
                    Id = Guid.NewGuid(),
                    ProdutoId = produto.Id,
                    Quantidade = quantidade,
                    PrecoUnitario = produto.Preco,
                    CarrinhoId = carrinhoId
                });
            }

            return (itens, nomesProdutos);
        }

        private static void GarantirAcesso(Carrinho carrinho, Guid currentUserId, bool isAdmin)
        {
            if (!isAdmin && carrinho.UsuarioId != currentUserId)
                throw new ForbiddenException("Você não tem permissão para acessar este carrinho.");
        }

        private static CarrinhoResponseDTO ToDTO(Carrinho c, IReadOnlyDictionary<Guid, string>? nomesProdutos = null) => new()
        {
            Id = c.Id,
            UsuarioId = c.UsuarioId,
            Itens = c.Itens.Select(i => new ItemCarrinhoResponseDTO
            {
                ProdutoNome = i.Produto?.Nome
                    ?? (nomesProdutos != null && nomesProdutos.TryGetValue(i.ProdutoId, out var nome) ? nome : "Produto removido"),
                Quantidade = i.Quantidade,
                PrecoUnitario = i.PrecoUnitario,
                ValorTotal = i.Quantidade * i.PrecoUnitario
            }).ToList(),
            Total = c.Itens.Sum(i => i.Quantidade * i.PrecoUnitario)
        };
    }
}
