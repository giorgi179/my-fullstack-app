using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Reqvest;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BookingController : ControllerBase
{
    private readonly Baza _db;
    public BookingController(Baza db) => _db = db;

    [HttpGet]
    public async Task<IActionResult> GetAll()
        => Ok(await _db.Bookings.Include(b => b.Room).Include(b => b.User).ToListAsync());

    [HttpPost("{roomId}/{userId}")]
    public async Task<IActionResult> Create(int roomId, int userId, AddBooking req)
    {
        var booking = new Booking
        {
            RoomId = roomId,
            UserId = userId,
            CheckIn = req.CheckIn,
            CheckOut = req.CheckOut,
            TotalPrice = req.TotalPrice,
            Status = req.Status
        };

        _db.Bookings.Add(booking);
        await _db.SaveChangesAsync();
        return Ok(booking);
    }
}
