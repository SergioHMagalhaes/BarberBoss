using BarberBoss.Communication.Requests;
using BarberBoss.Communication.Responses;

namespace BarberBoss.Application.UseCases.Sales.Register;
public interface IRegisterSaleUseCase
{
    Task<ResponseRegisteredSaleJson> Execute(RequestSaleJson request);
}
