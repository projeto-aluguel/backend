using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Domain.Exceptions;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class CreateContractCommandHandler : ICommandHandler<CreateContractCommand, Guid>
    {
        private readonly IContractRepository _contractRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPropertyRepository _propertyRepository;
        private readonly ILogger<CreateContractCommandHandler> _logger;

        public CreateContractCommandHandler(
            IContractRepository contractRepository,
            IUserRepository userRepository,
            IPropertyRepository propertyRepository,
            ILogger<CreateContractCommandHandler> logger)
        {
            _contractRepository = contractRepository;
            _userRepository = userRepository;
            _propertyRepository = propertyRepository;
            _logger = logger;
        }

        public async Task<Guid> Handle(CreateContractCommand request, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope("PropertyId: {PropertyId}, TenantId: {TenantId}", request.PropertyId, request.TenantId))
            {
                _logger.LogInformation("Criando novo contrato");

                // 1. Validar Tenant (inquilino)
                var tenant = await _userRepository.GetByIdAsync(request.TenantId, cancellationToken)
                    ?? throw new EntityNotFoundException("Inquilino", request.TenantId);

                if (tenant.UserType != UserTypeEnum.Tenant)
                {
                    _logger.LogWarning("Usuário não é um inquilino. UserType: {UserType}", tenant.UserType);
                    throw new DomainException("Usuário não é um inquilino. Apenas inquilinos podem assinar contratos.");
                }

                // 2. Validar Property (imóvel)
                var property = await _propertyRepository.GetByIdAsync(request.PropertyId)
                    ?? throw new EntityNotFoundException("Propriedade", request.PropertyId);

                // 3. Validar Landlord (proprietário)
                var landlord = await _userRepository.GetByIdAsync(property.LandlordId, cancellationToken)
                    ?? throw new EntityNotFoundException("Proprietário", property.LandlordId);

                if (landlord.UserType != UserTypeEnum.Landlord)
                {
                    _logger.LogWarning("Proprietário do imóvel não tem o tipo correto. UserType: {UserType}", landlord.UserType);
                    throw new DomainException("Proprietário do imóvel está com tipo de usuário inválido.");
                }

                // 4. Verificar se já existe contrato ativo para o imóvel
                var activeContracts = await _contractRepository.GetActiveContractsByPropertyIdAsync(request.PropertyId);
                if (activeContracts.Any())
                {
                    _logger.LogWarning("Imóvel já possui contrato ativo. ContractId: {ContractId}", activeContracts.First().Id);
                    throw new DomainException($"Imóvel já possui um contrato ativo.");
                }

                // 5. Criar contrato
                var contract = new Domain.Entities.Contract
                {
                    Id = Guid.NewGuid(),
                    PropertyId = request.PropertyId,
                    TenantId = request.TenantId,
                    StartDate = request.StartDate.ToUniversalTime(),
                    ContractTime = request.ContractTime,
                    MonthlyRent = request.MonthlyRent,
                    DepositAmount = request.DepositAmount,
                    IsActive = true,
                    Version = request.Version,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                var createdContract = await _contractRepository.CreateAsync(contract);

                _logger.LogInformation(
                    "Contrato criado com sucesso. ContractId: {ContractId}, Duration: {Duration} meses, Rent: {Rent}",
                    createdContract.Id, contract.ContractTime, contract.MonthlyRent);

                return createdContract.Id;
            }
        }
    }
}
