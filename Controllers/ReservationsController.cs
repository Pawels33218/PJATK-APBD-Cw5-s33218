using Microsoft.AspNetCore.Mvc;
using WebApplication1.AppData;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetReservations(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        var reservations = Data.Reservations.AsQueryable();

        if (date.HasValue)
            reservations = reservations.Where(r => r.Date == date.Value);

        if (!string.IsNullOrWhiteSpace(status))
            reservations = reservations.Where(r =>
                r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            reservations = reservations.Where(r => r.RoomId == roomId.Value);

        return Ok(reservations.ToList());
    }

    [HttpGet("{id:int}")]
    public IActionResult GetReservation(int id)
    {
        var reservation = Data.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound();

        return Ok(reservation);
    }

    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation newReservation)
    {
        var room = Data.Rooms.FirstOrDefault(r => r.Id == newReservation.RoomId);

        if (room == null)
            return NotFound("Room does not exist.");

        if (!room.IsActive)
            return Conflict("Cannot make reservation for inactive room.");

        var isOverlapping = Data.Reservations.Any(r =>
            r.RoomId == newReservation.RoomId &&
            r.Date == newReservation.Date &&
            !r.Status.Equals("cancelled", StringComparison.OrdinalIgnoreCase) &&
            !newReservation.Status.Equals("cancelled", StringComparison.OrdinalIgnoreCase) &&
            newReservation.StartTime < r.EndTime &&
            newReservation.EndTime > r.StartTime);

        if (isOverlapping)
            return Conflict("Reservation overlaps another reservation for this room.");

        newReservation.Id = Data.Reservations.Any() ? Data.Reservations.Max(r => r.Id) + 1 : 1;
        Data.Reservations.Add(newReservation);

        return CreatedAtAction(nameof(GetReservation), new { id = newReservation.Id }, newReservation);
    }

    [HttpPut("{id:int}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation updatedReservation)
    {
        var existingReservation = Data.Reservations.FirstOrDefault(r => r.Id == id);

        if (existingReservation == null)
            return NotFound();

        var room = Data.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);

        if (room == null)
            return NotFound("Room does not exist.");

        if (!room.IsActive)
            return Conflict("Cannot assign reservation to inactive room.");

        var isOverlapping = Data.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updatedReservation.RoomId &&
            r.Date == updatedReservation.Date &&
            !r.Status.Equals("cancelled", StringComparison.OrdinalIgnoreCase) &&
            !updatedReservation.Status.Equals("cancelled", StringComparison.OrdinalIgnoreCase) &&
            updatedReservation.StartTime < r.EndTime &&
            updatedReservation.EndTime > r.StartTime);

        if (isOverlapping)
            return Conflict("Updated reservation overlaps another reservation for this room.");

        existingReservation.RoomId = updatedReservation.RoomId;
        existingReservation.OrganizerName = updatedReservation.OrganizerName;
        existingReservation.Topic = updatedReservation.Topic;
        existingReservation.Date = updatedReservation.Date;
        existingReservation.StartTime = updatedReservation.StartTime;
        existingReservation.EndTime = updatedReservation.EndTime;
        existingReservation.Status = updatedReservation.Status;

        return Ok(existingReservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = Data.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
            return NotFound();

        Data.Reservations.Remove(reservation);

        return NoContent();
    }
}