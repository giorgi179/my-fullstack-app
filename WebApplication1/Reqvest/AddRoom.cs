using WebApplication1.Models;

namespace WebApplication1.Reqvest;

public class AddRoom
{
    public string RoomNumber { get; set; }
    public RoomType Type { get; set; }
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
    public bool IsAvailable { get; set; }
}
