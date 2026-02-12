using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Reqvest;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AmenityController : ControllerBase
{
    private readonly Baza _db;
    public AmenityController(Baza db) => _db = db;

    [HttpGet]
    public IActionResult GetAll() => Ok(_db.Amenities.ToList());

    [HttpPost]
    public IActionResult Create(AddAmenity req)
    {
        var amenity = new Amenity { Name = req.Name };
        _db.Amenities.Add(amenity);
        _db.SaveChanges();
        return Ok(amenity);
    }
}
