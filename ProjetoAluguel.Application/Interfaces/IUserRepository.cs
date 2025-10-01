using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
        Task<List<User>> GetByTypeAsync(UserTypeEnum userType, CancellationToken cancellationToken = default);
        Task<User> CreateAsync(User user, CancellationToken cancellationToken = default);
        Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default);
        Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
        Task<User?> GetUserByDocumentAsync(string document, CancellationToken cancellationToken = default);
        Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default);
        Task<bool> ExistsByDocumentAsync(string document, CancellationToken cancellationToken = default);
    }
}
