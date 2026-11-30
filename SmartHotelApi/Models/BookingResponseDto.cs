namespace SmartHotelApi.Models;

public class BookingResponseDto
{
    public int BookingId { get; set; }

    public string GuestName { get; set; }

    public int HotelId { get; set; }

    public int NumberOfGuests { get; set; }

    public string Status { get; set; }
}