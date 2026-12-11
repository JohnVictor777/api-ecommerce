using ApiEcommerce.Features.Api.Usuarios.DTOs.Update;
using FluentValidation;

namespace ApiEcommerce.Features.Api.Usuarios.Validators
{
    public class UsuarioUpdateDTOValidator : AbstractValidator<UsuarioUpdateDTO>
    {
        public UsuarioUpdateDTOValidator()
        {
            RuleFor(x => x.Nome)
                .NotEmpty().WithMessage("O nome do usuário é obrigatório.")
                .Length(3, 100).WithMessage("O nome do usuário deve ter entre 3 e 100 caracteres.");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("O e-mail do usuário é obrigatório.")
                .EmailAddress().WithMessage("Formato de e-mail inválido.")
                .MaximumLength(256).WithMessage("O e-mail deve ter no máximo 256 caracteres.");

            RuleFor(x => x.Senha)
                .Length(6, 50).WithMessage("A senha deve ter entre 6 e 50 caracteres se informada.")
                .When(x => !string.IsNullOrEmpty(x.Senha));
        }
    }
}
