using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.Contract;
using ProjetoAluguel.Domain.Exceptions;

namespace ProjetoAluguel.Application.Handlers.Contract
{
    public class GetContractByIdHandler : IQueryHandler<GetContractByIdQuery, Domain.Entities.Contract>
    {
        private readonly IContractRepository _contractRepository;
        private readonly ILogger<GetContractByIdHandler> _logger;

        public GetContractByIdHandler(
            IContractRepository contractRepository,
            ILogger<GetContractByIdHandler> logger)
        {
            _contractRepository = contractRepository;
            _logger = logger;
        }

        public async Task<Domain.Entities.Contract> Handle(GetContractByIdQuery request, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope("ContractId: {ContractId}", request.Id))
            {
                _logger.LogInformation("Buscando contrato por ID");

                var contract = await _contractRepository.GetByIdAsync(request.Id);

                if (contract == null)
                {
                    _logger.LogWarning("Contrato não encontrado");
                    throw new EntityNotFoundException("Contrato", request.Id);
                }

                _logger.LogInformation(
                    "Contrato encontrado com sucesso. PropertyId: {PropertyId}, TenantId: {TenantId}, IsActive: {IsActive}",
                    contract.PropertyId, contract.TenantId, contract.IsActive);

                return contract;
            }
        }
    }
}
