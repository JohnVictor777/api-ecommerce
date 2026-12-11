using ApiEcommerce.Models;

namespace ApiEcommerce.Features.Api.Produtos.Repositories
{
    public interface IProdutoRepository
    {
        Task<(List<Produto> Items, int TotalCount)> GetAll(int page = 1, int pageSize = 20);
        Task<Produto?> GetById(Guid id);
        Task Add(Produto produto);
        Task Update(Produto produto);
        Task Delete(Guid id);
    }
}
