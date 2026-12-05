
using Microsoft.EntityFrameworkCore;
using SmartHotel.Infrastructure.Persistence;
using SmartHotel.Domain.Entities;
using SmartHotel.Infrastructure.Persistence.Repositories;

namespace SmartHotelApi.Tests.Repositories;

public class GuestRepositoryTests : IAsyncLifetime
{
    private readonly HotelDbContext _context;
    private readonly GuestRepository _repository;

    public GuestRepositoryTests()
    {
        var connectionString =
            Environment.GetEnvironmentVariable("ConnectionStrings__HotelDb")
            ?? throw new InvalidOperationException(
                "ConnectionStrings__HotelDb environment variable is required. " +
                "Run repository tests through Docker Compose."
            );

        var options = new DbContextOptionsBuilder<HotelDbContext>()
            .UseNpgsql(connectionString)
            .Options;

        _context = new HotelDbContext(options);
        _repository = new GuestRepository(_context);
    }

    public async Task InitializeAsync()
    {
        // Apply the actual PostgreSQL database migrations.
        await _context.Database.EnsureCreatedAsync();

        // Clean test data before each test.
        await _context.Guests.ExecuteDeleteAsync();
    }

    public async Task DisposeAsync()
    {
        await _context.DisposeAsync();
    }

    private static Guest CreateGuest(
        string email = "john@example.com",
        bool isActive = true)
    {
        return new Guest
        {
            FirstName = "John",
            LastName = "Smith",
            Email = email,
            PhoneNumber = "9876543210",
            Nationality = "Indian",
            IsActive = isActive
        };
    }

    [Fact]
    public async Task GetAllAsync_ReturnsOnlyActiveGuestsOrderedById()
    {
        var inactiveGuest = CreateGuest("inactive@example.com", false);
        var secondGuest = CreateGuest("second@example.com");
        var firstGuest = CreateGuest("first@example.com");

        _context.Guests.AddRange(
            inactiveGuest,
            secondGuest,
            firstGuest);

        await _context.SaveChangesAsync();

        var result = await _repository.GetAllAsync();

        Assert.Equal(2, result.Count);
        Assert.All(result, guest => Assert.True(guest.IsActive));

        Assert.Equal(
            result.OrderBy(g => g.Id).Select(g => g.Id),
            result.Select(g => g.Id));
    }

    [Fact]
    public async Task GetByIdAsync_WhenGuestExists_ReturnsGuest()
    {
        var guest = CreateGuest();

        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();

        var result = await _repository.GetByIdAsync(guest.Id);

        Assert.NotNull(result);
        Assert.Equal(guest.Id, result.Id);
        Assert.Equal(guest.Email, result.Email);
    }

    [Fact]
    public async Task GetByIdAsync_WhenGuestDoesNotExist_ReturnsNull()
    {
        var result = await _repository.GetByIdAsync(999999);

        Assert.Null(result);
    }

    [Fact]
    public async Task EmailExistsAsync_WhenEmailExists_ReturnsTrue()
    {
        _context.Guests.Add(CreateGuest());
        await _context.SaveChangesAsync();

        var result = await _repository.EmailExistsAsync(
            "john@example.com");

        Assert.True(result);
    }

    [Fact]
    public async Task EmailExistsAsync_IsCaseInsensitive()
    {
        _context.Guests.Add(CreateGuest());
        await _context.SaveChangesAsync();

        var result = await _repository.EmailExistsAsync(
            "JOHN@EXAMPLE.COM");

        Assert.True(result);
    }

    [Fact]
    public async Task EmailExistsAsync_WhenExcludingSameGuest_ReturnsFalse()
    {
        var guest = CreateGuest();

        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();

        var result = await _repository.EmailExistsAsync(
            guest.Email,
            guest.Id);

        Assert.False(result);
    }

    [Fact]
    public async Task AddAsync_AndSaveChangesAsync_PersistGuest()
    {
        var guest = CreateGuest();

        await _repository.AddAsync(guest);
        await _repository.SaveChangesAsync();

        Assert.True(guest.Id > 0);

        var savedGuest = await _context.Guests
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == guest.Id);

        Assert.NotNull(savedGuest);
        Assert.Equal(guest.Email, savedGuest.Email);
    }

    [Fact]
    public async Task Delete_RemovesGuestFromDatabaseAfterSaveChanges()
    {
        var guest = CreateGuest();

        _context.Guests.Add(guest);
        await _context.SaveChangesAsync();

        _repository.Delete(guest);
        await _repository.SaveChangesAsync();

        var deletedGuest = await _context.Guests
            .AsNoTracking()
            .FirstOrDefaultAsync(g => g.Id == guest.Id);

        Assert.Null(deletedGuest);
    }
}
