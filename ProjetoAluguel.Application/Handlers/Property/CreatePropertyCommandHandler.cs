using ProjetoAluguel.Application.Commands.Property;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class CreatePropertyCommandHandler : ICommandHandler<CreatePropertyCommand, Guid>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IUserRepository _userRepository;

        public CreatePropertyCommandHandler(IPropertyRepository propertyRepository, IUserRepository userRepository)
        {
            _propertyRepository = propertyRepository;
            _userRepository = userRepository;
        }

        public async Task<Guid> Handle(CreatePropertyCommand request, CancellationToken cancellationToken)
        {
            var landlord = await _userRepository.GetByIdAsync(request.LandlordId, cancellationToken) 
                ?? throw new Exception("Landlord not found");

            if (landlord.UserType != Domain.Enums.UserTypeEnum.Landlord)
                throw new Exception("User is not a landlord");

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
