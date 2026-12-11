using ApiEcommerce.DTOs;
using ApiEcommerce.Features.Api.Produtos.DTOs.Update;
using ApiEcommerce.Shared.Models;

namespace ApiEcommerce.Features.Api.Produtos.Services
{
    public interface IProdutoService
    {
        Task<PagedResult<ProdutoResponseDTO>> GetAll(int page = 1, int pageSize = 20);
        Task<ProdutoResponseDTO?> GetById(Guid id);
        Task<ProdutoResponseDTO> Create(ProdutoCreateDTO dto);
        Task Update(Guid id, ProdutoUpdateDTO dto);
        Task Delete(Guid id);
    }
}
