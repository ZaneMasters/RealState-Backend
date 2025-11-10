using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class PropertyTraceService
{
    private readonly IPropertyTraceRepository _traceRepository;
    private readonly IPropertyRepository _propertyRepository;

    public PropertyTraceService(IPropertyTraceRepository traceRepository, IPropertyRepository propertyRepository)
    {
        _traceRepository = traceRepository;
        _propertyRepository = propertyRepository;
    }

    public async Task<List<PropertyTraceDto>> GetByPropertyAsync(string propertyId)
    {
        var traces = await _traceRepository.GetByPropertyAsync(propertyId);
        return traces.Select(MapToDto).ToList();
    }

    public async Task<PropertyTraceDto> CreateAsync(PropertyTraceDto dto)
    {
        // 🔎 Validar que la propiedad exista
        var property = await _propertyRepository.GetByIdAsync(dto.IdProperty);
        if (property == null)
            throw new InvalidOperationException($"La propiedad con Id '{dto.IdProperty}' no existe.");

        var entity = MapToEntity(dto);
        await _traceRepository.CreateAsync(entity);
        return MapToDto(entity);
    }

    private static PropertyTraceDto MapToDto(PropertyTrace t) => new()
    {
        IdPropertyTrace = t.IdPropertyTrace,
        DateSale = t.DateSale,
        Name = t.Name,
        Value = t.Value,
        Tax = t.Tax,
        IdProperty = t.IdProperty
    };

    private static PropertyTrace MapToEntity(PropertyTraceDto dto) => new()
    {
        IdPropertyTrace = dto.IdPropertyTrace ?? string.Empty,
        DateSale = dto.DateSale,
        Name = dto.Name,
        Value = dto.Value,
        Tax = dto.Tax,
        IdProperty = dto.IdProperty
    };
}
