using Microsoft.EntityFrameworkCore;
using SmartHotel.Infrastructure.Persistence;
using SmartHotel.Domain.Entities;
using SmartHotel.Application.Hotels;

namespace SmartHotel.Infrastructure.Persistence.Repositories;

public class HotelRepository : IHotelRepository
{
    private readonly HotelDbContext _context;

    public HotelRepository(HotelDbContext context)
    {
        _context = context;
    }

    public async Task<List<Hotel>> GetAllHotelsAsync()
    {
        return await _context.Hotels
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Hotel?> GetHotelByIdAsync(int id)
    {
        return await _context.Hotels.FindAsync(id);
    }

    public async Task AddHotelAsync(Hotel hotel)
    {
        _context.Hotels.Add(hotel);
        await _context.SaveChangesAsync();
    }

    public async Task UpdateHotelAsync(Hotel hotel)
    {
        await _context.SaveChangesAsync();
    }

    public async Task DeleteHotelAsync(Hotel hotel)
    {
        _context.Hotels.Remove(hotel);
        await _context.SaveChangesAsync();
    }
    public async Task<List<Hotel>> SearchHotelsAsync(string location)
    {
        return await _context.Hotels
            .AsNoTracking()
            .Where(h => h.Location == location)
            .ToListAsync();
    }
}