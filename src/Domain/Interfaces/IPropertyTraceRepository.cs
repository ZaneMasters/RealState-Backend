using Domain.Entities;

namespace Domain.Interfaces;

public interface IPropertyTraceRepository
{
    Task<List<PropertyTrace>> GetByPropertyAsync(string propertyId);
    Task CreateAsync(PropertyTrace trace);
}
