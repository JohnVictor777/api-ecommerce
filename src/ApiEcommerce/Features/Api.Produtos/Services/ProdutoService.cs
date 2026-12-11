using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Produtos.DTOs.Update;
using ApiEcommerce.Features.Api.Produtos.Repositories;
using ApiEcommerce.Features.Api.Produtos.Services;
using ApiEcommerce.Models;
using ApiEcommerce.Shared.Exceptions;
using ApiEcommerce.Shared.Models;

namespace ApiEcommerce.Services
{
    public class ProdutoService : IProdutoService
    {
        private readonly IProdutoRepository _repository;

        public ProdutoService(IProdutoRepository repository)
        {
            _repository = repository;
        }

        public async Task<PagedResult<ProdutoResponseDTO>> GetAll(int page = 1, int pageSize = 20)
        {
            var (normalizedPage, normalizedSize) = PagedResult<ProdutoResponseDTO>.Normalize(page, pageSize);
            var (produtos, totalCount) = await _repository.GetAll(normalizedPage, normalizedSize);

            return new PagedResult<ProdutoResponseDTO>
            {
                Items = produtos.Select(ToDTO).ToList(),
                Page = normalizedPage,
                PageSize = normalizedSize,
                TotalCount = totalCount
            };
        }

        public async Task<ProdutoResponseDTO?> GetById(Guid id)
        {
            var produto = await _repository.GetById(id);
            return produto == null ? null : ToDTO(produto);
        }

        public async Task<ProdutoResponseDTO> Create(ProdutoCreateDTO dto)
        {
            var produto = new Produto
            {
                Id = Guid.NewGuid(),
                Nome = dto.Nome.Trim(),
                Preco = dto.Preco,
                Estoque = dto.Estoque
            };
            await _repository.Add(produto);

            return ToDTO(produto);
        }

        public async Task Update(Guid id, ProdutoUpdateDTO dto)
        {
            var produto = await _repository.GetById(id);
            if (produto == null)
                throw new NotFoundException("Produto não encontrado");

            produto.Nome = dto.Nome.Trim();
            produto.Preco = dto.Preco;
            produto.Estoque = dto.Estoque;

            await _repository.Update(produto);
        }

        public async Task Delete(Guid id)
        {
            var produto = await _repository.GetById(id);
            if (produto == null)
                throw new NotFoundException("Produto não encontrado");

            await _repository.Delete(id);
        }

        private static ProdutoResponseDTO ToDTO(Produto p) => new()
        {
            Id = p.Id,
            Nome = p.Nome,
            Estoque = p.Estoque,
            Preco = p.Preco
        };
    }
}
