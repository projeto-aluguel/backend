using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.User;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class GetUsersByTypeHandler : IQueryHandler<GetUsersByTypeQuery, List<Domain.Entities.User>>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<GetUsersByTypeHandler> _logger;

        public GetUsersByTypeHandler(
            IUserRepository userRepository,
            ILogger<GetUsersByTypeHandler> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<List<Domain.Entities.User>> Handle(GetUsersByTypeQuery request, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope("UserType: {UserType}", request.UserType))
            {
                _logger.LogInformation("Buscando usuários por tipo");

                var users = await _userRepository.GetByTypeAsync(request.UserType, cancellationToken);

                _logger.LogInformation("Encontrados {Count} usuários do tipo {UserType}", users.Count, request.UserType);

                return users;
            }
        }
    }
}
