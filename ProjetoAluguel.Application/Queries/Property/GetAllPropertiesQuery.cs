using MediatR;

namespace ProjetoAluguel.Application.Queries.Property
{
    public record GetAllPropertiesQuery : IRequest<List<Domain.Entities.Property>>
    { }
}
