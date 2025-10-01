using Microsoft.EntityFrameworkCore;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Domain.ValueObjects;
using ProjetoAluguel.Infrastructure.Data;

namespace ProjetoAluguel.Infrastructure.Persistence.Repositories
{
    public class ContactRepository : IContactRepository
    {
        private readonly ApplicationDbContext _context;

        public ContactRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<Contact?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        {
            return await _context.Contacts
                .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);
        }

        public async Task<List<Contact>> GetByUserIdAsync(Guid userId, CancellationToken cancellationToken = default)
        {
            return await _context.Contacts
                .Where(c => c.UserId == userId)
                .ToListAsync(cancellationToken);
        }

        public async Task<List<Contact>> GetByTypeAsync(ContactTypeEnum type, CancellationToken cancellationToken = default)
        {
            return await _context.Contacts
                .Where(c => c.ContactType == type)
                .ToListAsync(cancellationToken);
        }

        public async Task<Contact> CreateAsync(Contact contact, CancellationToken cancellationToken = default)
        {
            _context.Contacts.Add(contact);
            await _context.SaveChangesAsync(cancellationToken);
            return contact;
        }

        public async Task<Contact> UpdateAsync(Contact contact, CancellationToken cancellationToken = default)
        {
            contact.UpdatedAt = DateTime.UtcNow;
            _context.Contacts.Update(contact);
            await _context.SaveChangesAsync(cancellationToken);
            return contact;
        }

        public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
        {
            var contact = await _context.Contacts.FindAsync(new object[] { id }, cancellationToken);
            if (contact == null)
                return false;

            _context.Contacts.Remove(contact);
            await _context.SaveChangesAsync(cancellationToken);
            return true;
        }
    }
}
