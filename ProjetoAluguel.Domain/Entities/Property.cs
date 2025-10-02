using ProjetoAluguel.Domain.Enums;
using ProjetoAluguel.Domain.ValueObjects;

namespace ProjetoAluguel.Domain.Entities
{
    public class Property
    {
        public Guid Id { get; set; }
        public Address Address { get; set; }
        public string Description { get; set; }
        public PropertyTypeEnum PropertyType { get; set; }
        public ICollection<PropertyImages>? ImagesUrl { get; set; }
        public Guid LandlordId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Property() { }
    }
}
