using BarberBoss.Domain.Entities;

namespace BarberBoss.Domain.Repositories.Sales;
public interface ISalesWriteOnlyRepository
{
    Task Add(Sale service);
    /// <summary>
    /// This function returns TRUE if the deletion was successful otherwise returns FALSE
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<bool> Delete(long id);
}
