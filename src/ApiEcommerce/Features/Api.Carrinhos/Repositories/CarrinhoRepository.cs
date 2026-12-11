using ApiEcommerce.Data;
using ApiEcommerce.Features.Api.Carrinhos.Repositories;
using ApiEcommerce.Models;
using ApiEcommerce.Shared.Exceptions;
using ApiEcommerce.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Repositories
{
    public class CarrinhoRepository : ICarrinhoRepository
    {
        private readonly ConnectionFactory _context;

        public CarrinhoRepository(ConnectionFactory context)
        {
            _context = context;
        }

        public async Task<(List<Carrinho> Items, int TotalCount)> GetAll(int page = 1, int pageSize = 20, Guid? usuarioId = null)
        {
            var (normalizedPage, normalizedSize) = PagedResult<Carrinho>.Normalize(page, pageSize);

            IQueryable<Carrinho> query = _context.Carrinhos
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto)
                .AsNoTracking();

            if (usuarioId.HasValue)
            {
                query = query.Where(c => c.UsuarioId == usuarioId.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(c => c.Id)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Carrinho?> GetById(Guid id, bool asNoTracking = true)
        {
            IQueryable<Carrinho> query = _context.Carrinhos
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto);

            if (asNoTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Carrinho?> GetByUsuarioId(Guid usuarioId, bool asNoTracking = true)
        {
            IQueryable<Carrinho> query = _context.Carrinhos
                .Include(c => c.Itens)
                .ThenInclude(i => i.Produto);

            if (asNoTracking)
            {
                query = query.AsNoTracking();
            }

            return await query.FirstOrDefaultAsync(c => c.UsuarioId == usuarioId);
        }

        public async Task Add(Carrinho carrinho)
        {
            await _context.Carrinhos.AddAsync(carrinho);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Carrinho carrinho)
        {
            var itensAntigos = _context.ItensCarrinho
                .Where(i => i.CarrinhoId == carrinho.Id);

            _context.ItensCarrinho.RemoveRange(itensAntigos);

            await _context.ItensCarrinho.AddRangeAsync(carrinho.Itens);

            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var carrinho = await _context.Carrinhos.FindAsync(id);
            if (carrinho == null)
                throw new NotFoundException("Carrinho não encontrado");

            _context.Carrinhos.Remove(carrinho);
            await _context.SaveChangesAsync();
        }
    }
}
