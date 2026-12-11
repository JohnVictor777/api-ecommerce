using ApiEcommerce.Data;
using ApiEcommerce.Features.Api.Usuarios.Repositories;
using ApiEcommerce.Models;
using ApiEcommerce.Shared.Exceptions;
using ApiEcommerce.Shared.Models;
using Microsoft.EntityFrameworkCore;

namespace ApiEcommerce.Repositories
{
    public class UsuarioRepository : IUsuarioRepository
    {
        private readonly ConnectionFactory _context;

        public UsuarioRepository(ConnectionFactory context)
        {
            _context = context;
        }

        public async Task<(List<Usuario> Items, int TotalCount)> GetAll(int page = 1, int pageSize = 20)
        {
            var (normalizedPage, normalizedSize) = PagedResult<Usuario>.Normalize(page, pageSize);
            var query = _context.Usuarios.AsNoTracking();

            var totalCount = await query.CountAsync();
            var items = await query
                .OrderBy(u => u.Email)
                .Skip((normalizedPage - 1) * normalizedSize)
                .Take(normalizedSize)
                .ToListAsync();

            return (items, totalCount);
        }

        public async Task<Usuario?> GetById(Guid id)
        {
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Id == id);
        }

        public async Task<Usuario?> GetByEmail(string email)
        {
            var normalizedEmail = email.Trim().ToLowerInvariant();
            return await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == normalizedEmail);
        }

        public async Task Add(Usuario usuario)
        {
            await _context.Usuarios.AddAsync(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task Update(Usuario usuario)
        {
            _context.Usuarios.Update(usuario);
            await _context.SaveChangesAsync();
        }

        public async Task Delete(Guid id)
        {
            var usuario = await _context.Usuarios.FindAsync(id);
            if (usuario == null)
                throw new NotFoundException("Usuário não encontrado");

            _context.Usuarios.Remove(usuario);
            await _context.SaveChangesAsync();
        }
    }
}
