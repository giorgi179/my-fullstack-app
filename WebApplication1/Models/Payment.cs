namespace WebApplication1.Models;

public class Payment
{
    public int Id { get; set; }
    public int BookingId { get; set; }

    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaidAt { get; set; }

    public Booking Booking { get; set; }
}
