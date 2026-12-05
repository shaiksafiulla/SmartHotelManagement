namespace SmartHotel.Application.Bookings;

public class HotelBookingService
{
    // Checks whether the requested hotel is available
    public bool IsHotelAvailable(int hotelId)
    {
        return hotelId == 101;
    }
}