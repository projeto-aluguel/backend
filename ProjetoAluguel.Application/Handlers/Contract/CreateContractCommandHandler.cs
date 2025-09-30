using MediatR;
using ProjetoAluguel.Application.Commands.Contract;
using ProjetoAluguel.Application.Interfaces;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class CreateContractCommandHandler : IRequestHandler<CreateContractCommand, Guid>
    {
        private readonly IContractRepository _contractRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPropertyRepository _propertyRepository;

        public CreateContractCommandHandler(
            IContractRepository contractRepository, 
            IUserRepository userRepository, 
            IPropertyRepository propertyRepository)
        {
            _contractRepository = contractRepository;
            _userRepository = userRepository;
            _propertyRepository = propertyRepository;
        }

        public async Task<Guid> Handle(CreateContractCommand request, CancellationToken cancellationToken)
        {
            var contract = new Domain.Entities.Contract
            {
                Id = Guid.NewGuid(),
                PropertyId = request.PropertyId,
                TenantId = request.TenantId,
                StartDate = request.StartDate,
                ContractTime = request.ContractTime,
                MonthlyRent = request.MonthlyRent,
                DepositAmount = request.DepositAmount,
                IsActive = true,
                Version = 1,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            try
            {
                _userRepository.GetByIdAsync(contract.Id).Wait();
            }
            catch (Exception ex) 
            {
                throw new Exception("User not found!", ex);
            }

            try
            {
                _propertyRepository.GetByIdAsync(request.PropertyId).Wait();
            }
            catch (Exception ex) 
            {
                throw new Exception("Property not found!", ex);
            }

            var createdContract = await _contractRepository.CreateAsync(contract);
            return createdContract.Id;
        }
    }
}
