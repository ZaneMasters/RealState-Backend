using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class PropertyService
{
    private readonly IPropertyRepository _repository;

    public PropertyService(IPropertyRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<PropertyDto>> GetFilteredAsync(string? name, string? address, decimal? minPrice, decimal? maxPrice)
    {
        var entities = await _repository.FilterAsync(name, address, minPrice, maxPrice);
        return entities.Select(MapToDto).ToList();
    }

    public async Task<PropertyDto?> GetByIdAsync(string id)
    {
        var entity = await _repository.GetByIdAsync(id);
        return entity == null ? null : MapToDto(entity);
    }

    public async Task<PropertyDto> CreateAsync(PropertyDto dto)
    {
        var entity = MapToEntity(dto);
        await _repository.CreateAsync(entity);
        return MapToDto(entity);
    }

    public async Task UpdateAsync(string id, PropertyDto dto)
    {
        var entity = MapToEntity(dto);
        entity.IdProperty = id;
        await _repository.UpdateAsync(id, entity);
    }

    public async Task DeleteAsync(string id) =>
        await _repository.DeleteAsync(id);

    private static PropertyDto MapToDto(Property p) => new()
    {
        IdProperty = p.IdProperty,
        Name = p.Name,
        Address = p.Address,
        Price = p.Price,
        CodeInternal = p.CodeInternal,
        Year = p.Year,
        IdOwner = p.IdOwner
    };

    private static Property MapToEntity(PropertyDto dto) => new()
    {
        IdProperty = dto.IdProperty,
        Name = dto.Name,
        Address = dto.Address,
        Price = dto.Price,
        CodeInternal = dto.CodeInternal,
        Year = dto.Year,
        IdOwner = dto.IdOwner
    };
}
