namespace ApiEcommerce.DTOs
{
    public class CarrinhoCreateDTO
    {
        public required List<ItemCarrinhoCreateDTO> Itens { get; set; }
    }
}
