using ApiEcommerce.Features.Api.Pagamentos.DTOs.Create;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Response;
using ApiEcommerce.Features.Api.Pagamentos.DTOs.Update;
using ApiEcommerce.Features.Api.Pagamentos.Repositories;
using ApiEcommerce.Features.Api.Pedidos.DTOs.Update;
using ApiEcommerce.Features.Api.Pedidos.Repositories;
using ApiEcommerce.Features.Api.Pedidos.Services;
using ApiEcommerce.Models;
using ApiEcommerce.Shared.Exceptions;
using ApiEcommerce.Shared.Models;
using static ApiEcommerce.Models.Enum;

namespace ApiEcommerce.Features.Api.Pagamentos.Services
{
    public class PagamentoService : IPagamentoService
    {
        private readonly IPagamentoRepository _repository;
        private readonly IPedidoRepository _pedidoRepository;
        private readonly IPedidoService _pedidoService;

        public PagamentoService(
            IPagamentoRepository repository,
            IPedidoRepository pedidoRepository,
            IPedidoService pedidoService)
        {
            _repository = repository;
            _pedidoRepository = pedidoRepository;
            _pedidoService = pedidoService;
        }

        public async Task<PagedResult<PagamentoResponseDTO>> GetAll(Guid? usuarioId = null, int page = 1, int pageSize = 20)
        {
            var (normalizedPage, normalizedSize) = PagedResult<PagamentoResponseDTO>.Normalize(page, pageSize);
            var (pagamentos, totalCount) = await _repository.GetAll(normalizedPage, normalizedSize, usuarioId);

            return new PagedResult<PagamentoResponseDTO>
            {
                Items = pagamentos,
                Page = normalizedPage,
                PageSize = normalizedSize,
                TotalCount = totalCount
            };
        }

        public async Task<PagamentoResponseDTO?> GetById(Guid id, Guid currentUserId, bool isAdmin)
        {
            var pagamento = await _repository.GetEntityById(id);
            if (pagamento == null)
                return null;

            if (!isAdmin && pagamento.Pedido.UsuarioId != currentUserId)
                throw new ForbiddenException("Você não tem permissão para acessar este pagamento.");

            return ToDTO(pagamento);
        }

        public async Task<PagamentoResponseDTO> Create(Guid currentUserId, bool isAdmin, PagamentoCreateDTO dto)
        {
            var pedido = await _pedidoRepository.GetById(dto.PedidoId);
            if (pedido == null)
                throw new NotFoundException("Pedido não encontrado");

            if (!isAdmin && pedido.UsuarioId != currentUserId)
                throw new ForbiddenException("Você não tem permissão para pagar este pedido.");

            if (pedido.Status == StatusPedido.Cancelado)
                throw new ValidationException("Não é possível criar pagamento para um pedido cancelado.");

            if (pedido.Pagamento != null || await _repository.GetByPedidoId(dto.PedidoId) != null)
                throw new ValidationException("Este pedido já possui um pagamento registrado.");

            var pagamento = new Pagamento
            {
                Id = Guid.NewGuid(),
                PedidoId = pedido.Id,
                Valor = pedido.Total,
                Status = StatusPagamento.Pendente,
                CriadoEm = DateTime.UtcNow
            };

            await _repository.Add(pagamento);
            return ToDTO(pagamento);
        }

        public async Task<bool> Update(Guid id, PagamentoUpdateDTO dto)
        {
            var existing = await _repository.GetEntityById(id);
            if (existing == null)
                return false;

            if (!System.Enum.IsDefined(typeof(StatusPagamento), dto.Status))
                throw new ValidationException("Status de pagamento inválido.");

            existing.Status = dto.Status;
            existing.AtualizadoEm = DateTime.UtcNow;

            await _repository.Update(existing);

            if (dto.Status == StatusPagamento.Aprovado && existing.Pedido.Status == StatusPedido.Pendente)
            {
                await _pedidoService.Update(existing.PedidoId, new PedidoUpdateDTO
                {
                    Status = StatusPedido.Processando
                });
            }
            else if ((dto.Status == StatusPagamento.Recusado || dto.Status == StatusPagamento.Estornado)
                && existing.Pedido.Status != StatusPedido.Cancelado
                && existing.Pedido.Status != StatusPedido.Entregue)
            {
                await _pedidoService.Update(existing.PedidoId, new PedidoUpdateDTO
                {
                    Status = StatusPedido.Cancelado
                });
            }

            return true;
        }

        public async Task<bool> Delete(Guid id)
        {
            var pagamento = await _repository.GetById(id);
            if (pagamento == null)
                return false;

            await _repository.Delete(id);
            return true;
        }

        private static PagamentoResponseDTO ToDTO(Pagamento p) => new()
        {
            Id = p.Id,
            PedidoId = p.PedidoId,
            Valor = p.Valor,
            Status = p.Status,
            CriadoEm = p.CriadoEm,
            AtualizadoEm = p.AtualizadoEm
        };
    }
}
