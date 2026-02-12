using WebApplication1.Models;

namespace WebApplication1.Reqvest;

public class AddPayment
{
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaidAt { get; set; }

}
