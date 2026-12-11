using ApiEcommerce.Features.Api.Pagamentos.DTOs.Create;
using FluentValidation;

namespace ApiEcommerce.Features.Api.Pagamentos.Validators
{
    public class PagamentoCreateDTOValidator : AbstractValidator<PagamentoCreateDTO>
    {
        public PagamentoCreateDTOValidator()
        {
            RuleFor(x => x.PedidoId)
                .NotEmpty().WithMessage("O pedido é obrigatório.");
        }
    }
}
