using ApiEcommerce.DTOs;
using FluentValidation;

namespace ApiEcommerce.Features.Api.Pedidos.Validators
{
    public class PedidoCreateDTOValidator : AbstractValidator<PedidoCreateDTO>
    {
        public PedidoCreateDTOValidator()
        {
            RuleFor(x => x.Itens)
                .NotNull().WithMessage("Pelo menos um item é obrigatório para criar um pedido.")
                .Must(itens => itens is { Count: >= 1 })
                .WithMessage("Pelo menos um item é obrigatório para criar um pedido.");

            RuleForEach(x => x.Itens)
                .SetValidator(new ItemPedidoCreateDTOValidator())
                .When(x => x.Itens != null);
        }
    }
}
