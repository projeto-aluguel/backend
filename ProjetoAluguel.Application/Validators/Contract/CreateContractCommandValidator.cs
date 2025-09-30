using FluentValidation;
using ProjetoAluguel.Application.Commands.Contract;

namespace ProjetoAluguel.Application.Validators.Contract
{
    public class CreateContractCommandValidator : AbstractValidator<CreateContractCommand>
    {
        public CreateContractCommandValidator()
        {
            RuleFor(x => x.PropertyId)
                .NotEmpty().WithMessage("ID da propriedade é obrigatório");

            RuleFor(x => x.TenantId)
                .NotEmpty().WithMessage("ID do inquilino é obrigatório");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Data de início é obrigatória")
                .GreaterThanOrEqualTo(DateTime.Today)
                .WithMessage("Data de início deve ser hoje ou futura");

            RuleFor(x => x.ContractTime)
                .GreaterThanOrEqualTo(6).WithMessage("Contrato deve ter no mínimo 6 meses")
                .LessThanOrEqualTo(120).WithMessage("Contrato deve ter no máximo 120 meses (10 anos)");

            RuleFor(x => x.MonthlyRent)
                .GreaterThan(0).WithMessage("Valor do aluguel deve ser maior que zero")
                .PrecisionScale(18, 2, false).WithMessage("Valor do aluguel deve ter no máximo 2 casas decimais");

            RuleFor(x => x.DepositAmount)
                .GreaterThanOrEqualTo(0).WithMessage("Valor do depósito não pode ser negativo")
                .PrecisionScale(18, 2, false).WithMessage("Valor do depósito deve ter no máximo 2 casas decimais");

            RuleFor(x => x.Version)
                .GreaterThanOrEqualTo(1).WithMessage("Versão deve ser maior ou igual a 1");
        }
    }
}
