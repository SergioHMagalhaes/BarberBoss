using BarberBoss.Communication.Enums;

namespace BarberBoss.Communication.Requests;
public class RequestSaleJson
{
    public string? Description { get; set; }
    public DateTime Date { get; set; }
    public List<long> ServicesIds { get; set; } = [];
    public PaymentType PaymentType { get; set; }
}
