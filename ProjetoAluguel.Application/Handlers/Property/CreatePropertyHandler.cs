using ProjetoAluguel.Application.Commands.Property;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Domain.Exceptions;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class CreatePropertyHandler : ICommandHandler<CreatePropertyCommand, Guid>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IUserRepository _userRepository;

        public CreatePropertyHandler(IPropertyRepository propertyRepository, IUserRepository userRepository)
        {
            _propertyRepository = propertyRepository;
            _userRepository = userRepository;
        }

        public async Task<Guid> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
        {
            var landlord = await _userRepository.GetByIdAsync(request.LandlordId, cancellationToken) 
                ?? throw new EntityNotFoundException("Proprietário", request.LandlordId);

            if (landlord.UserType != UserTypeEnum.Landlord)
                throw new DomainException("Usuário não é um proprietário. Apenas proprietários podem cadastrar imóveis.");

            Address address = new Address
            {
                Id = Guid.NewGuid(),
                Street = request.Address.Street,
                City = request.Address.City,
                State = request.Address.State,
                ZipCode = request.Address.ZipCode,
                Number = request.Address.Number,
                District = request.Address.District,
                Complement = request.Address.Complement,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            var property = new Domain.Entities.Property
            {
                Id = Guid.NewGuid(),
                Address = address,
                Description = request.Description,
                LandlordId = request.LandlordId,
                PropertyType = request.PropertyType,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Se houver imagens, criar a coleção de PropertyImages
            if (request.ImagesUrl != null && request.ImagesUrl.Any())
            {
                property.ImagesUrl = request.ImagesUrl.Select(url => new PropertyImages
                {
                    Id = Guid.NewGuid(),
                    PropertyId = property.Id,
                    ImageUrl = url,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                }).ToList();
            }

            var createdProperty = await _propertyRepository.CreateAsync(property);
            return createdProperty.Id;
        }
    }
}
