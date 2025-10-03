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

            RuleFor(x => x.PropertyType)
                .IsInEnum().WithMessage("Tipo de propriedade inválido");

            RuleFor(x => x.Address)
                .NotNull().WithMessage("Endereço é obrigatório");

            When(x => x.Address != null, () =>
            {
                RuleFor(x => x.Address.Street)
                    .NotEmpty().WithMessage("Rua é obrigatória")
                    .MaximumLength(200).WithMessage("Rua deve ter no máximo 200 caracteres");

                // Number agora é opcional (nullable) para permitir S/N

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

            // ImagesUrl é opcional - pode ser nulo ou vazio
            When(x => x.ImagesUrl != null && x.ImagesUrl.Any(), () =>
            {
                RuleFor(x => x.ImagesUrl)
                    .Must(x => x.Count <= 20)
                    .WithMessage("Máximo de 20 imagens permitidas");

                RuleForEach(x => x.ImagesUrl)
                    .NotEmpty().WithMessage("URL da imagem não pode ser vazia")
                    .MaximumLength(500).WithMessage("URL da imagem deve ter no máximo 500 caracteres")
                    .Must(BeValidUrl).WithMessage("URL da imagem inválida");
            });
        }

        private bool BeValidZipCode(string zipCode)
        {
            if (string.IsNullOrWhiteSpace(zipCode))
                return false;

            var cleanZipCode = new string(zipCode.Where(char.IsDigit).ToArray());
            return cleanZipCode.Length == 8;
        }

        private bool BeValidUrl(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
                return false;

            return Uri.TryCreate(url, UriKind.Absolute, out var uriResult)
                && (uriResult.Scheme == Uri.UriSchemeHttp || uriResult.Scheme == Uri.UriSchemeHttps);
        }
    }
}
