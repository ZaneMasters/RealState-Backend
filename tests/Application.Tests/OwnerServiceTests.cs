using Application.DTOs;
using Application.Services;
using Domain.Entities;
using Domain.Interfaces;
using Moq;
using Xunit;
using FluentAssertions;

namespace Application.Tests;

public class OwnerServiceTests
{
    private readonly Mock<IOwnerRepository> _mockRepo;
    private readonly OwnerService _service;

    public OwnerServiceTests()
    {
        _mockRepo = new Mock<IOwnerRepository>();
        _service = new OwnerService(_mockRepo.Object);
    }

    [Fact]
    public async Task CreateAsync_ShouldReturnCreatedOwner()
    {
        // Arrange
        var dto = new OwnerDto { Name = "Juan", Address = "Calle 123", Photo = "img.png", Birthday = DateTime.Now };
        _mockRepo.Setup(r => r.CreateAsync(It.IsAny<Owner>())).Returns(Task.CompletedTask);

        // Act
        var result = await _service.CreateAsync(dto);

        // Assert
        result.Should().NotBeNull();
        result.Name.Should().Be("Juan");
        _mockRepo.Verify(r => r.CreateAsync(It.IsAny<Owner>()), Times.Once);
    }

    [Fact]
    public async Task GetAllAsync_ShouldReturnListOfOwners()
    {
        // Arrange
        var list = new List<Owner> { new Owner { Name = "Juan" }, new Owner { Name = "Pedro" } };
        _mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(list);

        // Act
        var result = await _service.GetAllAsync();

        // Assert
        result.Should().HaveCount(2);
        result.First().Name.Should().Be("Juan");
    }
}
