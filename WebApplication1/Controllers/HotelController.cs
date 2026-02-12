using Azure.Core;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Diagnostics.Contracts;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Reqvest;


namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelController : ControllerBase
{
    private readonly Baza _db;
    public HotelController(Baza db) => _db = db;

    [HttpPost("add-hotel")]
    public ActionResult AddHotel(AddHotel request)
    {
        Hotel hotel = new Hotel
        {
            Name = request.Name,
            City = request.City,
            Address = request.Address,
            Stars = request.Stars,
            HotelImg = request.HotelImg
        };
        _db.Hotels.Add(hotel);
        _db.SaveChanges();
        return Ok(hotel);
    }

    [HttpGet("get-hotel")]
    public ActionResult GetHotel()
    {
        var getHotel = _db.Hotels.ToList();
        return Ok(getHotel);
    }

    [HttpGet("get-hotel-{id}")]
    public ActionResult GetHotelById(int id)
    {
        var hotel = _db.Hotels
            .Include(h => h.Rooms)
            .FirstOrDefault(h => h.Id == id);

        if (hotel == null)
            return NotFound();

        return Ok(hotel);
    }
    [HttpDelete("put-hotel")]
    public async Task<ActionResult> DeleteHotels(int id)
    {
        var delete = _db.Hotels.FirstOrDefault(d => d.Id == id);
        _db.Hotels.Remove(delete);
        _db.SaveChanges();
        return Ok(delete);
    }
    [HttpPut("update-hotel")]
    public async Task<ActionResult> UpdateHotel(int id, AddHotel hotel)
    {
        var updateHotel = await _db.Hotels.FindAsync(id);

        if(updateHotel == null)
            return NotFound("Hotel not found");

        updateHotel.Name = hotel.Name;
        updateHotel.Stars = hotel.Stars;
        updateHotel.City = hotel.City;
        updateHotel.Address = hotel.Address;
        updateHotel.HotelImg = hotel.HotelImg;

        await _db.SaveChangesAsync();
        return Ok(hotel);
    }
    [HttpGet("hotel-filter")]
    public ActionResult HotelFilter(
        int? id,
        string? name,
        string? city,
        string? address,
        int? stars)
    {
        var query = _db.Hotels.AsQueryable();

        if (id != null)
            query = query.Where(h => h.Id == id);

        if (!string.IsNullOrWhiteSpace(name))
            query = query.Where(h => h.Name.Contains(name));

        if (!string.IsNullOrWhiteSpace(city))
            query = query.Where(h => h.City.Contains(city));

        if (!string.IsNullOrWhiteSpace(address))
            query = query.Where(h => h.Address.Contains(address));

        if (stars != null)
            query = query.Where(h => h.Stars == stars);

        var result = query.ToList();

        return Ok(result);
    }

}
