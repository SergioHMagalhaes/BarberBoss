namespace BarberBoss.Communication.Responses;
public class ResponseShortSaleJson
{
    public long Id { get; set; }
    public List<string> ServiceName { get; set; } = [];
    public decimal Price { get; set; }
}
