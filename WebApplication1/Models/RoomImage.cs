namespace WebApplication1.Models;

public class RoomImage
{
    public int Id { get; set; }
    public int RoomId { get; set; }
    public string ImageUrl { get; set; }

    public Room Room { get; set; }
}
