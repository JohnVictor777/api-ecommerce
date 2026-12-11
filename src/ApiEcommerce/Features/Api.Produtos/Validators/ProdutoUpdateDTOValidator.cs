using ApiEcommerce.Features.Api.Produtos.DTOs.Update;
using FluentValidation;

namespace ApiEcommerce.Features.Api.Produtos.Validators
{
    public class ProdutoUpdateDTOValidator : AbstractValidator<ProdutoUpdateDTO>
    {
        public ProdutoUpdateDTOValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome do produto é obrigatório.")
                .Length(3, 100).WithMessage("O nome do produto deve ter entre 3 e 100 caracteres.");

            RuleFor(x => x.Preco)
                .GreaterThan(0).WithMessage("O preço do produto deve ser maior que zero.");

            RuleFor(x => x.Estoque)
                .GreaterThanOrEqualTo(0).WithMessage("O estoque do produto não pode ser negativo.");
        }
    }
}
