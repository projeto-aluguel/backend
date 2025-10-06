using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Commands.Property;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Domain.Exceptions;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Application.Handlers.Property
{
    public class UpdatePropertyHandler : ICommandHandler<UpdatePropertyCommand, bool>
    {
        private readonly IPropertyRepository _propertyRepository;
        private readonly IUserRepository _userRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdatePropertyHandler> _logger;
    
        public UpdatePropertyHandler(
            IPropertyRepository propertyRepository,
            IUserRepository userRepository,
            IUnitOfWork unitOfWork,
            ILogger<UpdatePropertyHandler> logger)
        {
            _propertyRepository = propertyRepository;
            _userRepository = userRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdatePropertyCommand request, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope("PropertyId: {PropertyId}", request.Id))
            {
                _logger.LogInformation("Iniciando atualização de imóvel");
                // Usar transação explícita para garantir atomicidade
                await _unitOfWork.BeginTransactionAsync();
                
                try
                {
                    // 1. Buscar Property
                    var property = await _propertyRepository.GetByIdAsync(request.Id) 
                        ?? throw new EntityNotFoundException("Imóvel", request.Id);
                    // 2. Validar Landlord
                    var landlord = await _userRepository.GetByIdAsync(request.LandlordId, cancellationToken)
                        ?? throw new EntityNotFoundException("Proprietário", request.LandlordId);
                    if (landlord.UserType != UserTypeEnum.Landlord)
                        throw new DomainException("Usuário não é um proprietário.");

                    // 3. Atualizar dados do Property
                    // Criar novo Address com os dados atualizados
                    Address updatedAddress = new Address
                    {
                        Id = property.Address?.Id ?? Guid.NewGuid(),
                        Street = request.Address.Street,
                        City = request.Address.City,
                        State = request.Address.State,
                        ZipCode = request.Address.ZipCode,
                        Number = request.Address.Number,
                        District = request.Address.District,
                        Complement = request.Address.Complement,
                        CreatedAt = property.Address?.CreatedAt ?? DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    // Preparar imagens se fornecidas
                    ICollection<PropertyImages>? updatedImages = null;
                    if (request.ImagesUrl != null && request.ImagesUrl.Any())
                    {
                        updatedImages = request.ImagesUrl.Select(url => new PropertyImages
                        {
                            Id = Guid.NewGuid(),
                            PropertyId = property.Id,
                            ImageUrl = url,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        }).ToList();
                    }

                    // Atualizar propriedades
                    property.Address = updatedAddress;
                    property.Description = request.Description;
                    property.LandlordId = request.LandlordId;
                    property.PropertyType = request.PropertyType;
                    property.ImagesUrl = updatedImages;
                    property.UpdatedAt = DateTime.UtcNow;

                    await _propertyRepository.UpdateAsync(property);

                    // 4. Commit na transação
                    await _unitOfWork.CommitTransactionAsync();
                    _logger.LogInformation("Imóvel atualizado com sucesso");
                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao atualizar imóvel, realizando rollback");
                    await _unitOfWork.RollbackTransactionAsync();
                    throw;
                }
            }
        }
    }
}
