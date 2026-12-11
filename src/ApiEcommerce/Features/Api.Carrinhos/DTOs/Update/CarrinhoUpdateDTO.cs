using ApiEcommerce.DTOs;

namespace ApiEcommerce.Features.Api.Carrinhos.DTOs.Update
{
    public class CarrinhoUpdateDTO
    {
        public required List<ItemCarrinhoUpdateDTO> Itens { get; set; }
    }
}
