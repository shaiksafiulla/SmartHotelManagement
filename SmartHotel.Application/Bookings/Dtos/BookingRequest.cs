namespace SmartHotel.Application.Bookings.Dtos;
using System.ComponentModel.DataAnnotations;

// public class BookingRequest
// {
//     public string GuestName { get; set; } = string.Empty;

//     public int HotelId { get; set; }

//     public int NumberOfGuests { get; set; }
// }

// public class BookingRequest
// {
//     [Required]
//     public string GuestName { get; set; } = string.Empty;

//     [Range(1, int.MaxValue)]
//     public int HotelId { get; set; }

//     [Range(1, 10)]
//     public int NumberOfGuests { get; set; }
// }


public class BookingRequest
{
    [Required(ErrorMessage = "Guest name is required.")]
    public string GuestName { get; set; } = string.Empty;

    [Range(1, int.MaxValue, ErrorMessage = "Please provide a valid hotel ID.")]
    public int HotelId { get; set; }

    [Range(1, 10, ErrorMessage = "Number of guests must be between 1 and 10.")]
    public int NumberOfGuests { get; set; }
}


