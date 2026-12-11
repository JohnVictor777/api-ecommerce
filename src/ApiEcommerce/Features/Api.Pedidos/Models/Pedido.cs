using static ApiEcommerce.Models.Enum;

namespace ApiEcommerce.Models
{
    public class Pedido
    {
        public Guid Id { get; set; }
        public Guid UsuarioId { get; set; }
        public Usuario Usuario { get; set; } = null!;
        public DateTime DataPedido { get; set; }
        public decimal Total { get; set; }

        public StatusPedido Status { get; set; }
        public List<ItemPedido> Itens { get; set; } = new();
        public Pagamento? Pagamento { get; set; }
    }
}
