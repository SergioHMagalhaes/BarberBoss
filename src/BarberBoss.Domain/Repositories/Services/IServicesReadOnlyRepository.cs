using BarberBoss.Domain.Entities;

namespace BarberBoss.Domain.Repositories.Services;
public interface IServicesReadOnlyRepository
{
    Task<List<Service>> GetAll();
    Task<Service?> GetById(long id);
    Task<List<Service>> GetByIds(List<long> ids);
    Task<int> CountByIds(List<long> serviceIds);
}
