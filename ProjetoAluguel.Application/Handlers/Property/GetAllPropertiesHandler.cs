using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.Property;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class GetAllPropertiesHandler : IQueryHandler<GetAllPropertiesQuery, List<Domain.Entities.Property>>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly ILogger<GetAllPropertiesHandler> _logger;

        public GetAllPropertiesHandler(
            IPropertyRepository propertyRepository,
            ILogger<GetAllPropertiesHandler> logger)
        {
            _propertyRepository = propertyRepository;
            _logger = logger;
        }

        public async Task<List<Domain.Entities.Property>> Handle(GetAllPropertiesQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Buscando todas as propriedades");

            var properties = await _propertyRepository.GetAllAsync();

            _logger.LogInformation("Encontradas {Count} propriedades", properties.Count);

            return properties;
        }
    }
}
