using Domain.Entities;

namespace Domain.Interfaces;

public interface IPropertyImageRepository
{
    Task<List<PropertyImage>> GetByPropertyAsync(string propertyId);
    Task CreateAsync(PropertyImage image);
    Task UpdateAsync(string id, PropertyImage image);
    Task DeleteAsync(string id);
}
