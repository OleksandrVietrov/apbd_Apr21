using Apr_21_2.Models;
using Microsoft.AspNetCore.Mvc;

namespace Apr_21_2.Controllers;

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
        IEnumerable<Reservation> reservations = DataStore.Reservations;

        if (date.HasValue)
        {
            reservations = reservations.Where(reservation => reservation.Date == date.Value);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            reservations = reservations.Where(reservation =>
                string.Equals(reservation.Status, status, StringComparison.OrdinalIgnoreCase));
        }

        if (roomId.HasValue)
        {
            reservations = reservations.Where(reservation => reservation.RoomId == roomId.Value);
        }

        return Ok(reservations);
    }

    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);

        return reservation is null ? NotFound() : Ok(reservation);
    }

    [HttpPost]



    //--------------------------------------------------




    public ActionResult<Reservation> Create(Reservation reservation)
    {
        var roomValidationResult = ValidateRoomForReservation(reservation.RoomId);
        if (roomValidationResult is not null)
        {
            return roomValidationResult;
        }

        if (HasOverlappingReservation(reservation))
        {
            return Conflict(new { message = "this room is already reserved for the selected time" });
        }

        reservation.Id = DataStore.NextReservationId;
        reservation.OrganizerName = reservation.OrganizerName.Trim();
        reservation.Topic = reservation.Topic.Trim();
        reservation.Status = reservation.Status.Trim().ToLowerInvariant();

        DataStore.Reservations.Add(reservation);

        return CreatedAtAction(nameof(GetById), new { id = reservation.Id }, reservation);
    }

    [HttpPut("{id:int}")]
    public ActionResult<Reservation> Update(int id, Reservation updatedReservation)
    {
        var existingReservation = DataStore.Reservations.FirstOrDefault(reservation => reservation.Id == id);
        if (existingReservation is null)
        {
            return NotFound();
        }

        var roomValidationResult = ValidateRoomForReservation(updatedReservation.RoomId);
        if (roomValidationResult is not null)
        {
            return roomValidationResult;
        }

        updatedReservation.Id = id;
        if (HasOverlappingReservation(updatedReservation, id))
        {
            return Conflict(new { message = "this room is already reserved for the selected time" });
        }

        existingReservation.RoomId = updatedReservation.RoomId;
        existingReservation.OrganizerName = updatedReservation.OrganizerName.Trim();
        existingReservation.Topic = updatedReservation.Topic.Trim();
        existingReservation.Date = updatedReservation.Date;
        existingReservation.StartTime = updatedReservation.StartTime;
        existingReservation.EndTime = updatedReservation.EndTime;
        existingReservation.Status = updatedReservation.Status.Trim().ToLowerInvariant();

        return Ok(existingReservation);
    }

    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var reservation = DataStore.Reservations.FirstOrDefault(r => r.Id == id);

        if (reservation is null)
        {
            return NotFound();
        }

        DataStore.Reservations.Remove(reservation);
        return NoContent();
    }

    private ActionResult? ValidateRoomForReservation(int roomId)
    {
        var room = DataStore.Rooms.FirstOrDefault(r => r.Id == roomId);

        if (room is null)
        {
            return BadRequest(new { message = "selected room does not exist" });
        }

        if (!room.IsActive)
        {
            return BadRequest(new { message = "Reservations can only be created for active rooms" });
        }

        return null;
    }

    private static bool HasOverlappingReservation(Reservation reservation, int? ignoredReservationId = null)
    {
        return DataStore.Reservations.Any(existingReservation =>
            existingReservation.Id != ignoredReservationId &&
            existingReservation.RoomId == reservation.RoomId &&
            existingReservation.Date == reservation.Date &&
            !string.Equals(existingReservation.Status, "cancelled", StringComparison.OrdinalIgnoreCase) &&
            reservation.StartTime < existingReservation.EndTime &&
            reservation.EndTime > existingReservation.StartTime);
    }
}
