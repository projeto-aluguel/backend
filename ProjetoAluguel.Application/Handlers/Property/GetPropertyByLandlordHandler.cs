using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.Property;
using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Domain.Exceptions;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class GetPropertyByLandlordHandler : IQueryHandler<GetPropertiesByLandlordQuery, List<Domain.Entities.Property>>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IUserRepository _userRepository;
        private readonly ILogger<GetPropertyByLandlordHandler> _logger;

        public GetPropertyByLandlordHandler(IPropertyRepository propertyRepository, IUserRepository userRepository, 
            ILogger<GetPropertyByLandlordHandler> logger)
        {
            _propertyRepository = propertyRepository;
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<List<Domain.Entities.Property>> Handle(GetPropertiesByLandlordQuery request, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope("LandlordId: {LandlordId}", request.LandlordId))
            {
                _logger.LogInformation("Handling GetPropertiesByLandlordQuery");

                var landlord = await _userRepository.GetByIdAsync(request.LandlordId, cancellationToken)
                    ?? throw new EntityNotFoundException("Proprietário", request.LandlordId);

                if (landlord.UserType != UserTypeEnum.Landlord)
                    throw new DomainException("Usuário não é um proprietário.");

                var properties = await _propertyRepository.GetByLandlordIdAsync(landlord.Id);

                _logger.LogInformation("Found {Count} properties for landlord", properties.Count);

                return properties;
            }
        }
    }
}
