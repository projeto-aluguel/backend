using Microsoft.EntityFrameworkCore;
using ProjetoAluguel.Application.Interfaces;
using ProjetoAluguel.Domain.Entities;
using ProjetoAluguel.Infrastructure.Data;
using System.Threading;

namespace ProjetoAluguel.Infrastructure.Persistence.Repositories
{
    public class PropertyRepository : IPropertyRepository
    {
        private readonly ApplicationDbContext _context;

        public PropertyRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<Property>> GetAllAsync()
        { 
            return await _context.Properties
                .Include(p => p.ImagesUrl) // Inclui as imagens
                .ToListAsync();
        }

        public async Task<Property> GetByIdAsync(Guid id)
        {
            return await _context.Properties
                .Include(p => p.ImagesUrl) // Inclui as imagens
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<List<Property>> GetByLandlordIdAsync(Guid landlordId)
        {
            return await _context.Properties
                .Include(p => p.ImagesUrl) // Inclui as imagens
                .Where(p => p.LandlordId == landlordId)
                .ToListAsync();
        }

        public async Task<Property> CreateAsync(Property property)
        {
            _context.Properties.Add(property);
            await _context.SaveChangesAsync();
            return property;
        }

        public async Task<Property> UpdateAsync(Property property)
        {
            property.UpdatedAt = DateTime.UtcNow;
            
            // Usar uma abordagem mais específica para evitar problemas de concorrência
            var existingProperty = await _context.Properties
                .Include(p => p.ImagesUrl)
                .FirstOrDefaultAsync(p => p.Id == property.Id);

            if (existingProperty == null)
                throw new InvalidOperationException("Property não encontrada para atualização");

            // Atualizar apenas os campos que mudaram
            existingProperty.Description = property.Description;
            existingProperty.LandlordId = property.LandlordId;
            existingProperty.PropertyType = property.PropertyType;
            existingProperty.UpdatedAt = property.UpdatedAt;

            // Atualizar o Address se existir
            if (property.Address != null)
            {
                if (existingProperty.Address == null)
                {
                    existingProperty.Address = property.Address;
                }
                else
                {
                    existingProperty.Address.Street = property.Address.Street;
                    existingProperty.Address.City = property.Address.City;
                    existingProperty.Address.State = property.Address.State;
                    existingProperty.Address.ZipCode = property.Address.ZipCode;
                    existingProperty.Address.Number = property.Address.Number;
                    existingProperty.Address.District = property.Address.District;
                    existingProperty.Address.Complement = property.Address.Complement;
                    existingProperty.Address.UpdatedAt = property.Address.UpdatedAt;
                }
            }

            // Atualizar imagens se necessário
            if (property.ImagesUrl != null && property.ImagesUrl.Any())
            {
                // Remover imagens existentes
                if (existingProperty.ImagesUrl != null && existingProperty.ImagesUrl.Any())
                {
                    _context.PropertyImages.RemoveRange(existingProperty.ImagesUrl);
                }
                
                // Adicionar novas imagens diretamente ao contexto
                foreach (var image in property.ImagesUrl)
                {
                    _context.PropertyImages.Add(image);
                }
            }

            await _context.SaveChangesAsync();
            return existingProperty;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var property = await _context.Properties.FindAsync(id);
            if (property == null)
                return false;

            _context.Properties.Remove(property);
            await _context.SaveChangesAsync();
            return true;
        }

        public void RemoveImage(PropertyImages image)
        {
            _context.PropertyImages.Remove(image);
        }
    }
}
