using SmartHotel.Application.Guests.Dtos;

namespace SmartHotel.Application.Guests;

public interface IGuestService
{
    Task<List<GuestResponseDto>> GetAllAsync();

    Task<GuestResponseDto?> GetByIdAsync(int id);

    Task<GuestResponseDto> CreateAsync(GuestRequestDto request);

    Task<bool> UpdateAsync(int id, GuestRequestDto request);

    Task<bool> DeleteAsync(int id);
}