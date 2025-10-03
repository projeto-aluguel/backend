using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.User;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class GetAllUsersHandler : IQueryHandler<GetAllUsersQuery, List<Domain.Entities.User>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<GetAllUsersHandler> _logger;

        public GetAllUsersHandler(
            IUserRepository userRepository,
            ILogger<GetAllUsersHandler> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<List<Domain.Entities.User>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            _logger.LogInformation("Buscando todos os usuários");

            var users = await _userRepository.GetAllAsync(cancellationToken);

            _logger.LogInformation("Encontrados {Count} usuários", users.Count);

            return users;
        }
    }
}
