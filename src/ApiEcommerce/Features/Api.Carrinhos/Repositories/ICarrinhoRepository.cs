using ApiEcommerce.Models;

namespace ApiEcommerce.Features.Api.Carrinhos.Repositories
{
    public interface ICarrinhoRepository
    {
        Task<(List<Carrinho> Items, int TotalCount)> GetAll(int page = 1, int pageSize = 20, Guid? usuarioId = null);
        Task<Carrinho?> GetById(Guid id, bool asNoTracking = true);
        Task<Carrinho?> GetByUsuarioId(Guid usuarioId, bool asNoTracking = true);
        Task Add(Carrinho carrinho);
        Task Update(Carrinho carrinho);
        Task Delete(Guid id);
    }
}
