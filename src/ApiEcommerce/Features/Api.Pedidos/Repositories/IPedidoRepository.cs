using ApiEcommerce.Models;

namespace ApiEcommerce.Features.Api.Pedidos.Repositories
{
    public interface IPedidoRepository
    {
        Task<(List<Pedido> Items, int TotalCount)> GetAll(int page = 1, int pageSize = 20, Guid? usuarioId = null);
        Task<Pedido?> GetById(Guid id);
        Task Add(Pedido pedido);
        Task Update(Pedido pedido);
        Task Delete(Guid id);
    }
}
