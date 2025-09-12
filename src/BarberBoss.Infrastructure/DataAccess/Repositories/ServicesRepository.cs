using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories.Services;

namespace BarberBoss.Infrastructure.DataAccess.Repositories;
internal class ServicesRepository : IServicesWriteOnlyRepository
{
    private readonly BarberBossDbContext _dbContext;
    public ServicesRepository(BarberBossDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task Add(Service service)
    {
        await _dbContext.Services.AddAsync(service);
    }
}
