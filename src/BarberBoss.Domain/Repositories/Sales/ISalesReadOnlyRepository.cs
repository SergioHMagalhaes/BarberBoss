using BarberBoss.Domain.Entities;

namespace BarberBoss.Domain.Repositories.Sales;
public interface ISalesReadOnlyRepository
{
    Task<List<Sale>> GetAll();
    Task<Sale?> GetById(long id);
}
