using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.Property;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class GetAllPropertiesHandler : IQueryHandler<GetAllPropertiesQuery, List<Domain.Entities.Property>>
    {
        private readonly IPropertyRepository _propertyRepository;

        public GetAllPropertiesHandler(IPropertyRepository propertyRepository)
        {
            _propertyRepository = propertyRepository;   
        }

        public async Task<List<Domain.Entities.Property>> Handle(GetAllPropertiesQuery request, CancellationToken cancellationToken)
        {
            return await _propertyRepository.GetAllAsync();
        }
    }
}
