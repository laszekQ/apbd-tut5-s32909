using apbd_tutorial5_s32909.Models;
using apbd_tutorial5_s32909.Repositories;
using Microsoft.AspNetCore.Mvc;

namespace apbd_tutorial5_s32909.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReservationsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetReservations([FromQuery] DateOnly? date, [FromQuery] string? status, [FromQuery] int? roomId)
    {
        var query = Repository.Reservations.AsQueryable();

        if (date.HasValue)
            query = query.Where(r => r.Date == date.Value);

        if (!string.IsNullOrEmpty(status))
            query = query.Where(r => r.Status.Equals(status, StringComparison.OrdinalIgnoreCase));

        if (roomId.HasValue)
            query = query.Where(r => r.RoomId == roomId.Value);

        return Ok(query.ToList());
    }
    
    [HttpGet("{id}")]
    public IActionResult GetReservation(int id)
    {
        var reservation = Repository.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();
        
        return Ok(reservation);
    }
    
    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation reservation)
    {
        var room = Repository.Rooms.FirstOrDefault(r => r.Id == reservation.RoomId);
        if (room == null)
            return NotFound();

        if (!room.IsActive)
            return BadRequest();

        bool isConflict = Repository.Reservations.Any(r =>
            r.RoomId == reservation.RoomId &&
            r.Date == reservation.Date &&
            r.StartTime < reservation.EndTime &&
            r.EndTime > reservation.StartTime);

        if (isConflict)
            return Conflict();

        reservation.Id = Repository.Reservations.Any() ? Repository.Reservations.Max(r => r.Id) + 1 : 1;
        Repository.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetReservation), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation updatedReservation)
    {
        var existingReservation = Repository.Reservations.FirstOrDefault(r => r.Id == id);
        if (existingReservation == null)
            return NotFound();

        var room = Repository.Rooms.FirstOrDefault(r => r.Id == updatedReservation.RoomId);
        if (room == null)
            return NotFound();

        if (!room.IsActive)
            return BadRequest();

        bool isConflict = Repository.Reservations.Any(r =>
            r.Id != id &&
            r.RoomId == updatedReservation.RoomId &&
            r.Date == updatedReservation.Date &&
            r.StartTime < updatedReservation.EndTime &&
            r.EndTime > updatedReservation.StartTime);

        if (isConflict)
            return Conflict();

        existingReservation.RoomId = updatedReservation.RoomId;
        existingReservation.OrganizerName = updatedReservation.OrganizerName;
        existingReservation.Topic = updatedReservation.Topic;
        existingReservation.Date = updatedReservation.Date;
        existingReservation.StartTime = updatedReservation.StartTime;
        existingReservation.EndTime = updatedReservation.EndTime;
        existingReservation.Status = updatedReservation.Status;

        return Ok(existingReservation);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var reservation = Repository.Reservations.FirstOrDefault(r => r.Id == id);
        if (reservation == null)
            return NotFound();

        Repository.Reservations.Remove(reservation);
        return NoContent();
    }
}