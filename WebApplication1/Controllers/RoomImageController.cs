using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Reqvest;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class RoomImageController : ControllerBase
{
    private readonly Baza _db;
    public RoomImageController(Baza db) => _db = db;

    [HttpPost("{roomId}")]
    public IActionResult AddImage(int roomId, AddRoomImage req)
    {
        var image = new RoomImage
        {
            RoomId = roomId,
            ImageUrl = req.ImageUrl
        };

        _db.RoomImages.Add(image);
        _db.SaveChanges();
        return Ok(image);
    }
    [HttpGet("{roomId}")]
    public IActionResult GetImagesByRoom(int roomId)
    {
        var images = _db.RoomImages
            .Where(i => i.RoomId == roomId)
            .ToList();

        return Ok(images);
    }
    [HttpGet("get-hotel")]
    public IActionResult GetHotels()
    {
        var hotels = _db.Hotels
            .Select(h => new {
                h.Id,
                h.Name,
                h.City,
                ImageUrl = _db.RoomImages
                            .Where(i => i.Room.HotelId == h.Id)
                            .Select(i => i.ImageUrl)
                            .FirstOrDefault()
            })
            .ToList();

        return Ok(hotels);
    }


}
