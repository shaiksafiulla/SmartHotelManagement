
using Microsoft.AspNetCore.Mvc;
using Moq;
using SmartHotelApi.Controllers;
using SmartHotel.Application.Guests.Dtos;
using SmartHotel.Application.Guests;

namespace SmartHotelApi.Tests.Controllers;

public class GuestsControllerTests
{
    private readonly Mock<IGuestService> _guestServiceMock;
    private readonly GuestsController _controller;

    public GuestsControllerTests()
    {
        _guestServiceMock = new Mock<IGuestService>();

        _controller = new GuestsController(
            _guestServiceMock.Object
        );
    }

    [Fact]
    public async Task GetAll_ReturnsOkWithGuestList()
    {
        // Arrange
        var guests = new List<GuestResponseDto>
        {
            new GuestResponseDto
            {
                Id = 1,
                FirstName = "John",
                LastName = "Smith",
                Email = "john@example.com"
            },
            new GuestResponseDto
            {
                Id = 2,
                FirstName = "Sarah",
                LastName = "Jones",
                Email = "sarah@example.com"
            }
        };

        _guestServiceMock
            .Setup(service => service.GetAllAsync())
            .ReturnsAsync(guests);

        // Act
        var result = await _controller.GetAll();

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result
        );

        var returnedGuests =
            Assert.IsType<List<GuestResponseDto>>(okResult.Value);

        Assert.Equal(2, returnedGuests.Count);

        _guestServiceMock.Verify(
            service => service.GetAllAsync(),
            Times.Once
        );
    }

    [Fact]
    public async Task GetById_WhenGuestExists_ReturnsOk()
    {
        // Arrange
        var guest = new GuestResponseDto
        {
            Id = 1,
            FirstName = "John",
            LastName = "Smith",
            Email = "john@example.com"
        };

        _guestServiceMock
            .Setup(service => service.GetByIdAsync(1))
            .ReturnsAsync(guest);

        // Act
        var result = await _controller.GetById(1);

        // Assert
        var okResult = Assert.IsType<OkObjectResult>(
            result.Result
        );

        var returnedGuest =
            Assert.IsType<GuestResponseDto>(okResult.Value);

        Assert.Equal(1, returnedGuest.Id);
        Assert.Equal("John", returnedGuest.FirstName);

        _guestServiceMock.Verify(
            service => service.GetByIdAsync(1),
            Times.Once
        );
    }

    [Fact]
    public async Task GetById_WhenGuestDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _guestServiceMock
            .Setup(service => service.GetByIdAsync(999))
            .ReturnsAsync((GuestResponseDto?)null);

        // Act
        var result = await _controller.GetById(999);

        // Assert
        Assert.IsType<NotFoundResult>(result.Result);

        _guestServiceMock.Verify(
            service => service.GetByIdAsync(999),
            Times.Once
        );
    }

    [Fact]
    public async Task Create_WhenGuestIsCreated_ReturnsCreatedAtAction()
    {
        // Arrange
        var request = new GuestRequestDto
        {
            FirstName = "David",
            LastName = "Wilson",
            Email = "david@example.com",
            PhoneNumber = "+919876543210",
            Nationality = "Indian"
        };

        var createdGuest = new GuestResponseDto
        {
            Id = 3,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email
        };

        _guestServiceMock
            .Setup(service => service.CreateAsync(request))
            .ReturnsAsync(createdGuest);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);

        Assert.Equal(nameof(GuestsController.GetById), createdResult.ActionName);
        Assert.Equal(3, createdResult.RouteValues!["id"]);

        var returnedGuest =
            Assert.IsType<GuestResponseDto>(createdResult.Value);

        Assert.Equal("David", returnedGuest.FirstName);
        Assert.Equal("david@example.com", returnedGuest.Email);

        _guestServiceMock.Verify(
            service => service.CreateAsync(request),
            Times.Once
        );
    }

    [Fact]
    public async Task Create_WhenGuestAlreadyExists_ReturnsConflict()
    {
        // Arrange
        var request = new GuestRequestDto
        {
            FirstName = "David",
            LastName = "Wilson",
            Email = "david@example.com",
            PhoneNumber = "+919876543210",
            Nationality = "Indian"
        };

        _guestServiceMock
            .Setup(service => service.CreateAsync(request))
            .ThrowsAsync(new InvalidOperationException(
                "A guest with this email already exists."
            ));

        // Act
        var result = await _controller.Create(request);

        // Assert
        var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);

        Assert.Equal(409, conflictResult.StatusCode);

        _guestServiceMock.Verify(
            service => service.CreateAsync(request),
            Times.Once
        );
    }

    [Fact]
    public async Task Update_WhenGuestExists_ReturnsNoContent()
    {
        // Arrange
        var request = new GuestRequestDto
        {
            FirstName = "John",
            LastName = "Updated",
            Email = "john.updated@example.com",
            PhoneNumber = "+919876543210",
            Nationality = "Indian"
        };

        _guestServiceMock
            .Setup(service => service.UpdateAsync(1, request))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Update(1, request);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _guestServiceMock.Verify(
            service => service.UpdateAsync(1, request),
            Times.Once
        );
    }


    [Fact]
    public async Task Update_WhenGuestDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        var request = new GuestRequestDto
        {
            FirstName = "John",
            LastName = "Updated",
            Email = "john.updated@example.com",
            PhoneNumber = "+919876543210",
            Nationality = "Indian"
        };

        _guestServiceMock
            .Setup(service => service.UpdateAsync(999, request))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Update(999, request);

        // Assert
        Assert.IsType<NotFoundResult>(result);

        _guestServiceMock.Verify(
            service => service.UpdateAsync(999, request),
            Times.Once
        );
    }


    [Fact]
    public async Task Delete_WhenGuestExists_ReturnsNoContent()
    {
        // Arrange
        _guestServiceMock
            .Setup(service => service.DeleteAsync(1))
            .ReturnsAsync(true);

        // Act
        var result = await _controller.Delete(1);

        // Assert
        Assert.IsType<NoContentResult>(result);

        _guestServiceMock.Verify(
            service => service.DeleteAsync(1),
            Times.Once
        );
    }

    [Fact]
    public async Task Delete_WhenGuestDoesNotExist_ReturnsNotFound()
    {
        // Arrange
        _guestServiceMock
            .Setup(service => service.DeleteAsync(999))
            .ReturnsAsync(false);

        // Act
        var result = await _controller.Delete(999);

        // Assert
        Assert.IsType<NotFoundResult>(result);

        _guestServiceMock.Verify(
            service => service.DeleteAsync(999),
            Times.Once
        );
    }


    [Fact]
    public async Task Update_WhenEmailAlreadyExists_ReturnsConflict()
    {
        // Arrange
        var request = new GuestRequestDto
        {
            FirstName = "John",
            LastName = "Smith",
            Email = "existing@example.com",
            PhoneNumber = "+919876543210",
            Nationality = "Indian"
        };

        _guestServiceMock
            .Setup(service => service.UpdateAsync(1, request))
            .ThrowsAsync(new InvalidOperationException(
                "Another guest already uses this email address."
            ));

        // Act
        var result = await _controller.Update(1, request);

        // Assert
        var conflictResult = Assert.IsType<ConflictObjectResult>(result);

        Assert.Equal(409, conflictResult.StatusCode);

        _guestServiceMock.Verify(
            service => service.UpdateAsync(1, request),
            Times.Once
        );
    }

    [Fact]
    public async Task Create_WhenDatabaseReportsDuplicateEmail_ReturnsConflict()
    {
        // Arrange
        var request = new GuestRequestDto
        {
            FirstName = "David",
            LastName = "Wilson",
            Email = "david@example.com",
            PhoneNumber = "+919876543210",
            Nationality = "Indian"
        };

        var postgresException = new Npgsql.PostgresException(
            "Duplicate email",
            "ERROR",
            "ERROR",
            Npgsql.PostgresErrorCodes.UniqueViolation,
            constraintName: "guests_email_key"
        );

        var dbException = new Microsoft.EntityFrameworkCore.DbUpdateException(
            "Database update failed.",
            postgresException
        );

        _guestServiceMock
            .Setup(service => service.CreateAsync(request))
            .ThrowsAsync(dbException);

        // Act
        var result = await _controller.Create(request);

        // Assert
        var conflictResult = Assert.IsType<ConflictObjectResult>(result.Result);

        Assert.Equal(409, conflictResult.StatusCode);

        _guestServiceMock.Verify(
            service => service.CreateAsync(request),
            Times.Once
        );
    }

    [Fact]
    public async Task Create_WhenDifferentDatabaseConstraintFails_PropagatesException()
    {
        // Arrange
        var request = new GuestRequestDto
        {
            FirstName = "David",
            LastName = "Wilson",
            Email = "david@example.com",
            PhoneNumber = "+919876543210",
            Nationality = "Indian"
        };

        var postgresException = new Npgsql.PostgresException(
            "Foreign key violation",
            "ERROR",
            "ERROR",
            Npgsql.PostgresErrorCodes.ForeignKeyViolation,
            constraintName: "some_other_constraint"
        );

        var dbException = new Microsoft.EntityFrameworkCore.DbUpdateException(
            "Database update failed.",
            postgresException
        );

        _guestServiceMock
            .Setup(service => service.CreateAsync(request))
            .ThrowsAsync(dbException);

        // Act & Assert
        await Assert.ThrowsAsync<
            Microsoft.EntityFrameworkCore.DbUpdateException
        >(() => _controller.Create(request));

        _guestServiceMock.Verify(
            service => service.CreateAsync(request),
            Times.Once
        );
    }


    [Fact]
    public async Task Update_WhenDatabaseReportsDuplicateEmail_ReturnsConflict()
    {
        // Arrange
        var request = new GuestRequestDto
        {
            FirstName = "John",
            LastName = "Smith",
            Email = "existing@example.com",
            PhoneNumber = "+919876543210",
            Nationality = "Indian"
        };

        var postgresException = new Npgsql.PostgresException(
            "Duplicate email",
            "ERROR",
            "ERROR",
            Npgsql.PostgresErrorCodes.UniqueViolation,
            constraintName: "guests_email_key"
        );

        var dbException = new Microsoft.EntityFrameworkCore.DbUpdateException(
            "Database update failed.",
            postgresException
        );

        _guestServiceMock
            .Setup(service => service.UpdateAsync(1, request))
            .ThrowsAsync(dbException);

        // Act
        var result = await _controller.Update(1, request);

        // Assert
        var conflictResult = Assert.IsType<ConflictObjectResult>(result);

        Assert.Equal(409, conflictResult.StatusCode);

        _guestServiceMock.Verify(
            service => service.UpdateAsync(1, request),
            Times.Once
        );
    }

    [Fact]
    public async Task Update_WhenDifferentDatabaseConstraintFails_PropagatesException()
    {
        // Arrange
        var request = new GuestRequestDto
        {
            FirstName = "John",
            LastName = "Smith",
            Email = "john@example.com",
            PhoneNumber = "+919876543210",
            Nationality = "Indian"
        };

        var postgresException = new Npgsql.PostgresException(
            "Foreign key violation",
            "ERROR",
            "ERROR",
            Npgsql.PostgresErrorCodes.ForeignKeyViolation,
            constraintName: "some_other_constraint"
        );

        var dbException = new Microsoft.EntityFrameworkCore.DbUpdateException(
            "Database update failed.",
            postgresException
        );

        _guestServiceMock
            .Setup(service => service.UpdateAsync(1, request))
            .ThrowsAsync(dbException);

        // Act & Assert
        await Assert.ThrowsAsync<
            Microsoft.EntityFrameworkCore.DbUpdateException
        >(() => _controller.Update(1, request));

        _guestServiceMock.Verify(
            service => service.UpdateAsync(1, request),
            Times.Once
        );
    }


}
