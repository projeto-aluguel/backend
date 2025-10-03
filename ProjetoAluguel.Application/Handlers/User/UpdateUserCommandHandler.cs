using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Commands.User;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Exceptions;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Application.Handlers.User
{
    public class UpdateUserCommandHandler : ICommandHandler<UpdateUserCommand, bool>
    {
        private readonly IUserRepository _userRepository;
        private readonly IContactRepository _contactRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<UpdateUserCommandHandler> _logger;

        public UpdateUserCommandHandler(
            IUserRepository userRepository,
            IContactRepository contactRepository,
            IUnitOfWork unitOfWork,
            ILogger<UpdateUserCommandHandler> logger)
        {
            _userRepository = userRepository;
            _contactRepository = contactRepository;
            _unitOfWork = unitOfWork;
            _logger = logger;
        }

        public async Task<bool> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope("UserId: {UserId}", request.Id))
            {
                _logger.LogInformation("Iniciando atualização de usuário");

                // Usar transação explícita para garantir atomicidade
                await _unitOfWork.BeginTransactionAsync();
                
                try
                {
                    // 1. Buscar User
                    var user = await _userRepository.GetByIdAsync(request.Id, cancellationToken) 
                        ?? throw new EntityNotFoundException("Usuário", request.Id);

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
                    
                    _logger.LogInformation("Usuário atualizado com sucesso. Novos contatos: {ContactCount}", 
                        request.Contacts?.Count ?? 0);
                    
                    return true;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Erro ao atualizar usuário. Realizando rollback");
                    // Rollback em caso de erro
                    await _unitOfWork.RollbackTransactionAsync();
                    throw;
                }
            }
        }
    }
}
