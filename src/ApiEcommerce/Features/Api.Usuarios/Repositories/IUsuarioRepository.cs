using ApiEcommerce.Models;

namespace ApiEcommerce.Features.Api.Usuarios.Repositories
{
    public interface IUsuarioRepository
    {
        Task<(List<Usuario> Items, int TotalCount)> GetAll(int page = 1, int pageSize = 20);
        Task<Usuario?> GetById(Guid id);
        Task<Usuario?> GetByEmail(string email);
        Task Add(Usuario usuario);
        Task Update(Usuario usuario);
        Task Delete(Guid id);
    }
}
