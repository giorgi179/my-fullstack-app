using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Identity.Client;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Reqvest;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoomsController : ControllerBase
{
    private readonly Baza _db;
    public RoomsController(Baza db) => _db = db;


    [HttpGet("get-all-rooms")]
    public ActionResult GetAllRooms()
    {
        var getAllRooms = _db.Rooms.ToList();
        return Ok(getAllRooms);
    }
    [HttpGet("get-room-{id}")]
    public ActionResult GetRoomId(int id)
    {
        var getRoomsId = _db.Rooms.FirstOrDefault(r => r.Id == id);
        return Ok(getRoomsId);
    }
    [HttpPost("hotel/{hotelId}")]
    public async Task<ActionResult<Room>> AddRoom(int hotelId, AddRoom request)
    {
        var room = new Room
        {
            HotelId = hotelId,
            RoomNumber = request.RoomNumber,
            Type = request.Type,
            PricePerNight = request.PricePerNight,
            Capacity = request.Capacity,
            IsAvailable = request.IsAvailable
        };
        _db.Rooms.Add(room);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetRoomId), new { id = room.Id }, room);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateRoom(int id, AddRoom request)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room == null) return NotFound();

        room.RoomNumber = request.RoomNumber;
        room.Type = request.Type;
        room.PricePerNight = request.PricePerNight;
        room.Capacity = request.Capacity;
        room.IsAvailable = request.IsAvailable;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteRoom(int id)
    {
        var room = await _db.Rooms.FindAsync(id);
        if (room == null) return NotFound();

        _db.Rooms.Remove(room);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
