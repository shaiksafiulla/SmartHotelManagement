using SmartHotel.Domain.Entities;

namespace SmartHotel.Application.Hotels;

public interface IHotelRepository
{
    Task<List<Hotel>> GetAllHotelsAsync();

    Task<Hotel?> GetHotelByIdAsync(int id);

    Task AddHotelAsync(Hotel hotel);

    Task UpdateHotelAsync(Hotel hotel);

    Task DeleteHotelAsync(Hotel hotel);
    Task<List<Hotel>> SearchHotelsAsync(string location);
}