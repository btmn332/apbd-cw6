using cw6.Models;
using Microsoft.AspNetCore.Mvc;

namespace cw6.Controllers;

[ApiController]
[Route("[controller]")]

public class ReservationController : ControllerBase
{
    
    
    
    static List<Reservation> Reservations = new List<Reservation>
    {
        new Reservation 
        { 
            Id = 1, RoomId = "1", OrganizerName = "Jan Kowalski", Topic = "Sprint Planning", 
            Date = "2026-04-12", StartTime = "09:00", EndTime = "10:30", Status = Reservation.ReservationStatus.Confirmed 
        },
        new Reservation 
        { 
            Id = 2, RoomId = "3", OrganizerName = "Anna Nowak", Topic = "Konferencja Kwartalna", 
            Date = "2026-04-15", StartTime = "10:00", EndTime = "14:00", Status = Reservation.ReservationStatus.Planned 
        },
        new Reservation 
        { 
            Id = 3, RoomId = "2", OrganizerName = "Marek Zegar", Topic = "1-on-1 Feedback", 
            Date = "2026-04-13", StartTime = "11:00", EndTime = "11:30", Status = Reservation.ReservationStatus.Cancelled 
        },
        new Reservation 
        { 
            Id = 4, RoomId = "5", OrganizerName = "Ewa Pączek", Topic = "Warsztaty Design Thinking", 
            Date = "2026-04-20", StartTime = "12:00", EndTime = "16:00", Status = Reservation.ReservationStatus.Confirmed 
        },
        new Reservation 
        { 
            Id = 5, RoomId = "1", OrganizerName = "Piotr Wiśniewski", Topic = "Rekrutacja - Wywiad", 
            Date = "2026-04-12", StartTime = "13:00", EndTime = "14:00", Status = Reservation.ReservationStatus.Planned 
        }
    };
}