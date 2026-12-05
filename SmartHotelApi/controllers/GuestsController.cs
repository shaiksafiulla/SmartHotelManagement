using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using SmartHotel.Application.Guests.Dtos;
using SmartHotel.Application.Guests;

namespace SmartHotelApi.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class GuestsController : ControllerBase
{
    private readonly IGuestService _guestService;

    public GuestsController(IGuestService guestService)
    {
        _guestService = guestService;
    }

    // GET: api/Guests
    [HttpGet]
    public async Task<ActionResult<List<GuestResponseDto>>> GetAll()
    {
        var guests = await _guestService.GetAllAsync();

        return Ok(guests);
    }

    // GET: api/Guests/4
    [HttpGet("{id:int}")]
    public async Task<ActionResult<GuestResponseDto>> GetById(int id)
    {
        var guest = await _guestService.GetByIdAsync(id);

        if (guest == null)
            return NotFound();

        return Ok(guest);
    }

    // POST: api/Guests
    [HttpPost]
    public async Task<ActionResult<GuestResponseDto>> Create(
        [FromBody] GuestRequestDto request)
    {
        try
        {
            var guest = await _guestService.CreateAsync(request);

            return CreatedAtAction(
                nameof(GetById),
                new { id = guest.Id },
                guest
            );
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (DbUpdateException ex) when (IsDuplicateEmailViolation(ex))
        {
            return Conflict(new
            {
                message = "A guest with this email address already exists."
            });
        }
    }

    // PUT: api/Guests/4
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(
        int id,
        [FromBody] GuestRequestDto request)
    {
        try
        {
            var updated = await _guestService.UpdateAsync(id, request);

            if (!updated)
                return NotFound();

            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return Conflict(new { message = ex.Message });
        }
        catch (DbUpdateException ex) when (IsDuplicateEmailViolation(ex))
        {
            return Conflict(new
            {
                message = "Another guest already uses this email address."
            });
        }
    }

    // DELETE: api/Guests/4

    // DELETE: api/Guests/4
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var deleted = await _guestService.DeleteAsync(id);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
    // Identify PostgreSQL duplicate-email constraint violations.
    private static bool IsDuplicateEmailViolation(
        DbUpdateException exception)
    {
        return exception.GetBaseException() is PostgresException postgresException
            && postgresException.SqlState == PostgresErrorCodes.UniqueViolation
            && postgresException.ConstraintName == "guests_email_key";
    }
}
