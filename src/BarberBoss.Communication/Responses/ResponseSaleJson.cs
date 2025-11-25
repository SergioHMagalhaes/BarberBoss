using BarberBoss.Communication.Enums;

namespace BarberBoss.Communication.Responses;
public class ResponseSaleJson
{
    public long Id { get; set; }
    public string? Description { get; set; }
    public DateTime Date { get; set; }
    public PaymentType PaymentType { get; set; }
    public decimal Price { get; set; }
    public List<ResponseShortServiceJson> Services { get; set; } = [];
}
