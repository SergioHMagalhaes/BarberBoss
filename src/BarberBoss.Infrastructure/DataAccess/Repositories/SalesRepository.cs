using BarberBoss.Domain.Entities;
using BarberBoss.Domain.Repositories.Sales;
using Microsoft.EntityFrameworkCore;

namespace BarberBoss.Infrastructure.DataAccess.Repositories;
internal class SalesRepository : ISalesWriteOnlyRepository, ISalesReadOnlyRepository
{
    private readonly BarberBossDbContext _dbContext;
    public SalesRepository(BarberBossDbContext dbContext)
    {
        _dbContext = dbContext;
    }
    public async Task Add(Sale service)
    {
        await _dbContext.Sales.AddAsync(service);
    }
    public async Task<bool> Delete(long id)
    {
        var result = await _dbContext.Sales.FirstOrDefaultAsync(ex => ex.Id == id);
        if (result is null)
        {
            return false;
        }

        _dbContext.Sales.Remove(result);

        return true;
    }

    public async Task<List<Sale>> GetAll()
    {
        return await _dbContext.Sales
            .AsNoTracking()
            .Include(s => s.Services)
            .ToListAsync();
    }

    public async Task<Sale?> GetById(long id)
    {
        return await _dbContext.Sales
            .AsNoTracking()
            .Include(s => s.Services)
            .FirstOrDefaultAsync(s => s.Id == id);
    }
}
