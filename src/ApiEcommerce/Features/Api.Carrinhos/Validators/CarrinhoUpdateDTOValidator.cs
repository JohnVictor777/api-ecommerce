using ApiEcommerce.Features.Api.Carrinhos.DTOs.Update;
using FluentValidation;

namespace ApiEcommerce.Features.Api.Carrinhos.Validators
{
    public class CarrinhoUpdateDTOValidator : AbstractValidator<CarrinhoUpdateDTO>
    {
        public CarrinhoUpdateDTOValidator()
        {
            RuleFor(x => x.Itens)
                .NotNull().WithMessage("A lista de itens é obrigatória.")
                .Must(itens => itens is { Count: >= 1 })
                .WithMessage("Pelo menos um item é obrigatório.");

            RuleForEach(x => x.Itens)
                .SetValidator(new ItemCarrinhoUpdateDTOValidator())
                .When(x => x.Itens != null);
        }
    }
}
