using System.Text.Json.Serialization;
using WebApplication1.Models;

public class Room
{
    public int Id { get; set; }
    public int HotelId { get; set; }
    public string RoomNumber { get; set; }
    public RoomType Type { get; set; }
    public decimal PricePerNight { get; set; }
    public int Capacity { get; set; }
    public bool IsAvailable { get; set; }

    [JsonIgnore]
    public Hotel Hotel { get; set; }
}
