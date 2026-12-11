namespace ApiEcommerce.Features.Api.Produtos.DTOs.Update
{
    public class ProdutoUpdateDTO
    {
        public string Nome { get; set; } = string.Empty;
        public decimal Preco { get; set; }
        public int Estoque { get; set; }
    }
}
