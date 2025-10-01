using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Domain.DTOs;

namespace ProjetoAluguel.Application.Commands.User
{
    public class UpdateUserCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Document { get; set; }
        public List<ContactDTO> Contacts { get; set; }
    }
}
