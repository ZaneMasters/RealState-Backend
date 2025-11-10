using Domain.Entities;

namespace Domain.Interfaces;

public interface IOwnerRepository
{
    Task<List<Owner>> GetAllAsync();
    Task<Owner?> GetByIdAsync(string id);
    Task CreateAsync(Owner owner);
    Task UpdateAsync(string id, Owner owner);
    Task DeleteAsync(string id);
}
