using static ApiEcommerce.Models.Enum;

namespace ApiEcommerce.DTOs
{
    public class PedidoResponseDTO
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public DateTime DataPedido { get; set; }
        public decimal Total { get; set; }
        public StatusPedido Status { get; set; }
        public List<ItemPedidoResponseDTO> Itens { get; set; } = new();
    }
}
