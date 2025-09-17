using BarberBoss.Communication.Responses;

namespace BarberBoss.Application.UseCases.Services.GetById;
public interface IGetServiceByIdUseCase
{
    Task<ResponseServiceJson> Execute(long id);
}
