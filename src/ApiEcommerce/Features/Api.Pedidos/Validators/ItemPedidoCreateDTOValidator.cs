using ApiEcommerce.DTOs;
using FluentValidation;

namespace ApiEcommerce.Features.Api.Pedidos.Validators
{
    public class ItemPedidoCreateDTOValidator : AbstractValidator<ItemPedidoCreateDTO>
    {
        public ItemPedidoCreateDTOValidator()
        {
            RuleFor(x => x.ProdutoId)
                .NotEmpty().WithMessage("O ID do produto é obrigatório.");

            RuleFor(x => x.Quantidade)
                .InclusiveBetween(1, 999).WithMessage("A quantidade deve ser entre 1 e 999.");
        }
    }
}
