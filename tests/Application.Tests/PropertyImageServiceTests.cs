using Application.DTOs;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using Moq;
using Xunit;
using FluentAssertions;

namespace Application.Tests;

public class PropertyImageServiceTests
{
    private readonly Mock<IPropertyImageRepository> _mockImageRepo;
    private readonly Mock<IPropertyRepository> _mockPropertyRepo;
    private readonly PropertyImageService _service;

    public PropertyImageServiceTests()
    {
        _mockImageRepo = new Mock<IPropertyImageRepository>();
        _mockPropertyRepo = new Mock<IPropertyRepository>();
        _service = new PropertyImageService(_mockImageRepo.Object, _mockPropertyRepo.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldThrow_WhenPropertyDoesNotExist()
    {
        // Arrange
        var dto = new PropertyImageDto { IdProperty = "123", File = "img.png", Enabled = true };
        _mockPropertyRepo.Setup(r => r.GetByIdAsync("123")).ReturnsAsync((Property?)null);

        // Act
        var act = async () => await _service.CreateAsync(dto);

        // Assert
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("La propiedad con Id '123' no existe.");
    }

    [Fact]
    public async Task CreateAsync_ShouldInsertImage_WhenPropertyExists()
    {
        // Arrange
        var dto = new PropertyImageDto { IdProperty = "1", File = "img.png", Enabled = true };
        _mockPropertyRepo.Setup(r => r.GetByIdAsync("1")).ReturnsAsync(new Property { IdProperty = "1" });
        _mockImageRepo.Setup(r => r.CreateAsync(It.IsAny<PropertyImage>())).Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        result.File.Should().Be("img.png");
        _mockImageRepo.Verify(r => r.CreateAsync(It.IsAny<PropertyImage>()), Times.Once);
    }
}
