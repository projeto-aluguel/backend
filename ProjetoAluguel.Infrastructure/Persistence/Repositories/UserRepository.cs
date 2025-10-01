using Microsoft.EntityFrameworkCore;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Infrastructure.Data;

namespace ProjetoAluguel.Infrastructure.Persistence.Repositories
{
    public class UserRepository : IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<User?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Include(u => u.Contacts)
                .FirstOrDefaultAsync(u => u.Id == id, cancellationToken);
        }

        public async Task<List<User>> GetByTypeAsync(UserTypeEnum userType, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Include(u => u.Contacts)
                .Where(u => u.UserType == userType)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<User>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Include(u => u.Contacts)
                .ToListAsync(cancellationToken);
        }

        public async Task<User> CreateAsync(User user, CancellationToken cancellationToken = default)
        {
            _context.Users.Add(user);
            await _context.SaveChangesAsync(cancellationToken);
            return user;
        }

        public async Task<User> UpdateAsync(User user, CancellationToken cancellationToken = default)
        {
            user.UpdatedAt = DateTime.UtcNow;
            _context.Users.Update(user);
            await _context.SaveChangesAsync(cancellationToken);
            return user;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var user = await _context.Users.FindAsync(new object[] { id }, cancellationToken);
            if (user == null)
                return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }

        public async Task<User?> GetUserByDocumentAsync(string document, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .Include(u => u.Contacts)
                .FirstOrDefaultAsync(u => u.Document == document, cancellationToken);
        }

        public async Task<bool> ExistsByDocumentAsync(string document, CancellationToken cancellationToken = default)
        {
            return await _context.Users
                .AnyAsync(u => u.Document == document, cancellationToken);
        }
    }
}
