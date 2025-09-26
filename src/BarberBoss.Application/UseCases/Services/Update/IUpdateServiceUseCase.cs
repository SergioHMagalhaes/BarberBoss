using BarberBoss.Communication.Requests;

namespace BarberBoss.Application.UseCases.Services.Update;
public interface IUpdateServiceUseCase
{
    Task Execute(long id, RequestServiceJson request);
}
