using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.User;
using ProjetoAluguel.Domain.Exceptions;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class GetUserByDocumentHandler : IQueryHandler<GetUserByDocumentQuery, Domain.Entities.User>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<GetUserByDocumentHandler> _logger;

        public GetUserByDocumentHandler(
            IUserRepository userRepository,
            ILogger<GetUserByDocumentHandler> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<Domain.Entities.User> Handle(GetUserByDocumentQuery request, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope("Document: {Document}", request.Document))
            {
                _logger.LogInformation("Buscando usuário por documento");

                var user = await _userRepository.GetUserByDocumentAsync(request.Document);

                if (user == null)
                {
                    _logger.LogWarning("Usuário não encontrado com o documento informado");
                    throw new EntityNotFoundException("Usuário", request.Document);
                }

                _logger.LogInformation("Usuário encontrado com sucesso. ID: {UserId}", user.Id);
                return user;
            }
        }
    }
}
