using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.Property;
using ProjetoAluguel.Domain.Exceptions;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class GetPropertyByIdHandler : IQueryHandler<GetPropertyByIdQuery, Domain.Entities.Property>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly ILogger<GetPropertyByIdHandler> _logger;

        public GetPropertyByIdHandler(
            IPropertyRepository propertyRepository,
            ILogger<GetPropertyByIdHandler> logger)
        {
            _propertyRepository = propertyRepository;
            _logger = logger;
        }

        public async Task<Domain.Entities.Property> Handle(GetPropertyByIdQuery request, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope("PropertyId: {PropertyId}", request.Id))
            {
                _logger.LogInformation("Buscando propriedade por ID");

                var property = await _propertyRepository.GetByIdAsync(request.Id);

                if (property == null)
                {
                    _logger.LogWarning("Propriedade não encontrada");
                    throw new EntityNotFoundException("Propriedade", request.Id);
                }

                _logger.LogInformation("Propriedade encontrada com sucesso");
                return property;
            }
        }
    }
}
