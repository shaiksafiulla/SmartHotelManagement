using Microsoft.EntityFrameworkCore;
using SmartHotel.Infrastructure.Persistence;
using SmartHotel.Domain.Entities;
using SmartHotel.Application.Guests;

namespace SmartHotel.Infrastructure.Persistence.Repositories;

public class GuestRepository : IGuestRepository
{
    private readonly HotelDbContext _context;

    public GuestRepository(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<List<Guest>> GetAllAsync()
    {
        return await _context.Guests
            .AsNoTracking()
            .Where(g => g.IsActive)
            .OrderBy(g => g.Id)
            .ToListAsync();
    }

    public async Task<Guest?> GetByIdAsync(int id)
    {
        return await _context.Guests
            .FirstOrDefaultAsync(g => g.Id == id && g.IsActive);
    }

    public async Task<bool> EmailExistsAsync(
        string email,
        int? excludeGuestId = null)
    {
        return await _context.Guests.AnyAsync(g =>
            g.Email.ToLower() == email.ToLower() &&
            (!excludeGuestId.HasValue || g.Id != excludeGuestId.Value)
        );
    }

    public async Task AddAsync(Guest guest)
    {
        await _context.Guests.AddAsync(guest);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public void Delete(Guest guest)
    {
        _context.Guests.Remove(guest);
    }
}