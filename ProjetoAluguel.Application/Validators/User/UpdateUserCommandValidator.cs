using FluentValidation;
using ProjetoAluguel.Application.Commands.User;

namespace ProjetoAluguel.Application.Validators.User
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("ID do usuário é obrigatório");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Nome é obrigatório")
                .MaximumLength(200).WithMessage("Nome deve ter no máximo 200 caracteres")
                .MinimumLength(3).WithMessage("Nome deve ter no mínimo 3 caracteres");

            RuleFor(x => x.Document)
                .NotEmpty().WithMessage("Documento é obrigatório")
                .MaximumLength(20).WithMessage("Documento deve ter no máximo 20 caracteres")
                .Must(BeValidDocument).WithMessage("Documento inválido (CPF/CNPJ)");
        }

        private bool BeValidDocument(string document)
        {
            if (string.IsNullOrWhiteSpace(document))
                return false;

            var cleanDocument = new string(document.Where(char.IsDigit).ToArray());
            return cleanDocument.Length == 11 || cleanDocument.Length == 14;
        }
    }
}
