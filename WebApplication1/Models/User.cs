namespace WebApplication1.Models;

public class User
{
    public int Id { get; set; }
    public string FullName { get; set; }
    public string Phone { get; set; }
    public string Email { get; set; }
    public string Password { get; set; }
    public string? UserImgs { get; set; }

    public bool IsVerified { get; set; } = false;
    public string VerificationCode { get; set; }



    public ICollection<Booking> Bookings { get; set; }
}
