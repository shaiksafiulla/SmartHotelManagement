using Moq;
using SmartHotel.Domain.Entities;
using SmartHotel.Application.Guests.Dtos;
using SmartHotel.Application.Guests;


namespace SmartHotelApi.Tests.Services;

public class GuestServiceTests
{
    private readonly Mock<IGuestRepository> _guestRepositoryMock;
    private readonly GuestService _guestService;

    public GuestServiceTests()
    {
        _guestRepositoryMock = new Mock<IGuestRepository>();

        _guestService = new GuestService(
            _guestRepositoryMock.Object
        );
    }
    [Fact]
    public async Task GetAllAsync_ReturnsMappedGuestList()
    {
        // Arrange
        var guests = new List<Guest>
    {
        new Guest
        {
            Id = 101,
            FirstName = "John",
            LastName = "Smith",
            Email = "john@example.com",
            PhoneNumber = "9876543210",
            Nationality = "Indian",
            IsActive = true
        },
        new Guest
        {
            Id = 102,
            FirstName = "Sarah",
            LastName = "Wilson",
            Email = "sarah@example.com",
            PhoneNumber = "9876543211",
            Nationality = "British",
            IsActive = true
        }
    };

        _guestRepositoryMock
            .Setup(repository => repository.GetAllAsync())
            .ReturnsAsync(guests);

        // Act
        var result = await _guestService.GetAllAsync();

        // Assert
        Assert.Equal(2, result.Count);

        Assert.Equal(101, result[0].Id);
        Assert.Equal("John", result[0].FirstName);
        Assert.Equal("john@example.com", result[0].Email);

        Assert.Equal(102, result[1].Id);
        Assert.Equal("Sarah", result[1].FirstName);
        Assert.Equal("sarah@example.com", result[1].Email);

        _guestRepositoryMock.Verify(
            repository => repository.GetAllAsync(),
            Times.Once
        );
    }
}