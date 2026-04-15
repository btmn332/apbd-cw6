using System.Runtime.InteropServices.JavaScript;
using cw6.Models;
using Microsoft.AspNetCore.Mvc;

namespace cw6.Controllers;

[ApiController]
[Route("api/reservations")]

public class ReservationController : ControllerBase
{
    
    [HttpGet]
    public ActionResult<List<Reservation>> Get(
        [FromQuery] string? date,
        [FromQuery] string? status,
        [FromQuery] int? roomId
        )
    {
        var result = Reservations.AsQueryable();
        
        if (date != null)
        {
            result = result.Where(r => r.Date == date);
        }
        
        if (status != null)
        {
            result = result.Where(r => r.Status.ToString().ToLower() == status.ToLower());
        }
        
        if (roomId.HasValue)
        {
            result = result.Where(r => r.RoomId == roomId.Value);
        }
        
        return Ok(result.ToList());
    }
    
    [HttpGet("{id:int}")]
    public ActionResult<Reservation> GetById(int id)
    {
        return Ok(Reservations.FirstOrDefault(r => r.Id == id));
    }
    
    
    [HttpPost]
    public IActionResult CreateReservation([FromBody] Reservation newReservation)
    {
        
        newReservation.Id = Reservations.Any() ? Reservations.Max(r => r.Id) + 1 : 1;
        bool exists = false;
        foreach (var room in RoomsController.Rooms)
        {
            if (newReservation.RoomId == room.Id)
            {
                exists = true;
                break;
            }
        }
        
        
        if (!exists){
            return BadRequest("Nie wolno dodać rezerwacji dla sali, która nie istnieje.");
        }
        
        bool isActive = RoomsController.Rooms.Find(r => r.Id == newReservation.RoomId).IsActive;
        if (!isActive)
        {
            return BadRequest("Nie wolno dodać rezerwacji dla sali oznaczonej jako nieaktywna.");
        }
        
        
        Reservations.Add(newReservation);
        return CreatedAtAction(nameof(GetById), new { id = newReservation.Id }, newReservation);

    }

    [HttpPut("{id}")]
    public IActionResult UpdateReservation(int id, [FromBody] Reservation updatedReservation)
    {
        var existingReservation = Reservations.FirstOrDefault(r => r.Id == id);

        if (existingReservation == null)
        {
            return NotFound($"Nie znaleziono rezerwacji o id {id}");
        }

        existingReservation.RoomId = updatedReservation.RoomId;
        existingReservation.OrganizerName = updatedReservation.OrganizerName;
        existingReservation.Topic = updatedReservation.Topic;
        existingReservation.Date = updatedReservation.Date;
        existingReservation.StartTime = updatedReservation.StartTime;
        existingReservation.EndTime = updatedReservation.EndTime;
        existingReservation.Status = updatedReservation.Status;

        
        return NoContent(); 
    }
    
    [HttpDelete("{id}")]
    public IActionResult DeleteReservation(int id)
    {
        var existingReservation = Reservations.Find(r => r.Id == id);
        if (existingReservation != null)
        {
            Reservations.Remove(existingReservation);
        }
        return Ok();
    }
    
    public static List<Reservation> Reservations = new List<Reservation>
    {
        new Reservation 
        { 
            Id = 1, RoomId = 1, OrganizerName = "Jan Kowalski", Topic = "Sprint Planning", 
            Date = "2026-04-12", StartTime = "09:00", EndTime = "10:30", Status = "Confirmed" 
        },
        new Reservation 
        { 
            Id = 2, RoomId = 3, OrganizerName = "Anna Nowak", Topic = "Konferencja Kwartalna", 
            Date = "2026-04-15", StartTime = "10:00", EndTime = "14:00", Status = "Planned" 
        },
        new Reservation 
        { 
            Id = 3, RoomId = 2, OrganizerName = "Marek Zegar", Topic = "1-on-1 Feedback", 
            Date = "2026-04-13", StartTime = "11:00", EndTime = "11:30", Status = "Cancelled" 
        },
        new Reservation 
        { 
            Id = 4, RoomId = 5, OrganizerName = "Ewa Pączek", Topic = "Warsztaty Design Thinking", 
            Date = "2026-04-20", StartTime = "12:00", EndTime = "16:00", Status = "Confirmed" 
        },
        new Reservation 
        { 
            Id = 5, RoomId = 1, OrganizerName = "Piotr Wiśniewski", Topic = "Rekrutacja - Wywiad", 
            Date = "2026-04-12", StartTime = "13:00", EndTime = "14:00", Status = "Planned" 
        }
    };
}