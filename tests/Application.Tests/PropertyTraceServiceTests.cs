using Application.DTOs;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using Moq;
using Xunit;
using FluentAssertions;

namespace Application.Tests;

public class PropertyTraceServiceTests
{
    private readonly Mock<IPropertyTraceRepository> _mockTraceRepo;
    private readonly Mock<IPropertyRepository> _mockPropertyRepo;
    private readonly PropertyTraceService _service;

    public PropertyTraceServiceTests()
    {
        _mockTraceRepo = new Mock<IPropertyTraceRepository>();
        _mockPropertyRepo = new Mock<IPropertyRepository>();
        _service = new PropertyTraceService(_mockTraceRepo.Object, _mockPropertyRepo.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenPropertyDoesNotExist()
    {
        var dto = new PropertyTraceDto { IdProperty = "999", Name = "Venta", Value = 100000, Tax = 5000 };
        _mockPropertyRepo.Setup(r => r.GetByIdAsync("999")).ReturnsAsync((Property?)null);

        var act = async () => await _service.CreateAsync(dto);

        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("La propiedad con Id '999' no existe.");
    }

    [Fact]
    public async Task CreateAsync_ShouldInsertTrace_WhenPropertyExists()
    {
        var dto = new PropertyTraceDto { IdProperty = "1", Name = "Venta", Value = 100000, Tax = 5000 };
        _mockPropertyRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(new Property { IdProperty = "1" });
        _mockTraceRepo.Setup(r => r.CreateAsync(It.IsAny<PropertyTrace>())).Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(dto);

        result.Name.Should().Be("Venta");
        _mockTraceRepo.Verify(r => r.CreateAsync(It.IsAny<PropertyTrace>()), Times.Once);
    }
}
