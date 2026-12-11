namespace ApiEcommerce.Features.Api.Carrinhos.DTOs.Update
{
    public class ItemCarrinhoUpdateDTO
    {
        public Guid ProdutoId { get; set; }
        public int Quantidade { get; set; }
    }
}
