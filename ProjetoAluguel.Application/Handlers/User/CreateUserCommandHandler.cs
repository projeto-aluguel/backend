using Microsoft.Extensions.Logging;
using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.Exceptions;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Application.Commands.User
{
    public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;
        private readonly ILogger<CreateUserCommandHandler> _logger;

        public CreateUserCommandHandler(
            IUserRepository userRepository,
            ILogger<CreateUserCommandHandler> logger)
        {
            _userRepository = userRepository;
            _logger = logger;
        }

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            using (_logger.BeginScope("Document: {Document}, UserType: {UserType}", request.Document, request.UserType))
            {
                _logger.LogInformation("Criando novo usuário");

                var documentExists = await _userRepository.ExistsByDocumentAsync(
                    request.Document, 
                    cancellationToken);

                if (documentExists)
                {
                    _logger.LogWarning("Documento já cadastrado");
                    throw new DuplicateDocumentException(request.Document);
                }

            var user = new Domain.Entities.User
            {
                Id = Guid.NewGuid(),
                Name = request.Name,
                Document = request.Document,
                UserType = request.UserType,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            if (request.Contacts != null && request.Contacts.Count > 0)
            {
                foreach (var c in request.Contacts)
                {
                    var contact = new Contact
                    {
                        Id = Guid.NewGuid(),
                        ContactType = c.ContactType,
                        ContactValue = c.ContactValue,
                        UserId = user.Id,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };

                    user.Contacts.Add(contact);
                }
            }

                var createdUser = await _userRepository.CreateAsync(user, cancellationToken);
                
                _logger.LogInformation("Usuário criado com sucesso. ID: {UserId}, Contatos: {ContactCount}", 
                    createdUser.Id, user.Contacts.Count);
                
                return createdUser.Id;
            }
        }
    }
}
