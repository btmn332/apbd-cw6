using cw6.Models;
using Microsoft.AspNetCore.Mvc;

namespace cw6.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RoomsController : ControllerBase
{
    
    [HttpGet]
    public ActionResult<List<Room>> Get(
        [FromQuery] int? minCapacity,
        [FromQuery] bool? hasProjector,
        [FromQuery] bool? activeOnly)
    {
        var result = Rooms.AsQueryable();
        
        if (minCapacity.HasValue)
        {
            result = result.Where(r => r.Capacity >= minCapacity.Value);
        }

        if (hasProjector.HasValue)
        {
            result = result.Where(r => r.HasProjector == hasProjector.Value);
        }

        if (activeOnly.HasValue && activeOnly.Value)
        {
            result = result.Where(r => r.IsActive);
        }
        
        return Ok(result.ToList());
    }
    
    [HttpGet("{id:int}")]
    public ActionResult<Room> GetById(int id)
    {
        return Ok(Rooms.FirstOrDefault(r => r.Id == id));
    }

    [HttpGet("building/{buildingCode}")]
    public ActionResult<List<Room>> GetByBuildingCode(string buildingCode)
    {
        List<Room> r = new List<Room>();
        foreach (var room in Rooms)
        {
            if (room.BuildingCode == buildingCode)
            {
                r.Add(room);
            }
        }
        return Ok(r);
    }

    [HttpPost]
    public IActionResult CreateRoom([FromBody] Room newRoom)
    {
        
        newRoom.Id = Rooms.Any() ? Rooms.Max(r => r.Id) + 1 : 1;

        Rooms.Add(newRoom);
        
        return CreatedAtAction(nameof(GetById), new { id = newRoom.Id }, newRoom);
    }
    
    [HttpPut("{id}")]
    public IActionResult UpdateRoom(int id, [FromBody] Room updatedRoom)
    {
        var existingRoom = Rooms.FirstOrDefault(r => r.Id == id);

        if (existingRoom == null)
        {
            return NotFound($"Nie znaleziono pokoju o Id {id}");
        }
        
        existingRoom.Name = updatedRoom.Name;
        existingRoom.BuildingCode = updatedRoom.BuildingCode;
        existingRoom.Floor = updatedRoom.Floor;
        existingRoom.Capacity = updatedRoom.Capacity;
        existingRoom.HasProjector = updatedRoom.HasProjector;
        existingRoom.IsActive = updatedRoom.IsActive;

        
        return NoContent(); 
    }
    
    
    static List<Room> Rooms = new List<Room>
    {
        new Room { Id = 1, Name = "Sala Błękitna", BuildingCode = "HQ-01", Floor = 1, Capacity = 12, HasProjector = true, IsActive = true },
        new Room { Id = 2, Name = "Gabinet Ciszy", BuildingCode = "HQ-01", Floor = 2, Capacity = 2, HasProjector = false, IsActive = true },
        new Room { Id = 3, Name = "Audytorium Wielkie", BuildingCode = "EXT-A", Floor = 0, Capacity = 150, HasProjector = true, IsActive = true },
        new Room { Id = 4, Name = "Laboratorium Innowacji", BuildingCode = "LAB-05", Floor = -1, Capacity = 15, HasProjector = true, IsActive = false },
        new Room { Id = 5, Name = "Meeting Room 10", BuildingCode = "HQ-01", Floor = 3, Capacity = 8, HasProjector = true, IsActive = true }
    };
}