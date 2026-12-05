using Microsoft.AspNetCore.Mvc;
namespace SmartHotelApi.Controllers;

using Microsoft.EntityFrameworkCore;
using SmartHotel.Domain.Entities;
using SmartHotel.Application.Bookings.Dtos;
using SmartHotel.Application.Hotels.Dtos;
using SmartHotel.Application.Hotels;
using SmartHotel.Application.Bookings;
using SmartHotel.Infrastructure.Persistence;
using Microsoft.AspNetCore.Routing.Tree;
using Microsoft.AspNetCore.Authorization;

[ApiController]
[Route("api/[controller]")]
public class HotelsController : ControllerBase
{
    private readonly HotelBookingService _hotelBookingService;
    private readonly IHotelRepository _hotelRepository;
    private readonly ILogger<HotelsController> _logger;
    private readonly HotelDbContext _context;


    public HotelsController(HotelBookingService hotelBookingService, ILogger<HotelsController> logger, IHotelRepository hotelRepository, HotelDbContext context)
    {
        _hotelBookingService = hotelBookingService;
        _hotelRepository = hotelRepository;
        _logger = logger;
        _context = context;
    }

   

    //HTTP Method Matching

    [HttpPost("booking")]
    public IActionResult CreateBooking([FromBody] BookingRequest request)
    {
        if (!_hotelBookingService.IsHotelAvailable(request.HotelId))
        {
            return BadRequest("Hotel not found.");
        }

        var response = new BookingResponseDto
        {
            BookingId = 5001,
            GuestName = request.GuestName,
            HotelId = request.HotelId,
            NumberOfGuests = request.NumberOfGuests,
            Status = "Confirmed"
        };

        return Ok(response);
    }

    [HttpGet("headers")]
    public IActionResult GetHeaders()
    {
        var userAgent = Request.Headers.UserAgent.ToString();

        return Ok($"Client: {userAgent}");
    }
    [HttpPost("guest-form")]
    public IActionResult SubmitGuestForm([FromForm] string guestName)
    {
        return Ok($"Guest received: {guestName}");
    }
    // [HttpGet("details")]
    // public IActionResult GetHotelDetails()
    // {
    //     var hotel = new Hotel
    //     {
    //         Id = 101,
    //         Name = "Grand Palace",
    //         Location = "Bengaluru",
    //         Rating = 5,
    //         AdminNotes = "VIP customer pricing enabled"
    //     };

    //     return Ok(hotel);
    // }
    [HttpGet("details")]
    public IActionResult GetHotelDetails()
    {
        var hotel = new Hotel
        {
            Id = 101,
            Name = "Grand Palace",
            Location = "Bengaluru",
            Rating = 5,
            // AdminNotes = "VIP customer pricing enabled"
        };

        var response = new HotelResponseDto
        {
            Id = hotel.Id,
            Name = hotel.Name,
            Location = hotel.Location,
            Rating = hotel.Rating
        };

        return Ok(response);
    }
    [HttpGet("async-demo")]
    public async Task<IActionResult> GetAsyncDemo()
    {
        await Task.Delay(3000); //It simulates an asynchronous operation that takes three seconds.

        return Ok("Hotel details received.");
    }
    [HttpGet("exception-demo")]
    public IActionResult GetExceptionDemo()
    {
        try
        {
            int number = 10;
            int result = number / 2;

            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        finally
        {
            Console.WriteLine("Exception demo completed.");
        }
    }
    [HttpGet("global-exception-demo")]
    public IActionResult GetGlobalExceptionDemo()
    {
        int number = 10;
        int result = number / 0;
        return Ok(result);
    }
    [HttpGet("logging-demo")]
    public IActionResult GetLoggingDemo()
    {
        try
        {
            int number = 10;
            int result = number / 0;

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while processing the hotel request.");

            return StatusCode(500, "An unexpected error occurred.");
        }
    }


    [Authorize] //both admin + receptionist can access
    [HttpGet]
    public async Task<IActionResult> GetHotels()
    {       
        var hotels = await _hotelRepository.GetAllHotelsAsync();
        return Ok(hotels);
    }
    [HttpGet("{id}")]
    public async Task<IActionResult> GetHotelById(int id)
    {     
        var hotel = await _hotelRepository.GetHotelByIdAsync(id);
        if (hotel == null)
        {
            return NotFound("Hotel not found.");
        }
        return Ok(hotel);
    }
    [Authorize(Roles = "Admin")] // only admin has this permiss ion.. no others
    [HttpPost]
    public async Task<IActionResult> CreateHotel([FromBody] Hotel hotel)
    {       
        await _hotelRepository.AddHotelAsync(hotel);
        return Ok(hotel);
    }
    [Authorize(Roles = "Receptionist")]// only receoptionist
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateHotel(int id, [FromBody] Hotel updatedHotel)
    {    
        var hotel = await _hotelRepository.GetHotelByIdAsync(id);
        if (hotel == null)
        {
            return NotFound("Hotel not found.");
        }
        hotel.Name = updatedHotel.Name;
        hotel.Location = updatedHotel.Location;
        hotel.Rating = updatedHotel.Rating;
        await _context.SaveChangesAsync();

        return Ok(hotel);
    }
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteHotel(int id)
    {        
        var hotel = await _hotelRepository.GetHotelByIdAsync(id);
        if (hotel == null)
        {
            return NotFound("Hotel not found.");
        }
        await _hotelRepository.DeleteHotelAsync(hotel);
        return Ok("Hotel deleted successfully.");
    }
    [Authorize(Policy = "ReservationsOnly")]
    [HttpGet("search")]
    public async Task<IActionResult> SearchHotels([FromQuery] string location)
    {       
        var hotels = await _hotelRepository.SearchHotelsAsync(location);
        return Ok(hotels);
    }
}
