using FluentValidation;
using ProjetoAluguel.Application.Commands.Property;

namespace ProjetoAluguel.Application.Validators.Property
{
    public class CreatePropertyCommandValidator : AbstractValidator<CreatePropertyCommand>
    {
        public CreatePropertyCommandValidator()
        {
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("Descrição é obrigatória")
                .MaximumLength(1000).WithMessage("Descrição deve ter no máximo 1000 caracteres");

            RuleFor(x => x.LandlordId)
                .NotEmpty().WithMessage("ID do proprietário é obrigatório");

            RuleFor(x => x.Address)
                .NotNull().WithMessage("Endereço é obrigatório");

            When(x => x.Address != null, () =>
            {
                RuleFor(x => x.Address.Street)
                    .NotEmpty().WithMessage("Rua é obrigatória")
                    .MaximumLength(200).WithMessage("Rua deve ter no máximo 200 caracteres");

                RuleFor(x => x.Address.Number)
                    .NotEmpty().WithMessage("Número é obrigatório");

                RuleFor(x => x.Address.District)
                    .NotEmpty().WithMessage("Bairro é obrigatório")
                    .MaximumLength(100).WithMessage("Bairro deve ter no máximo 100 caracteres");

                RuleFor(x => x.Address.City)
                    .NotEmpty().WithMessage("Cidade é obrigatória")
                    .MaximumLength(100).WithMessage("Cidade deve ter no máximo 100 caracteres");

                RuleFor(x => x.Address.State)
                    .NotEmpty().WithMessage("Estado é obrigatório")
                    .Length(2).WithMessage("Estado deve ter 2 caracteres (ex: SP, RJ)");

                RuleFor(x => x.Address.ZipCode)
                    .NotEmpty().WithMessage("CEP é obrigatório")
                    .MaximumLength(10).WithMessage("CEP deve ter no máximo 10 caracteres")
                    .Must(BeValidZipCode).WithMessage("CEP inválido");
            });

            RuleFor(x => x.ImagesUrl)
                .NotNull().WithMessage("Lista de imagens não pode ser nula")
                .Must(x => x == null || x.Count <= 20)
                .WithMessage("Máximo de 20 imagens permitidas");
        }

        private bool BeValidZipCode(string zipCode)
        {
            if (string.IsNullOrWhiteSpace(zipCode))
                return false;

            var cleanZipCode = new string(zipCode.Where(char.IsDigit).ToArray());
            return cleanZipCode.Length == 8;
        }
    }
}
