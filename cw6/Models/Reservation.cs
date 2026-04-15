using System.ComponentModel.DataAnnotations;

namespace cw6.Models;

public class Reservation
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    
    [Required]
    public string OrganizerName { get; set; }
    public string Topic { get; set; }
    
    [Required]
    public string Date { get; set; }
    public string StartTime { get; set; }
    public string EndTime { get; set; }
    public string Status { get; set; }
    
    
}