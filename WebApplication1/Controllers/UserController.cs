using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.Data;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Data;
using WebApplication1.Models;
using WebApplication1.Reqvest;
using Microsoft.EntityFrameworkCore;
using ConsoleApp1;

namespace WebApplication1.Controllers;

[Route("api/[controller]")]
[ApiController]
public class UserController : ControllerBase
{
    private readonly Baza _db;
    public UserController(Baza db) => _db = db;


    [HttpPost("add-user")]
    public ActionResult AddUser(AddUser user)
    {

        var existingUser = _db.Users.FirstOrDefault(u => u.Email == user.Email);
        if (existingUser != null)
        {
            if (existingUser.IsVerified)
                return BadRequest("User with this email already exists and is verified.");

            Random random = new Random();
            existingUser.VerificationCode = random.Next(100000, 999999).ToString();
            EmailSender emailSender = new EmailSender();
            emailSender.SendEmail(existingUser.Email, "Verification Code", $"Your verification code is: {existingUser.VerificationCode}");
            _db.SaveChanges();
            return Ok(new { message = "Verification code resent. Check your email.", userId = existingUser.Id });
        }

        string hashedPassword = BCrypt.Net.BCrypt.HashPassword(user.Password);
        Random rnd = new Random();

        User newUser = new User()
        {
            Email = user.Email,
            Password = hashedPassword,
            FullName = user.FullName,
            Phone = user.Phone,
            VerificationCode = rnd.Next(100000, 999999).ToString(),
            IsVerified = false
        };

        _db.Users.Add(newUser);
        _db.SaveChanges();

        EmailSender emailSenderNew = new EmailSender();
        emailSenderNew.SendEmail(newUser.Email, "Verification Code", $"Your verification code is: {newUser.VerificationCode}");

        return Ok(new { message = "User registered. Check email for verification.", userId = newUser.Id });
    }

    [HttpPost("verify-user")]
    public ActionResult VerifyUser(int id, string code)
    {
        var verrify = _db.Users.FirstOrDefault(v => v.Id == id);
        if (verrify == null)
        {
            return Ok(new { message = "You entered incorrect information." });
        }
        else
        {
            if (verrify.VerificationCode == code)
            {
                verrify.IsVerified = true;
                _db.SaveChanges();
                return Ok(new { message = "User Verified Successfully" });
            }
            else
            {
                return Ok(new { message = "Invalid VerifiCation code" });
            }
        }
    }

    [HttpPost("login")]
    public ActionResult Login([FromBody] LoginRequest loginRequest)
    {

        var user = _db.Users.FirstOrDefault(u => u.Email == loginRequest.Email);
        if (user == null)
            return NotFound("User not found");

        if (!user.IsVerified)
            return BadRequest("User not verified yet");

        bool validPassword = BCrypt.Net.BCrypt.Verify(loginRequest.Password, user.Password);
        if (!validPassword)
            return BadRequest("Invalid password");

        return Ok(new { message = "Login successful", userId = user.Id });
    }

    [HttpGet("get-users")]
    public ActionResult GetUsers()
    {

        var users = _db.Users.ToList();
        return Ok(users);
    }
    [HttpDelete("delete-user")]
    public ActionResult DeleteUser(int id)
    {

        var delereUser = _db.Users.FirstOrDefault(u => u.Id == id);
        if (delereUser == null)
        {
            return NotFound("User not found");
        }
        else
        {
            _db.Users.Remove(delereUser);
            _db.SaveChanges();
            return Ok("User deleted successfully");
        }
    }
    [HttpPut("update-user")]
    public ActionResult UpdateUser(int id, AddUser updatedUser)
    {

        User user = _db.Users.FirstOrDefault(u => u.Id == id);
        if (user == null)
        {
            return NotFound("User not found");
        }
        else
        {
            EmailSender emailSender = new EmailSender();
            Random random = new Random();
            user.Email = updatedUser.Email;
            user.Password = BCrypt.Net.BCrypt.HashPassword(updatedUser.Password);
            user.VerificationCode = random.Next(100000, 999999).ToString();
            emailSender.SendEmail(user.Email, "Verification Code", $"Your verification code is: {user.VerificationCode}");

            _db.SaveChanges();
            return Ok("User updated successfully");
        }
    }
    [HttpPut("update-verify-user")]
    public ActionResult UpdateVerifyUser(int id, string code)
    {


        var userVerify = _db.Users.FirstOrDefault(u => u.Id == id);
        if (userVerify == null)
        {
            return NotFound("User not found");
        }
        else
        {
            if (userVerify.VerificationCode == code)
            {
                userVerify.IsVerified = true;
                _db.SaveChanges();
                return Ok("User verified successfully");
            }
            else
            {
                return BadRequest("Invalid verification code");
            }
        }
    }
    [HttpPost("post-buy")]
    public IActionResult BookRoom(
        int roomId,
        string email,
        DateTime checkIn,
        DateTime checkOut)
    {
        // 🔹 User
        var user = _db.Users.FirstOrDefault(u => u.Email == email);
        if (user == null)
            return NotFound("User not found");

        // 🔹 Room
        var room = _db.Rooms
            .Include(r => r.Hotel)
            .FirstOrDefault(r => r.Id == roomId);

        if (room == null)
            return NotFound("Room not found");

        if (!room.IsAvailable)
            return BadRequest("Room is not available");

        if (checkOut <= checkIn)
            return BadRequest("Invalid dates");

        // 🔹 Calculate price
        int days = (checkOut - checkIn).Days;
        decimal totalPrice = days * room.PricePerNight;

        // 🔹 Booking
        var booking = new Booking
        {
            RoomId = room.Id,
            UserId = user.Id,
            CheckIn = checkIn,
            CheckOut = checkOut,
            TotalPrice = totalPrice,
            Status = BookingStatus.Confirmed
        };

        _db.Bookings.Add(booking);
        _db.SaveChanges();

        // 🔹 Payment
        var payment = new Payment
        {
            BookingId = booking.Id,
            Amount = totalPrice,
            Method = PaymentMethod.Card,
            PaidAt = DateTime.Now
        };

        _db.Payments.Add(payment);

        // 🔹 Update room availability
        room.IsAvailable = false;

        _db.SaveChanges();

        // 🔹 Email body
        string htmlBody = $@"
<div style='font-family: Arial; padding:20px'>
    <h2 style='color:green'>✅ Booking Confirmed</h2>
    <p>Hello <b>{user.FullName}</b>,</p>

    <p>Your hotel booking is confirmed:</p>

    <ul>
        <li><b>Hotel:</b> {room.Hotel.Name}</li>
        <li><b>Room:</b> {room.RoomNumber} ({room.Type})</li>
        <li><b>Check-in:</b> {checkIn:yyyy-MM-dd}</li>
        <li><b>Check-out:</b> {checkOut:yyyy-MM-dd}</li>
        <li><b>Total:</b> {totalPrice} GEL</li>
    </ul>

    <p>Thank you for choosing us 🏨</p>
</div>";

        EmailSender emailSender = new EmailSender();
        emailSender.SendEmail(user.Email, "Hotel Booking Confirmation", htmlBody);

        return Ok(new
        {
            message = "Booking successful",
            bookingId = booking.Id,
            totalPrice
        });
    }
    [HttpPut("change-password")]
    public ActionResult ChangePassword(string email, string axaliparoli, string dzveliparoli)
    {
        var user = _db.Users.FirstOrDefault(u => u.Email == email);
        if (user == null)
            return NotFound("User not found");

        bool dzveliParolisSemowmeba = BCrypt.Net.BCrypt.Verify(dzveliparoli, user.Password);
        if (!dzveliParolisSemowmeba)
            return BadRequest("Current password is incorrect");

        string hastedPassword = BCrypt.Net.BCrypt.HashPassword(axaliparoli);
        user.Password = hastedPassword;

        _db.SaveChanges();

        return Ok(new { message = "Password changed successfully!" });
    }
    [HttpGet("{id}")]
    public IActionResult GetUser(int id)
    {
        var user = _db.Users
            .Where(u => u.Id == id)
            .Select(u => new {
                u.Id,
                u.FullName,
                u.Email
            })
            .FirstOrDefault();

        if (user == null)
            return NotFound();

        return Ok(user);
    }

}
