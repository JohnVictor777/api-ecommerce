namespace ApiEcommerce.DTOs
{
    public class PedidoCreateDTO
    {
        public List<ItemPedidoCreateDTO> Itens { get; set; } = new();
    }
}
