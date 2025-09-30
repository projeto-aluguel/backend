using FluentValidation;
using MediatR;

namespace ProjetoAluguel.Application.Behaviors
{
    /// <summary>
    /// Pipeline Behavior que valida automaticamente Commands e Queries usando FluentValidation
    /// </summary>
    public class ValidationBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
        where TRequest : IRequest<TResponse>
    {
        private readonly IEnumerable<IValidator<TRequest>> _validators;

        public ValidationBehavior(IEnumerable<IValidator<TRequest>> validators)
        {
            _validators = validators;
        }

        public async Task<TResponse> Handle(
            TRequest request,
            RequestHandlerDelegate<TResponse> next,
            CancellationToken cancellationToken)
        {
            // Se não houver validadores registrados, continua o pipeline
            if (!_validators.Any())
            {
                return await next();
            }

            // Cria o contexto de validação
            var context = new ValidationContext<TRequest>(request);

            // Executa todos os validadores em paralelo
            var validationResults = await Task.WhenAll(
                _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

            // Coleta todas as falhas de validação
            var failures = validationResults
                .Where(r => r.Errors.Any())
                .SelectMany(r => r.Errors)
                .ToList();

            // Se houver falhas, lança ValidationException
            if (failures.Any())
            {
                throw new ValidationException(failures);
            }

            // Se não houver erros, continua o pipeline
            return await next();
        }
    }
}
