using SmartHotel.Domain.Entities;

namespace SmartHotel.Application.Guests;

public interface IGuestRepository
{
    Task<List<Guest>> GetAllAsync();

    Task<Guest?> GetByIdAsync(int id);

    Task<bool> EmailExistsAsync(string email, int? excludeGuestId = null);

    Task AddAsync(Guest guest);

    Task SaveChangesAsync();

    void Delete(Guest guest);
}