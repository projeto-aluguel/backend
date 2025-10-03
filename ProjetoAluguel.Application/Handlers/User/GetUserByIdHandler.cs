using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.User;
using ProjetoAluguel.Domain.Exceptions;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class GetUserByIdHandler : IQueryHandler<GetUserByIdQuery, Domain.Entities.User>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<GetUserByIdHandler> _logger;

        public GetUserByIdHandler(
            IUserRepository userRepository,
            ILogger<GetUserByIdHandler> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<Domain.Entities.User> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope("UserId: {UserId}", request.Id))
            {
                _logger.LogInformation("Buscando usuário por ID");

                var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken);

                if (user == null)
                {
                    _logger.LogWarning("Usuário não encontrado");
                    throw new EntityNotFoundException("Usuário", request.Id);
                }

                _logger.LogInformation("Usuário encontrado com sucesso. Contatos: {ContactCount}", user.Contacts?.Count ?? 0);
                return user;
            }
        }
    }
}
