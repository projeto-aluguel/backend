using MediatR;

namespace ProjetoAluguel.Application.Queries.User
{
    public record GetAllUsersQuery : IRequest<List<Domain.Entities.User>>
    { }
}
