using ApiEcommerce.Features.Api.Pagamentos.DTOs.Response;
using ApiEcommerce.Models;

namespace ApiEcommerce.Features.Api.Pagamentos.Repositories
{
    public interface IPagamentoRepository
    {
        Task<(List<PagamentoResponseDTO> Items, int TotalCount)> GetAll(int page = 1, int pageSize = 20, Guid? usuarioId = null);
        Task<PagamentoResponseDTO?> GetById(Guid id);
        Task<Pagamento?> GetEntityById(Guid id);
        Task<Pagamento?> GetByPedidoId(Guid pedidoId);
        Task Add(Pagamento pagamento);
        Task Update(Pagamento pagamento);
        Task Delete(Guid id);
    }
}
