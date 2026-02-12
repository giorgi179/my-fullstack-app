namespace WebApplication1.Models;



public class Review
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public int UserId { get; set; }

    public int Rating { get; set; }
    public string Comment { get; set; }

    public Hotel Hotel { get; set; }
    public User User { get; set; }
}


