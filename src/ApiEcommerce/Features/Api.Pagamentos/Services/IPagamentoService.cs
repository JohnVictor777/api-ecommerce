using ApiEcommerce.Features.Api.Pagamentos.DTOs.Create;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Response;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Update;
using ApiEcommerce.Shared.Models;

namespace ApiEcommerce.Features.Api.Pagamentos.Services
{
    public interface IPagamentoService
    {
        Task<PagedResult<PagamentoResponseDTO>> GetAll(Guid? usuarioId = null, int page = 1, int pageSize = 20);
        Task<PagamentoResponseDTO?> GetById(Guid id, Guid currentUserId, bool isAdmin);
        Task<PagamentoResponseDTO> Create(Guid currentUserId, bool isAdmin, PagamentoCreateDTO dto);
        Task<bool> Update(Guid id, PagamentoUpdateDTO dto);
        Task<bool> Delete(Guid id);
    }
}
