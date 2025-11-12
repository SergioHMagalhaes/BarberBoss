namespace BarberBoss.Domain.Entities;
public class Service
{
    public long Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public ICollection<Sale> Sales { get; set; } = [];
}
