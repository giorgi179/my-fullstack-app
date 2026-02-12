using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Reqvest;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class PaymentController : ControllerBase
{
    private readonly Baza _db;
    public PaymentController(Baza db) => _db = db;

    [HttpPost("{bookingId}")]
    public IActionResult Pay(int bookingId, AddPayment req)
    {
        var payment = new Payment
        {
            BookingId = bookingId,
            Amount = req.Amount,
            Method = req.Method,
            PaidAt = req.PaidAt
        };

        _db.Payments.Add(payment);
        _db.SaveChanges();
        return Ok(payment);
    }
}
