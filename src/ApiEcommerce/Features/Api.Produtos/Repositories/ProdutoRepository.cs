using ApiEcommerce.Data;
using ApiEcommerce.Features.Api.Produtos.Repositories;
using ApiEcommerce.Models;
using ApiEcommerce.Shared.Exceptions;
using ApiEcommerce.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Repositories
{
    public class ProdutoRepository : IProdutoRepository
    {
        private readonly ConnectionFactory _context;

        public ProdutoRepository(ConnectionFactory context)
        {
            _context = context;
        }

        public async Task<(List<Produto> Items, int TotalCount)> GetAll(int page = 1, int pageSize = 20)
        {
            var (normalizedPage, normalizedSize) = PagedResult<Produto>.Normalize(page, pageSize);
            var query = _context.Produtos.AsNoTracking();

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(p => p.Nome)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Produto?> GetById(Guid id)
        {
            return await _context.Produtos.FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task Add(Produto produto)
        {
            await _context.Produtos.AddAsync(produto);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Produto produto)
        {
            _context.Produtos.Update(produto);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var produto = await _context.Produtos.FindAsync(id);
            if (produto == null)
                throw new NotFoundException("Produto não encontrado");

            _context.Produtos.Remove(produto);
            await _context.SaveChangesAsync();
        }
    }
}
