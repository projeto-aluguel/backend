using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Application.Queries.User;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class GetAllUsersHandler : IQueryHandler<GetAllUsersQuery, List<Domain.Entities.User>>
    {
        private readonly IUserRepository _userRepository;

        public GetAllUsersHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<List<Domain.Entities.User>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            return await _userRepository.GetAllAsync();
        }
    }
}
