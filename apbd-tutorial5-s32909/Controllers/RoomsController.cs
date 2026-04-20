using apbd_tutorial5_s32909.Models;
using apbd_tutorial5_s32909.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace apbd_tutorial5_s32909.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    [HttpGet]
    [Route("{id:int}")]
    public IActionResult GetRoom(int id)
    {
        Room? r = Repository.Rooms.FirstOrDefault(r => r.Id == id);
        if (r == null)
            return NotFound();
        
        string output = $"{r.Id}\t{r.Name}\t{r.BuildingCode}\t{r.Floor}\t{r.Capacity}\t{r.HasProjector}\t{r.IsActive}";
        return Ok(output);
    }

    [HttpGet]
    public IActionResult GetRooms([FromQuery] int? minCapacity, [FromQuery] bool? hasProjector, [FromQuery] bool? activeOnly)
    {
        var query = Repository.Rooms.AsQueryable();

        if (minCapacity.HasValue)
            query = query.Where(r => r.Capacity >= minCapacity.Value);

        if (hasProjector.HasValue)
            query = query.Where(r => r.HasProjector == hasProjector.Value);

        if (activeOnly.HasValue && activeOnly.Value)
            query = query.Where(r => r.IsActive);

        return Ok(query.ToList());
    }

    [HttpGet]
    [Route("building/{buildingCode:int}")]
    public IActionResult GetRoomsFromBuildings(int buildingCode)
    {
        string output = string.Join("\n", Repository.Rooms.
            Where(r => r.BuildingCode == buildingCode).
            Select(r => 
            $"{r.Id}\t{r.Name}\t{r.BuildingCode}\t{r.Floor}\t{r.Capacity}\t{r.HasProjector}\t{r.IsActive}").ToList());
        return Ok(output);
    }

    [HttpPost]
    public IActionResult CreateRoom([FromBody] Room room)
    {
        room.Id = Repository.Rooms.Any() ? Repository.Rooms.Max(r => r.Id) + 1 : 1;
        Repository.Rooms.Add(room);
        return CreatedAtAction(nameof(GetRoom), new { id = room.Id }, room);
    }
    
    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, [FromBody] Room updatedRoom)
    {
        var existingRoom = Repository.Rooms.FirstOrDefault(r => r.Id == id);
        if (existingRoom == null)
            return NotFound();

        existingRoom.Name = updatedRoom.Name;
        existingRoom.BuildingCode = updatedRoom.BuildingCode;
        existingRoom.Floor = updatedRoom.Floor;
        existingRoom.Capacity = updatedRoom.Capacity;
        existingRoom.HasProjector = updatedRoom.HasProjector;
        existingRoom.IsActive = updatedRoom.IsActive;

        return Ok(existingRoom);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteRoom(int id)
    {
        var room = Repository.Rooms.FirstOrDefault(r => r.Id == id);
        if (room == null)
            return NotFound();

        bool hasReservations = Repository.Reservations.Any(r => r.RoomId == id);
        if (hasReservations)
            return Conflict();

        Repository.Rooms.Remove(room);
        return NoContent();
    }
}