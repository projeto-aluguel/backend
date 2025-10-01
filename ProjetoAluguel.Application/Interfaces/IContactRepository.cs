using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IContactRepository
    {
        Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<Contact>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default);
        Task<List<Contact>> GetByTypeAsync(ContactTypeEnum type, CancellationToken cancellationToken = default);
        Task<Contact> CreateAsync(Contact contact, CancellationToken cancellationToken = default);
        Task<Contact> UpdateAsync(Contact contact, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    }
}
