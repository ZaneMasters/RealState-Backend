using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertyImageController : ControllerBase
{
    private readonly PropertyImageService _service;

    public PropertyImageController(PropertyImageService service)
    {
        _service = service;
    }

    [HttpGet("{propertyId:length(24)}")]
    public async Task<IActionResult> GetByProperty(string propertyId)
    {
        var result = await _service.GetByPropertyAsync(propertyId);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(PropertyImageDto dto)
    {
        try
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetByProperty), new { propertyId = created.IdProperty }, created);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPut("{id:length(24)}")]
    public async Task<IActionResult> Update(string id, PropertyImageDto dto)
    {
        try
        {
            await _service.UpdateAsync(id, dto);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:length(24)}")]
    public async Task<IActionResult> Delete(string id)
    {
        await _service.DeleteAsync(id);
        return NoContent();
    }
}
