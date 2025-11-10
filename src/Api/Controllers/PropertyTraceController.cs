using Application.DTOs;
using Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PropertyTraceController : ControllerBase
{
    private readonly PropertyTraceService _service;

    public PropertyTraceController(PropertyTraceService service)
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
    public async Task<IActionResult> Create(PropertyTraceDto dto)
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
}
