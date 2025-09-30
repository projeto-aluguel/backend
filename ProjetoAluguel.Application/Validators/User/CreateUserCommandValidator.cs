using FluentValidation;
using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Validators.User
{
    public class CreateUserCommandValidator : AbstractValidator<CreateUserCommand>
    {
        public CreateUserCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Nome é obrigatório")
                .MaximumLength(200).WithMessage("Nome deve ter no máximo 200 caracteres")
                .MinimumLength(3).WithMessage("Nome deve ter no mínimo 3 caracteres");

            RuleFor(x => x.Document)
                .NotEmpty().WithMessage("Documento é obrigatório")
                .MaximumLength(20).WithMessage("Documento deve ter no máximo 20 caracteres")
                .Must(BeValidDocument).WithMessage("Documento inválido (CPF/CNPJ)");

            RuleFor(x => x.UserType)
                .IsInEnum().WithMessage("Tipo de usuário inválido")
                .NotEqual(UserTypeEnum.Tenant).When(x => x.UserType == UserTypeEnum.Landlord)
                .WithMessage("Tipo de usuário deve ser Inquilino ou Proprietário");
        }

        private bool BeValidDocument(string document)
        {
            if (string.IsNullOrWhiteSpace(document))
                return false;

            // Remove caracteres não numéricos
            var cleanDocument = new string(document.Where(char.IsDigit).ToArray());

            // Valida CPF (11 dígitos) ou CNPJ (14 dígitos)
            return cleanDocument.Length == 11 || cleanDocument.Length == 14;
        }
    }
}
