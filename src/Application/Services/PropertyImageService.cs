using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class PropertyImageService
{
    private readonly IPropertyImageRepository _imageRepository;
    private readonly IPropertyRepository _propertyRepository;

    public PropertyImageService(IPropertyImageRepository imageRepository, IPropertyRepository propertyRepository)
    {
        _imageRepository = imageRepository;
        _propertyRepository = propertyRepository;
    }

    public async Task<List<PropertyImageDto>> GetByPropertyAsync(string propertyId)
    {
        var images = await _imageRepository.GetByPropertyAsync(propertyId);
        return images.Select(MapToDto).ToList();
    }

    public async Task<PropertyImageDto> CreateAsync(PropertyImageDto dto)
    {
        // 🔎 Validar que la propiedad exista
        var property = await _propertyRepository.GetByIdAsync(dto.IdProperty);
        if (property == null)
            throw new InvalidOperationException($"La propiedad con Id '{dto.IdProperty}' no existe.");

        var entity = MapToEntity(dto);
        await _imageRepository.CreateAsync(entity);
        return MapToDto(entity);
    }

    public async Task UpdateAsync(string id, PropertyImageDto dto)
    {
        // 🔎 Validar propiedad
        var property = await _propertyRepository.GetByIdAsync(dto.IdProperty);
        if (property == null)
            throw new InvalidOperationException($"La propiedad con Id '{dto.IdProperty}' no existe.");

        var entity = MapToEntity(dto);
        entity.IdPropertyImage = id;
        await _imageRepository.UpdateAsync(id, entity);
    }

    public async Task DeleteAsync(string id) =>
        await _imageRepository.DeleteAsync(id);

    private static PropertyImageDto MapToDto(PropertyImage img) => new()
    {
        IdPropertyImage = img.IdPropertyImage,
        IdProperty = img.IdProperty,
        File = img.File,
        Enabled = img.Enabled
    };

    private static PropertyImage MapToEntity(PropertyImageDto dto) => new()
    {
        IdPropertyImage = dto.IdPropertyImage ?? string.Empty,
        IdProperty = dto.IdProperty,
        File = dto.File,
        Enabled = dto.Enabled
    };
}
