using ProjetoAluguel.Domain.Entities;

namespace ProjetoAluguel.Application.Interfaces
{
    public interface IPropertyRepository
    {
        Task<List<Property>> GetAllAsync();
        Task<Property> GetByIdAsync(Guid id);
        Task<List<Property>> GetByLandlordIdAsync(Guid landlordId);
        Task<Property> CreateAsync(Property property);
        Task<Property> UpdateAsync(Property property);
        Task<bool> DeleteAsync(Guid id);
        void RemoveImage(PropertyImages image);
    }
}
