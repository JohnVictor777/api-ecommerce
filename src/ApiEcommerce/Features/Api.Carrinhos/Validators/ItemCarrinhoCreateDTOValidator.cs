using ApiEcommerce.DTOs;
using FluentValidation;

namespace ApiEcommerce.Features.Api.Carrinhos.Validators
{
    public class ItemCarrinhoCreateDTOValidator : AbstractValidator<ItemCarrinhoCreateDTO>
    {
        public ItemCarrinhoCreateDTOValidator()
        {
            RuleFor(x => x.ProdutoId)
                .NotEmpty().WithMessage("O ID do produto é obrigatório.");

            RuleFor(x => x.Quantidade)
                .GreaterThanOrEqualTo(1).WithMessage("A quantidade deve ser no mínimo 1.");
        }
    }
}
