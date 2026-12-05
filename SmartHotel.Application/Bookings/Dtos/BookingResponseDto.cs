namespace SmartHotel.Application.Bookings.Dtos;

public class BookingResponseDto
{
    public int BookingId { get; set; }

    public string GuestName { get; set; } = string.Empty;

    public int HotelId { get; set; }

    public int NumberOfGuests { get; set; }

    public string Status { get; set; } = string.Empty;
}