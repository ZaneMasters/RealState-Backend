using Application.DTOs;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using Moq;
using Xunit;
using FluentAssertions;

namespace Application.Tests;

public class PropertyServiceTests
{
    private readonly Mock<IPropertyRepository> _mockRepo;
    private readonly PropertyService _service;

    public PropertyServiceTests()
    {
        _mockRepo = new Mock<IPropertyRepository>();
        _service = new PropertyService(_mockRepo.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldInsertProperty()
    {
        var dto = new PropertyDto
        {
            Name = "Casa del Lago",
            Address = "Calle 10 #5-12",
            Price = 1000000,
            CodeInternal = "P001",
            Year = 2023,
            IdOwner = "1"
        };

        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Property>())).Returns(Task.CompletedTask);

        var result = await _service.CreateAsync(dto);

        result.Name.Should().Be("Casa del Lago");
        _mockRepo.Verify(r => r.CreateAsync(It.IsAny<Property>()), Times.Once);
    }

    [Fact]
    public async Task GetFilteredAsync_ShouldReturnProperties()
    {
        var list = new List<Property> { new Property { Name = "A" }, new Property { Name = "B" } };
        _mockRepo.Setup(r => r.FilterAsync(null, null, null, null)).ReturnsAsync(list);

        var result = await _service.GetFilteredAsync(null, null, null, null);

        result.Should().HaveCount(2);
    }
}
