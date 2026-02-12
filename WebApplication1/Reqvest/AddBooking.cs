    using WebApplication1.Models;

    namespace WebApplication1.Reqvest;

    public class AddBooking
    {
        public DateTime CheckIn { get; set; }
        public DateTime CheckOut { get; set; }

        public decimal TotalPrice { get; set; }
        public BookingStatus Status { get; set; }
    }
