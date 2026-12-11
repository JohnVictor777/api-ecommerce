using ApiEcommerce.Features.Api.Pagamentos.DTOs.Update;
using FluentValidation;

namespace ApiEcommerce.Features.Api.Pagamentos.Validators
{
    public class PagamentoUpdateDTOValidator : AbstractValidator<PagamentoUpdateDTO>
    {
        public PagamentoUpdateDTOValidator()
        {
            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Status inválido.");
        }
    }
}
