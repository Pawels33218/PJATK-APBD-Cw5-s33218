using Microsoft.AspNetCore.Mvc;
using WebApplication1.AppData;
using WebApplication1.Models;

namespace WebApplication1.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    public ActionResult<IEnumerable<Room>> GetAll(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        IEnumerable<Room> rooms = Data.Rooms;

        if (minCapacity.HasValue)
        {
            rooms = rooms.Where(r => r.Capacity >= minCapacity.Value);
        }

        if (hasProjector.HasValue)
        {
            rooms = rooms.Where(r => r.HasProjector == hasProjector.Value);
        }

        if (activeOnly == true)
        {
            rooms = rooms.Where(r => r.IsActive);
        }

        return Ok(rooms);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Room> GetById(int id)
    {
        var room = Data.Rooms.FirstOrDefault(r => r.Id == id);

        if (room == null)
        {
            return NotFound(new { message = $"Nie znaleziono sali o id = {id}" });
        }

        return Ok(room);
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<IEnumerable<Room>> GetByBuilding(string buildingCode)
    {
        var rooms = Data.Rooms
            .Where(r => r.BuildingCode.Equals(buildingCode, StringComparison.OrdinalIgnoreCase))
            .ToList();

        return Ok(rooms);
    }

    [HttpPost]
    public ActionResult<Room> Create([FromBody] Room room)
    {
        room.Id = Data.Rooms.Any() ? Data.Rooms.Max(r => r.Id) + 1 : 1;

        Data.Rooms.Add(room);

        return CreatedAtAction(nameof(GetById), new { id = room.Id }, room);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Room> Update(int id, [FromBody] Room updatedRoom)
    {
        var existingRoom = Data.Rooms.FirstOrDefault(r => r.Id == id);

        if (existingRoom == null)
        {
            return NotFound(new { message = $"Nie znaleziono sali o id = {id}" });
        }

        existingRoom.Name = updatedRoom.Name;
        existingRoom.BuildingCode = updatedRoom.BuildingCode;
        existingRoom.Floor = updatedRoom.Floor;
        existingRoom.Capacity = updatedRoom.Capacity;
        existingRoom.HasProjector = updatedRoom.HasProjector;
        existingRoom.IsActive = updatedRoom.IsActive;

        return Ok(existingRoom);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var room = Data.Rooms.FirstOrDefault(r => r.Id == id);

        if (room == null)
        {
            return NotFound(new { message = $"Nie znaleziono sali o id = {id}" });
        }

        var hasReservations = Data.Reservations.Any(r => r.RoomId == id);

        if (hasReservations)
        {
            return Conflict(new
            {
                message = "Nie można usunąć sali, ponieważ ma powiązane rezerwacje."
            });
        }

        Data.Rooms.Remove(room);

        return NoContent();
    }
}