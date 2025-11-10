using Domain.Entities;

namespace Domain.Interfaces;

public interface IPropertyRepository
{
    Task<List<Property>> GetAllAsync();
    Task<Property?> GetByIdAsync(string id);
    Task<List<Property>> FilterAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice);
    Task CreateAsync(Property property);
    Task UpdateAsync(string id, Property property);
    Task DeleteAsync(string id);
}
