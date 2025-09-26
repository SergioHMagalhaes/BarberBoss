using BarberBoss.Domain.Entities;

namespace BarberBoss.Domain.Repositories.Services;
public interface IServicesWriteOnlyRepository
{
    Task Add(Service service);
    /// <summary>
    /// This function returns TRUE if the deletion was successful otherwise returns FALSE
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    Task<bool> Delete(long id);
}
