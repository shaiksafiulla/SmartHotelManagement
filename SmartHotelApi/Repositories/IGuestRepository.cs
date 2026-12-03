using SmartHotelApi.Models;

namespace SmartHotelApi.Repositories;

public interface IGuestRepository
{
    Task<List<Guest>> GetAllAsync();

    Task<Guest?> GetByIdAsync(int id);

    Task<bool> EmailExistsAsync(string email, int? excludeGuestId = null);

    Task AddAsync(Guest guest);

    Task SaveChangesAsync();

    void Delete(Guest guest);
}