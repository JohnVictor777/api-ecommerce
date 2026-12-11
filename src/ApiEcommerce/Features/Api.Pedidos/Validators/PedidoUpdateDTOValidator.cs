using ApiEcommerce.Features.Api.Pedidos.DTOs.Update;
using FluentValidation;

namespace ApiEcommerce.Features.Api.Pedidos.Validators
{
    public class PedidoUpdateDTOValidator : AbstractValidator<PedidoUpdateDTO>
    {
        public PedidoUpdateDTOValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Status do pedido inválido.");
        }
    }
}
