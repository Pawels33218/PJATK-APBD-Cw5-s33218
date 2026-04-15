using Microsoft.AspNetCore.Mvc;
using WebApplication1.AppData;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Reservation>> GetAll(
        [FromQuery] DateOnly? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId)
    {
        IEnumerable<Reservation> reservations = Data.Reservations;

        if (date.HasValue)
        {
            reservations = reservations.Where(r => r.Date == date.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            reservations = reservations.Where(r =>
                r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));
        }

        if (roomId.HasValue)
        {
            reservations = reservations.Where(r => r.RoomId == roomId.Value);
        }

        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = Data.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
        {
            return NotFound(new { message = $"Nie znaleziono rezerwacji o id = {id}" });
        }

        return Ok(reservation);
    }

    [HttpPost]
    public ActionResult<Reservation> Create([FromBody] Reservation reservation)
    {
        var room = Data.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);

        if (room == null)
        {
            return NotFound(new { message = $"Sala o id = {reservation.RoomId} nie istnieje." });
        }

        if (!room.IsActive)
        {
            return Conflict(new { message = "Nie można dodać rezerwacji do nieaktywnej sali." });
        }

        if (HasConflict(reservation))
        {
            return Conflict(new
            {
                message = "Rezerwacja koliduje czasowo z inną rezerwacją tej samej sali."
            });
        }

        reservation.Id = Data.Reservations.Any() ? Data.Reservations.Max(r => r.Id) + 1 : 1;

        Data.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Reservation> Update(int id, [FromBody] Reservation updatedReservation)
    {
        var existingReservation = Data.Reservations.FirstOrDefault(r => r.Id == id);

        if (existingReservation == null)
        {
            return NotFound(new { message = $"Nie znaleziono rezerwacji o id = {id}" });
        }

        var room = Data.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);

        if (room == null)
        {
            return NotFound(new { message = $"Sala o id = {updatedReservation.RoomId} nie istnieje." });
        }

        if (!room.IsActive)
        {
            return Conflict(new { message = "Nie można przypisać rezerwacji do nieaktywnej sali." });
        }

        if (HasConflict(updatedReservation, id))
        {
            return Conflict(new
            {
                message = "Zmieniona rezerwacja koliduje czasowo z inną rezerwacją tej samej sali."
            });
        }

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
    public IActionResult Delete(int id)
    {
        var reservation = Data.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation == null)
        {
            return NotFound(new { message = $"Nie znaleziono rezerwacji o id = {id}" });
        }

        Data.Reservations.Remove(reservation);

        return NoContent();
    }

    private static bool HasConflict(Reservation newReservation, int? currentReservationId = null)
    {
        if (newReservation.Status.Equals("cancelled", StringComparison.OrdinalIgnoreCase))
        {
            return false;
        }

        return Data.Reservations.Any(existing =>
            existing.Id != currentReservationId &&
            existing.RoomId == newReservation.RoomId &&
            existing.Date == newReservation.Date &&
            !existing.Status.Equals("cancelled", StringComparison.OrdinalIgnoreCase) &&
            newReservation.StartTime < existing.EndTime &&
            newReservation.EndTime > existing.StartTime
        );
    }
}