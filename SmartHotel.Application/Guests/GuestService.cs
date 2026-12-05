using SmartHotel.Domain.Entities;
using SmartHotel.Application.Guests.Dtos;

namespace SmartHotel.Application.Guests;

public class GuestService : IGuestService
{
    private readonly IGuestRepository _guestRepository;

    public GuestService(IGuestRepository guestRepository)
    {
        _guestRepository = guestRepository;
    }

    public async Task<List<GuestResponseDto>> GetAllAsync()
    {
        var guests = await _guestRepository.GetAllAsync();

        return guests.Select(MapToResponse).ToList();
    }

    public async Task<GuestResponseDto?> GetByIdAsync(int id)
    {
        var guest = await _guestRepository.GetByIdAsync(id);

        return guest == null ? null : MapToResponse(guest);
    }

    public async Task<GuestResponseDto> CreateAsync(
        GuestRequestDto request)
    {
        var email = request.Email.Trim();

        if (await _guestRepository.EmailExistsAsync(email))
        {
            throw new InvalidOperationException(
                "A guest with this email address already exists."
            );
        }

        var guest = new Guest
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Email = email,
            PhoneNumber = request.PhoneNumber.Trim(),
            Nationality = request.Nationality.Trim()
        };

        await _guestRepository.AddAsync(guest);
        await _guestRepository.SaveChangesAsync();

        return MapToResponse(guest);
    }

    public async Task<bool> UpdateAsync(
        int id,
        GuestRequestDto request)
    {
        var guest = await _guestRepository.GetByIdAsync(id);

        if (guest == null || !guest.IsActive)
            return false;

        var email = request.Email.Trim();

        if (await _guestRepository.EmailExistsAsync(email, id))
        {
            throw new InvalidOperationException(
                "Another guest already uses this email address."
            );
        }

        guest.FirstName = request.FirstName.Trim();
        guest.LastName = request.LastName.Trim();
        guest.Email = email;
        guest.PhoneNumber = request.PhoneNumber.Trim();
        guest.Nationality = request.Nationality.Trim();

        await _guestRepository.SaveChangesAsync();

        return true;
    }


public async Task<bool> DeleteAsync(int id)
{
    var guest = await _guestRepository.GetByIdAsync(id);

    if (guest == null || !guest.IsActive)
        return false;

    guest.IsActive = false;

    await _guestRepository.SaveChangesAsync();

    return true;
}

    private static GuestResponseDto MapToResponse(Guest guest)
    {
        return new GuestResponseDto
        {
            Id = guest.Id,
            FirstName = guest.FirstName,
            LastName = guest.LastName,
            Email = guest.Email,
            PhoneNumber = guest.PhoneNumber,
            Nationality = guest.Nationality
        };
    }
}