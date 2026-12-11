using ApiEcommerce.Data;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Response;
using ApiEcommerce.Models;
using ApiEcommerce.Shared.Exceptions;
using ApiEcommerce.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Features.Api.Pagamentos.Repositories
{
    public class PagamentoRepository : IPagamentoRepository
    {
        private readonly ConnectionFactory _context;

        public PagamentoRepository(ConnectionFactory context)
        {
            _context = context;
        }

        public async Task<(List<PagamentoResponseDTO> Items, int TotalCount)> GetAll(int page = 1, int pageSize = 20, Guid? usuarioId = null)
        {
            var (normalizedPage, normalizedSize) = PagedResult<PagamentoResponseDTO>.Normalize(page, pageSize);

            IQueryable<Pagamento> query = _context.Pagamentos
                .AsNoTracking();

            if (usuarioId.HasValue)
            {
                query = query.Where(p => p.Pedido.UsuarioId == usuarioId.Value);
            }

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderByDescending(p => p.CriadoEm)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .Select(p => new PagamentoResponseDTO
                {
                    Id = p.Id,
                    PedidoId = p.PedidoId,
                    Valor = p.Valor,
                    Status = p.Status,
                    CriadoEm = p.CriadoEm,
                    AtualizadoEm = p.AtualizadoEm
                })
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<PagamentoResponseDTO?> GetById(Guid id)
        {
            return await _context.Pagamentos
                .AsNoTracking()
                .Where(p => p.Id == id)
                .Select(p => new PagamentoResponseDTO
                {
                    Id = p.Id,
                    PedidoId = p.PedidoId,
                    Valor = p.Valor,
                    Status = p.Status,
                    CriadoEm = p.CriadoEm,
                    AtualizadoEm = p.AtualizadoEm
                })
                .FirstOrDefaultAsync();
        }

        public async Task<Pagamento?> GetEntityById(Guid id)
        {
            return await _context.Pagamentos
                .Include(p => p.Pedido)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<Pagamento?> GetByPedidoId(Guid pedidoId)
        {
            return await _context.Pagamentos
                .AsNoTracking()
                .FirstOrDefaultAsync(p => p.PedidoId == pedidoId);
        }

        public async Task Add(Pagamento pagamento)
        {
            await _context.Pagamentos.AddAsync(pagamento);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Pagamento pagamento)
        {
            _context.Pagamentos.Update(pagamento);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var pagamento = await _context.Pagamentos.FindAsync(id);
            if (pagamento == null)
                throw new NotFoundException("Pagamento não encontrado");

            _context.Pagamentos.Remove(pagamento);
            await _context.SaveChangesAsync();
        }
    }
}
