using ProjetoAluguel.Domain.DTOs;
using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Application.Common;

namespace ProjetoAluguel.Application.Commands.Property
{
    public class UpdatePropertyCommand : ICommand<bool>
    {
        public Guid Id { get; set; }
        public AddressDTO Address { get; set; }
        public string Description { get; set; }
        public List<string>? ImagesUrl { get; set; }
        public Guid LandlordId { get; set; }
        public PropertyTypeEnum PropertyType { get; set; }

        public UpdatePropertyCommand() { }
    }
}
