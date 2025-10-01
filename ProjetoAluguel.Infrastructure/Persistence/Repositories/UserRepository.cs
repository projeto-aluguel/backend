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
            // Quando a entidade vem do GetByIdAsync, ela JÁ está rastreada
            // Força a detecção de mudanças para garantir
            _context.ChangeTracker.DetectChanges();
            
            // Debug: Log do estado
            var entry = _context.Entry(user);
            Console.WriteLine($"[UserRepository] Estado do User: {entry.State}");
            Console.WriteLine($"[UserRepository] User ID: {user.Id}");
            Console.WriteLine($"[UserRepository] Nome: {user.Name}");
            
            var modifiedProperties = entry.Properties
                .Where(p => p.IsModified)
                .Select(p => p.Metadata.Name)
                .ToList();
            Console.WriteLine($"[UserRepository] Propriedades modificadas: {string.Join(", ", modifiedProperties)}");
            
            // Debug: Log dos Contacts
            var contactEntries = _context.ChangeTracker.Entries<Domain.ValueObjects.Contact>()
                .Where(e => e.Entity.UserId == user.Id)
                .ToList();
            
            Console.WriteLine($"[UserRepository] Total de Contacts rastreados: {contactEntries.Count}");
            foreach (var contactEntry in contactEntries)
            {
                Console.WriteLine($"[UserRepository]   Contact ID: {contactEntry.Entity.Id}, Estado: {contactEntry.State}, Value: {contactEntry.Entity.ContactValue}");
            }
            
            // Salva as mudanças
            var rowsAffected = await _context.SaveChangesAsync(cancellationToken);
            Console.WriteLine($"[UserRepository] Rows affected: {rowsAffected}");
            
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
