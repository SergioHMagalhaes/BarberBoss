using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories.Services;
using Microsoft.EntityFrameworkCore;

namespace BarberBoss.Infrastructure.DataAccess.Repositories;
internal class ServicesRepository : IServicesWriteOnlyRepository, IServicesReadOnlyRepository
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

    public async Task<List<Service>> GetAll()
    {
        return await _dbContext.Services.AsNoTracking().ToListAsync();
    }

    public async Task<Service?> GetById(long id)
    {
        return await _dbContext.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}
