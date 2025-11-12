using BarberBoss.Domain.Enums;

namespace BarberBoss.Domain.Entities;
public class Sale
{
    public long Id { get; set; }
    public string? Description { get; set; }
    public DateTime Date { get; set; }
    public PaymentType PaymentType { get; set; }
    public decimal Price { get; set; }
    public ICollection<Service> Services { get; set; } = [];
}
