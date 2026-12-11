using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Pedidos.DTOs.Update;
using ApiEcommerce.Shared.Models;

namespace ApiEcommerce.Features.Api.Pedidos.Services
{
    public interface IPedidoService
    {
        Task<PagedResult<PedidoResponseDTO>> GetAll(Guid? usuarioId = null, int page = 1, int pageSize = 20);
        Task<PedidoResponseDTO?> GetById(Guid id, Guid currentUserId, bool isAdmin);
        Task<PedidoResponseDTO> Create(Guid usuarioId, PedidoCreateDTO pedido);
        Task<PedidoResponseDTO> CheckoutFromCarrinho(Guid usuarioId);
        Task Update(Guid id, PedidoUpdateDTO pedido);
        Task Cancelar(Guid id, Guid currentUserId, bool isAdmin);
        Task Delete(Guid id);
    }
}
