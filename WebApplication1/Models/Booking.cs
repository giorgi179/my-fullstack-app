namespace WebApplication1.Models;

public class Booking
{
    public int Id { get; set; }

    public int RoomId { get; set; }
    public int UserId { get; set; }

    public DateTime CheckIn { get; set; }
    public DateTime CheckOut { get; set; }

    public decimal TotalPrice { get; set; }
    public BookingStatus Status { get; set; }

    public Room Room { get; set; }
    public User User { get; set; }
}
