using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Carrinhos.DTOs.Update;
using ApiEcommerce.Shared.Models;

namespace ApiEcommerce.Features.Api.Carrinhos.Services
{
    public interface ICarrinhoService
    {
        Task<PagedResult<CarrinhoResponseDTO>> GetAll(Guid? usuarioId = null, int page = 1, int pageSize = 20);
        Task<CarrinhoResponseDTO> GetById(Guid id, Guid currentUserId, bool isAdmin);
        Task<CarrinhoResponseDTO> Create(Guid usuarioId, CarrinhoCreateDTO dto);
        Task Update(Guid id, Guid currentUserId, bool isAdmin, CarrinhoUpdateDTO dto);
        Task Delete(Guid id, Guid currentUserId, bool isAdmin);
    }
}
