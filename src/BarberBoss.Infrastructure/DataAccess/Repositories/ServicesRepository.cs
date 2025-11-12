using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories.Services;
using Microsoft.EntityFrameworkCore;
using System.Threading;

namespace BarberBoss.Infrastructure.DataAccess.Repositories;
internal class ServicesRepository : IServicesWriteOnlyRepository, IServicesReadOnlyRepository, IServicesUpdateOnlyRepository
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
    public async Task<bool> Delete(long id)
    {
        var result = await _dbContext.Services.FirstOrDefaultAsync(ex => ex.Id == id);
        if (result is null)
        {
            return false;
        }

        _dbContext.Services.Remove(result);

        return true;
    }

    public async Task<List<Service>> GetAll()
    {
        return await _dbContext.Services.AsNoTracking().ToListAsync();
    }

    async Task<Service?> IServicesReadOnlyRepository.GetById(long id)
    {
        return await _dbContext.Services
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);
    }

    async Task<Service?> IServicesUpdateOnlyRepository.GetById(long id)
    {
        return await _dbContext.Services.FirstOrDefaultAsync(e => e.Id == id);
    }

    public void Update(Service service)
    {
        _dbContext.Services.Update(service);
    }

    public async Task<int> CountByIds(List<long> serviceIds)
    {
        return await _dbContext.Services
            .Where(s => serviceIds.Contains(s.Id))
            .CountAsync();
    }

    public async Task<List<Service>> GetByIds(List<long> ids)
    {
        return await _dbContext.Services
            .Where(s =>  ids.Contains(s.Id))
            .ToListAsync();
    }
}
