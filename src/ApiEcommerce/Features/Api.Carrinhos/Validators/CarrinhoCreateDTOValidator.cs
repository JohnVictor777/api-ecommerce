using ApiEcommerce.DTOs;
using FluentValidation;

namespace ApiEcommerce.Features.Api.Carrinhos.Validators
{
    public class CarrinhoCreateDTOValidator : AbstractValidator<CarrinhoCreateDTO>
    {
        public CarrinhoCreateDTOValidator()
        {
            RuleFor(x => x.Itens)
                .NotNull().WithMessage("Pelo menos um item é obrigatório para criar um carrinho.")
                .Must(itens => itens is { Count: >= 1 })
                .WithMessage("Pelo menos um item é obrigatório para criar um carrinho.");

            RuleForEach(x => x.Itens)
                .SetValidator(new ItemCarrinhoCreateDTOValidator())
                .When(x => x.Itens != null);
        }
    }
}
