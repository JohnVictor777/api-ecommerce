using ApiEcommerce.Data;
using ApiEcommerce.Features.Api.Pedidos.Repositories;
using ApiEcommerce.Models;
using ApiEcommerce.Shared.Exceptions;
using ApiEcommerce.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Repositories
{
    public class PedidoRepository : IPedidoRepository
    {
        private readonly ConnectionFactory _context;

        public PedidoRepository(ConnectionFactory context)
        {
            _context = context;
        }

        public async Task<(List<Pedido> Items, int TotalCount)> GetAll(int page = 1, int pageSize = 20, Guid? usuarioId = null)
        {
            var (normalizedPage, normalizedSize) = PagedResult<Pedido>.Normalize(page, pageSize);

            IQueryable<Pedido> query = _context.Pedidos
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .Include(p => p.Pagamento)
                .AsNoTracking();

            if (usuarioId.HasValue)
            {
                query = query.Where(p => p.UsuarioId == usuarioId.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(p => p.DataPedido)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Pedido?> GetById(Guid id)
        {
            return await _context.Pedidos
                .Include(p => p.Itens)
                .ThenInclude(i => i.Produto)
                .Include(p => p.Pagamento)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task Add(Pedido pedido)
        {
            await _context.Pedidos.AddAsync(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Pedido pedido)
        {
            _context.Pedidos.Update(pedido);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var pedido = await _context.Pedidos.FindAsync(id);
            if (pedido == null)
                throw new NotFoundException("Pedido não encontrado");

            _context.Pedidos.Remove(pedido);
            await _context.SaveChangesAsync();
        }
    }
}
