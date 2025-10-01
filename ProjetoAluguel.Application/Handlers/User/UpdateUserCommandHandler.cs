using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IContactRepository _contactRepository;
        private readonly IUnitOfWork _unitOfWork;

        public UpdateUserCommandHandler(
            IUserRepository userRepository,
            IContactRepository contactRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _contactRepository = contactRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            // Usar transação explícita para garantir atomicidade
            await _unitOfWork.BeginTransactionAsync();
            
            try
            {
                // 1. Buscar User
                var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken) 
                    ?? throw new Domain.Exceptions.EntityNotFoundException("User", request.Id);

                // 2. Atualizar dados básicos do User
                user.Name = request.Name;
                user.Document = request.Document;
                user.UpdatedAt = DateTime.UtcNow;

                // 3. Buscar e deletar Contacts existentes
                var existingContacts = await _contactRepository.GetByUserIdAsync(user.Id, cancellationToken);
                
                foreach (var contact in existingContacts)
                {
                    await _contactRepository.DeleteAsync(contact.Id, cancellationToken);
                }

                // 4. Criar novos Contacts
                if (request.Contacts != null && request.Contacts.Count > 0)
                {
                    foreach (var c in request.Contacts)
                    {
                        var newContact = new Contact
                        {
                            Id = Guid.NewGuid(),
                            ContactType = c.ContactType,
                            ContactValue = c.ContactValue,
                            UserId = user.Id,
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };

                        await _contactRepository.CreateAsync(newContact, cancellationToken);
                    }
                }

                // 5. Atualizar User
                await _userRepository.UpdateAsync(user, cancellationToken);

                // 6. Commit da transação
                await _unitOfWork.CommitTransactionAsync();
                
                return true;
            }
            catch
            {
                // Rollback em caso de erro
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}
