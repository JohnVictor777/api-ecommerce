using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Usuarios.DTOs.Update;
using ApiEcommerce.Shared.Models;

namespace ApiEcommerce.Features.Api.Usuarios.Services
{
    public interface IUsuarioService
    {
        Task<PagedResult<UsuarioResponseDTO>> GetAll(int page = 1, int pageSize = 20);
        Task<UsuarioResponseDTO?> GetById(Guid id);
        Task<UsuarioResponseDTO> Create(UsuarioCreateDTO usuario);
        Task Update(Guid id, UsuarioUpdateDTO usuario);
        Task Delete(Guid id);
    }
}
