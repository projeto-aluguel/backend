using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Application.Commands.User
{
    public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
    {
        private readonly IUserRepository _userRepository;

        public CreateUserCommandHandler(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<Guid> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            var documentExists = await _userRepository.ExistsByDocumentAsync(
                request.Document, 
                cancellationToken);

            if (documentExists)
                throw new Domain.Exceptions.DuplicateDocumentException(request.Document);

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
            
            return createdUser.Id;
        }
    }
}
