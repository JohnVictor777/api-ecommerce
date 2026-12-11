namespace ApiEcommerce.DTOs
{
    public class ProdutoResponseDTO
    {
        public Guid Id { get; set; }
        public string Nome { get; set; } = string.Empty;
        public int Estoque { get; set; }
        public decimal Preco { get; set; }
    }
}
