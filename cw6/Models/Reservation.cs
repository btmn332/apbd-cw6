namespace cw6.Models;

public class Reservation
{
    public int Id { get; set; }
    public string RoomId { get; set; }
    public string OrganizerName { get; set; }
    public string Topic { get; set; }
    public string Date { get; set; }
    public string StartTime { get; set; }
    public string EndTime { get; set; }
    public ReservationStatus Status { get; set; }
    
    public enum ReservationStatus
    {
        Planned,
        Confirmed,
        Cancelled
    }
    
    
}