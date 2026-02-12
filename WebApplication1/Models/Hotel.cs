using System.Text.Json.Serialization;
using WebApplication1.Models;

public class Hotel
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
    public string Address { get; set; }
    public int Stars { get; set; }
    public string HotelImg { get; set; }

    [JsonIgnore]
    public ICollection<Room> Rooms { get; set; }
}