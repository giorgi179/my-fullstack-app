using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Reqvest;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ReviewController : ControllerBase
{
    private readonly Baza _db;
    public ReviewController(Baza db) => _db = db;

    [HttpPost("{hotelId}/{userId}")]
    public IActionResult AddReview(int hotelId, int userId, AddReview req)
    {
        var review = new Review
        {
            HotelId = hotelId,
            UserId = userId,
            Rating = req.Rating,
            Comment = req.Comment
        };

        _db.Reviews.Add(review);
        _db.SaveChanges();
        return Ok(review);
    }
    [HttpGet("{hotelId}")]
    public IActionResult GetReviews(int hotelId)
    {
        var reviews = _db.Reviews
            .Include(r => r.User)
            .Where(r => r.HotelId == hotelId)
            .ToList();

        return Ok(reviews);
    }

}
