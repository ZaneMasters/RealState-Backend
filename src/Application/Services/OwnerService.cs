using Application.DTOs;
using Domain.Entities;
using Domain.Interfaces;

namespace Application.Services;

public class OwnerService
{
    private readonly IOwnerRepository _repository;

    public OwnerService(IOwnerRepository repository)
    {
        _repository = repository;
    }

    public async Task<List<OwnerDto>> GetAllAsync()
    {
        var owners = await _repository.GetAllAsync();
        return owners.Select(MapToDto).ToList();
    }

    public async Task<OwnerDto?> GetByIdAsync(string id)
    {
        var owner = await _repository.GetByIdAsync(id);
        return owner == null ? null : MapToDto(owner);
    }

    public async Task<OwnerDto> CreateAsync(OwnerDto dto)
    {
        var entity = MapToEntity(dto);
        await _repository.CreateAsync(entity);
        return MapToDto(entity);
    }

    public async Task UpdateAsync(string id, OwnerDto dto)
    {
        var entity = MapToEntity(dto);
        entity.IdOwner = id;
        await _repository.UpdateAsync(id, entity);
    }

    public async Task DeleteAsync(string id) =>
        await _repository.DeleteAsync(id);

    private static OwnerDto MapToDto(Owner o) => new()
    {
        IdOwner = o.IdOwner,
        Name = o.Name,
        Address = o.Address,
        Photo = o.Photo,
        Birthday = o.Birthday
    };

    private static Owner MapToEntity(OwnerDto dto) => new()
    {
        IdOwner = dto.IdOwner ?? string.Empty,
        Name = dto.Name,
        Address = dto.Address,
        Photo = dto.Photo,
        Birthday = dto.Birthday
    };
}
