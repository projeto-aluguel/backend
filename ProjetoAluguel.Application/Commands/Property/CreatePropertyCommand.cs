using ProjetoAluguel.Application.Common;
using ProjetoAluguel.Domain.DTOs;
using ProjetoAluguel.Domain.Enums;

namespace ProjetoAluguel.Application.Commands.Property
{
    public class CreatePropertyCommand : ICommand<Guid>
    {
        public AddressDTO Address { get; set; }
        public string Description { get; set; }
        public List<string>? ImagesUrl { get; set; }
        public Guid LandlordId { get; set; }
        public PropertyTypeEnum PropertyType { get; set; }
    }
}
